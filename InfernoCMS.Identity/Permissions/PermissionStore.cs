using Ardalis.Result;
using Extenso.Data.Entity;
using Inferno.Identity;
using Inferno.Security;
using Inferno.Web.Security.Permissions;
using InfernoCMS.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace InfernoCMS.Identity.Permissions;

/// <summary>
/// Grants live in the Identity role and user claim tables. Each check reads them through a short cache instead of
/// the sign-in cookie, so revoking a permission takes effect without the user signing out.
/// </summary>
/// <param name="contextFactory">Opens a context for the claim and role queries.</param>
/// <param name="cache">Holds each user's grants for five minutes.</param>
/// <param name="logger">Records a failed read and each successful replacement of grants.</param>
public sealed class PermissionStore(
    IDbContextFactory contextFactory,
    IMemoryCache cache,
    ILogger<PermissionStore> logger) : IPermissionStore
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);

    // Bumping the generation retires every cached entry at once; the old ones expire on their own.
    private int generation;

    /// <inheritdoc />
    public async Task<GrantedPermissions> GetGrantedAsync(string userId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return GrantedPermissions.None;
        }

        if (cache.TryGetValue(CacheKey(userId), out GrantedPermissions cached))
        {
            return cached;
        }

        try
        {
            var roles = await GetUserRolePermissionsAsync(userId, cancellationToken);
            var direct = await GetUserPermissionsAsync(userId, cancellationToken);
            int? userTenantId = await UserTenantIdAsync(userId, cancellationToken);
            var administratorRoles = await AdministratorRolesAsync(roles.Select(role => role.RoleId), cancellationToken);
            var ownAdministratorRoles = administratorRoles.Where(role => role.TenantId == userTenantId).ToList();

            var permissions = new HashSet<string>(direct, StringComparer.Ordinal);
            permissions.UnionWith(roles.SelectMany(role => role.Permissions));

            // A tenant user who was added to the host Administrators role must not become a host administrator.
            var granted = new GrantedPermissions(
                IsAdministrator: ownAdministratorRoles.Count > 0,
                IsHostAdministrator: userTenantId is null && ownAdministratorRoles.Count > 0,
                Permissions: permissions);

            cache.Set(CacheKey(userId), granted, CacheDuration);
            return granted;
        }
        catch (Exception exception)
        {
            // Fail closed: a user whose grants cannot be read holds nothing until they can.
            logger.LogError(exception, "Could not read the permissions of user {UserId}.", userId);
            return GrantedPermissions.None;
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlySet<string>> GetUserPermissionsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.GetContext();
        var values = await context.Set<IdentityUserClaim<string>>()
            .Where(claim => claim.UserId == userId && claim.ClaimType == Permission.ClaimType)
            .Select(claim => claim.ClaimValue)
            .ToListAsync(cancellationToken);

        return values.Where(value => !string.IsNullOrEmpty(value)).ToHashSet(StringComparer.Ordinal);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<RolePermissions>> GetUserRolePermissionsAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.GetContext();
        var roles = await context.Set<IdentityUserRole<string>>()
            .Where(membership => membership.UserId == userId)
            .Join(context.Set<ApplicationRole>(), membership => membership.RoleId, role => role.Id, (membership, role) => new { role.Id, role.Name })
            .ToListAsync(cancellationToken);

        var roleIds = roles.Select(role => role.Id).ToList();
        var claims = await context.Set<IdentityRoleClaim<string>>()
            .Where(claim => roleIds.Contains(claim.RoleId) && claim.ClaimType == Permission.ClaimType)
            .Select(claim => new { claim.RoleId, claim.ClaimValue })
            .ToListAsync(cancellationToken);

        return [.. roles
            .OrderBy(role => role.Name, StringComparer.OrdinalIgnoreCase)
            .Select(role => new RolePermissions(
                role.Id,
                role.Name,
                claims
                    .Where(claim => claim.RoleId == role.Id && !string.IsNullOrEmpty(claim.ClaimValue))
                    .Select(claim => claim.ClaimValue)
                    .ToHashSet(StringComparer.Ordinal)))];
    }

    /// <summary>Permissions granted directly to the role, ignoring empty claim values.</summary>
    /// <param name="roleId">The role id.</param>
    /// <param name="cancellationToken">Cancels the claim query.</param>
    /// <returns>The permission names stored on the role. Empty when the role has none.</returns>
    public async Task<IReadOnlySet<string>> GetRolePermissionsAsync(string roleId, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.GetContext();
        var values = await context.Set<IdentityRoleClaim<string>>()
            .Where(claim => claim.RoleId == roleId && claim.ClaimType == Permission.ClaimType)
            .Select(claim => claim.ClaimValue)
            .ToListAsync(cancellationToken);

        return values.Where(value => !string.IsNullOrEmpty(value)).ToHashSet(StringComparer.Ordinal);
    }

    /// <inheritdoc />
    public async Task<Result> SetUserPermissionsAsync(string userId, IEnumerable<string> permissions, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.GetContext();
        if (!await UserInScopeAsync(context, userId, cancellationToken))
        {
            return Result.NotFound(Localize.LocalizeRuntime.GetString(Localization.InfernoCmsIdentityLocalizableStrings.Permissions.UserMissing));
        }

        var claims = context.Set<IdentityUserClaim<string>>();
        var current = await claims
            .Where(claim => claim.UserId == userId && claim.ClaimType == Permission.ClaimType)
            .ToListAsync(cancellationToken);

        var desired = Normalize(permissions);
        claims.RemoveRange(current.Where(claim => !desired.Contains(claim.ClaimValue)));
        claims.AddRange(desired
            .Where(value => !current.Any(claim => claim.ClaimValue == value))
            .Select(value => new IdentityUserClaim<string> { UserId = userId, ClaimType = Permission.ClaimType, ClaimValue = value }));

        await context.SaveChangesAsync(cancellationToken);
        Invalidate(userId);
        logger.LogInformation("Set the permissions of user {UserId} to {Permissions}.", userId, desired);
        return Result.Success();
    }

    /// <inheritdoc />
    public async Task<Result> SetRolePermissionsAsync(string roleId, IEnumerable<string> permissions, CancellationToken cancellationToken = default)
    {
        await using var context = contextFactory.GetContext();
        if (!await RoleInScopeAsync(context, roleId, cancellationToken))
        {
            return Result.NotFound(Localize.LocalizeRuntime.GetString(Localization.InfernoCmsIdentityLocalizableStrings.Permissions.RoleMissing));
        }

        var claims = context.Set<IdentityRoleClaim<string>>();
        var current = await claims
            .Where(claim => claim.RoleId == roleId && claim.ClaimType == Permission.ClaimType)
            .ToListAsync(cancellationToken);

        var desired = Normalize(permissions);
        claims.RemoveRange(current.Where(claim => !desired.Contains(claim.ClaimValue)));
        claims.AddRange(desired
            .Where(value => !current.Any(claim => claim.ClaimValue == value))
            .Select(value => new IdentityRoleClaim<string> { RoleId = roleId, ClaimType = Permission.ClaimType, ClaimValue = value }));

        await context.SaveChangesAsync(cancellationToken);
        InvalidateAll();
        logger.LogInformation("Set the permissions of role {RoleId} to {Permissions}.", roleId, desired);
        return Result.Success();
    }

    /// <inheritdoc />
    public bool TryGetCached(string userId, out GrantedPermissions granted)
    {
        if (string.IsNullOrEmpty(userId))
        {
            granted = GrantedPermissions.None;
            return false;
        }

        return cache.TryGetValue(CacheKey(userId), out granted);
    }

    /// <inheritdoc />
    public void Invalidate(string userId)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            cache.Remove(CacheKey(userId));
        }
    }

    /// <inheritdoc />
    public void InvalidateAll() => Interlocked.Increment(ref generation);

    private async Task<int?> UserTenantIdAsync(string userId, CancellationToken cancellationToken)
    {
        await using var context = contextFactory.GetContext();
        var user = await context.Set<ApplicationUser>()
            .Where(candidate => candidate.Id == userId)
            .Select(candidate => new { candidate.TenantId })
            .FirstOrDefaultAsync(cancellationToken);
        return user?.TenantId;
    }

    /// <summary>The request's tenant, or <see langword="null"/> when this request has no tenant and only host rows are in scope.</summary>
    private static bool InRequestScope(int? tenantId) => tenantId == CurrentTenantId.Resolve();

    private static async Task<bool> UserInScopeAsync(DbContext context, string userId, CancellationToken cancellationToken)
    {
        var user = await context.Set<ApplicationUser>()
            .Where(candidate => candidate.Id == userId)
            .Select(candidate => new { candidate.TenantId })
            .FirstOrDefaultAsync(cancellationToken);
        return user is not null && InRequestScope(user.TenantId);
    }

    private static async Task<bool> RoleInScopeAsync(DbContext context, string roleId, CancellationToken cancellationToken)
    {
        var role = await context.Set<ApplicationRole>()
            .Where(candidate => candidate.Id == roleId)
            .Select(candidate => new { candidate.TenantId })
            .FirstOrDefaultAsync(cancellationToken);
        return role is not null && InRequestScope(role.TenantId);
    }

    private async Task<List<ApplicationRole>> AdministratorRolesAsync(IEnumerable<string> roleIds, CancellationToken cancellationToken)
    {
        var ids = roleIds.ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        await using var context = contextFactory.GetContext();
        return await context.Set<ApplicationRole>()
            .Where(role => ids.Contains(role.Id) && role.Name == InfernoSecurityConstants.Roles.Administrators)
            .ToListAsync(cancellationToken);
    }

    private static HashSet<string> Normalize(IEnumerable<string> permissions) =>
        (permissions ?? [])
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value.Trim())
            .ToHashSet(StringComparer.Ordinal);

    private string CacheKey(string userId) => $"Inferno.Permissions:{Volatile.Read(ref generation)}:{userId}";
}
