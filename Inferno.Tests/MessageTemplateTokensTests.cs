using Inferno.Web.Messaging;
using Xunit;

namespace Inferno.Tests;

public class MessageTemplateTokensTests
{
    [Fact]
    public void Missing_DeclaredTokenNotSupplied_ReturnsThatName()
    {
        string declared = MessageTemplateTokens.Write(["{{ FirstName }}", "{{ SiteName }}"]);

        var missing = MessageTemplateTokens.Missing(declared, [new Token("FirstName", "Ada")]);

        Assert.Equal(["SiteName"], missing);
    }

    [Fact]
    public void Missing_EmptyValueStillSupplied_ReturnsNothing()
    {
        string declared = MessageTemplateTokens.Write(["{{ Password }}"]);

        var missing = MessageTemplateTokens.Missing(declared, [new Token("Password", string.Empty)]);

        Assert.Empty(missing);
    }

    [Fact]
    public void Missing_EmptyDeclaredList_RequiresNothing()
    {
        var missing = MessageTemplateTokens.Missing(null, [new Token("FirstName", "Ada")]);

        Assert.Empty(missing);
    }

    [Fact]
    public void VariableName_BraceTag_ReturnsIdentifier()
    {
        Assert.Equal("FirstName", MessageTemplateTokens.VariableName("{{ FirstName }}"));
    }
}
