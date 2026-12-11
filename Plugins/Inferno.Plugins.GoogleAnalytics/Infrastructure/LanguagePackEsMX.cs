using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Spanish (Mexico) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackEsMX : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "es-MX";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Agregue la clave de la cuenta de servicio." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Agregar el bloque de script" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Analítica" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Ya hay una clave guardada. Déjelo en blanco para conservarla." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "No se ha podido conectar con Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 días" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 días" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 días" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Dispositivos" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Computadora, móvil y tableta durante los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "Google Analytics ha devuelto una respuesta vacía." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "La clave de la cuenta de servicio no es JSON válido." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Pegue la clave JSON de una cuenta de servicio que tenga acceso de Lector a la propiedad. Solo se usa para leer informes." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "La clave necesita un correo electrónico de cliente y una clave privada." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "Google no ha aceptado la clave de la cuenta de servicio." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "No se pudo leer la clave de la cuenta de servicio." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Administrar Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Guarde el ID de medición, la propiedad de Analytics y la cuenta de servicio que usa el panel." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "De la etiqueta de Google, por ejemplo G-AB12CD34. Un bloque de contenido puede sustituirlo." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID de medición" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "El ID de medición debe parecerse a G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Déjelo en blanco para utilizar el ID de medición de la configuración de Google Analytics. Agregue el bloque a la zona Scripts para que se ejecute en cada página." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "No hay vistas de página en los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "No hay sesiones en los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "No hay visitantes en los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "No hay visitas en este intervalo." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Agregue un ID de propiedad de GA4 y una clave de cuenta de servicio para mostrar las cifras de visitantes." },
        { GoogleAnalyticsLocalizableStrings.Page, "Página" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "El ID numérico de la propiedad de GA4. Administrar, Configuración de la propiedad." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID de la propiedad" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "El ID de la propiedad debe ser el número de la propiedad de GA4, o properties/ seguido de ese número." },
        { GoogleAnalyticsLocalizableStrings.Range, "Intervalo" },
        { GoogleAnalyticsLocalizableStrings.Refused, "Google Analytics ha rechazado la solicitud." },
        { GoogleAnalyticsLocalizableStrings.Saved, "La configuración de Google Analytics se ha guardado." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "El ID de medición se envía con cada página." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Clave de la cuenta de servicio" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Configuración de Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "El ID de medición se envía con cada página. La propiedad y la cuenta de servicio alimentan los widgets del panel." },
        { GoogleAnalyticsLocalizableStrings.Show, "Mostrar" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Hoy" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Páginas principales" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "Las páginas más vistas de los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Tráfico" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Visitantes y vistas de página de los últimos 7, 28 o 90 días." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Fuentes de tráfico" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "De dónde procedieron las visitas en los últimos 28 días." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "Google Analytics ha devuelto una respuesta que no se ha podido leer." },
        { GoogleAnalyticsLocalizableStrings.Views, "Vistas" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} vistas" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Visitantes" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Usuarios activos y visualizaciones de página de hoy, de los últimos 7 días y de los últimos 28 días." },
    };
}
