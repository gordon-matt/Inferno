using Localize;

namespace Inferno.Plugins.GoogleAnalytics.Infrastructure;

/// <summary>
/// Portuguese (Portugal) text shipped with this assembly.
/// </summary>
[LocalizePack]
public sealed class LanguagePackPtPT : ILanguagePack
{
    /// <inheritdoc />
    public string CultureCode => "pt-PT";

    /// <inheritdoc />
    public IDictionary<string, string> LocalizedStrings => new Dictionary<string, string>
    {
        { GoogleAnalyticsLocalizableStrings.AddKey, "Adicione a chave da conta de serviço." },
        { GoogleAnalyticsLocalizableStrings.AddScriptBlock, "Adicionar o bloco de script" },
        { GoogleAnalyticsLocalizableStrings.Analytics, "Análise" },
        { GoogleAnalyticsLocalizableStrings.BlankKeepsKey, "Já está guardada uma chave. Deixe isto em branco para a manter." },
        { GoogleAnalyticsLocalizableStrings.CouldNotReach, "Não foi possível contactar o Google Analytics." },
        { GoogleAnalyticsLocalizableStrings.Days28, "28 dias" },
        { GoogleAnalyticsLocalizableStrings.Days7, "7 dias" },
        { GoogleAnalyticsLocalizableStrings.Days90, "90 dias" },
        { GoogleAnalyticsLocalizableStrings.Devices, "Dispositivos" },
        { GoogleAnalyticsLocalizableStrings.DevicesDescription, "Computador, telemóvel e tablet nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.EmptyResponse, "O Google Analytics devolveu uma resposta vazia." },
        { GoogleAnalyticsLocalizableStrings.InvalidJson, "A chave da conta de serviço não é JSON válido." },
        { GoogleAnalyticsLocalizableStrings.KeyHint, "Cole a chave JSON de uma conta de serviço com acesso de Leitor à propriedade. É utilizada apenas para ler relatórios." },
        { GoogleAnalyticsLocalizableStrings.KeyNeedsFields, "A chave necessita de um correio eletrónico de cliente e de uma chave privada." },
        { GoogleAnalyticsLocalizableStrings.KeyRejected, "A Google não aceitou a chave da conta de serviço." },
        { GoogleAnalyticsLocalizableStrings.KeyUnreadable, "Não foi possível ler a chave da conta de serviço." },
        { GoogleAnalyticsLocalizableStrings.Manage, "Gerir o Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.ManageDescription, "Guarde o ID de medição, a propriedade do Analytics e a conta de serviço utilizada pelo painel." },
        { GoogleAnalyticsLocalizableStrings.MeasurementHint, "Da etiqueta Google, por exemplo G-AB12CD34. Um bloco de conteúdo pode substituí-lo." },
        { GoogleAnalyticsLocalizableStrings.MeasurementId, "ID de medição" },
        { GoogleAnalyticsLocalizableStrings.MeasurementInvalid, "O ID de medição deve ter o aspeto G-AB12CD34." },
        { GoogleAnalyticsLocalizableStrings.MeasurementOverride, "Deixe em branco para utilizar o ID de medição das definições do Google Analytics. Adicione o bloco à zona Scripts para que seja executado em todas as páginas." },
        { GoogleAnalyticsLocalizableStrings.NoPageViews, "Sem visualizações de página nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.NoSessions, "Sem sessões nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.NoVisitors, "Nenhum visitante nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.NoVisits, "Nenhuma visita neste intervalo." },
        { GoogleAnalyticsLocalizableStrings.NotConfigured, "Adicione um ID de propriedade GA4 e uma chave de conta de serviço para mostrar os números de visitantes." },
        { GoogleAnalyticsLocalizableStrings.Page, "Página" },
        { GoogleAnalyticsLocalizableStrings.PropertyHint, "O ID numérico da propriedade GA4. Administração, Definições da propriedade." },
        { GoogleAnalyticsLocalizableStrings.PropertyId, "ID da propriedade" },
        { GoogleAnalyticsLocalizableStrings.PropertyInvalid, "O ID da propriedade deve ser o número da propriedade GA4, ou properties/ seguido desse número." },
        { GoogleAnalyticsLocalizableStrings.Range, "Intervalo" },
        { GoogleAnalyticsLocalizableStrings.Refused, "O Google Analytics recusou o pedido." },
        { GoogleAnalyticsLocalizableStrings.Saved, "As definições do Google Analytics foram guardadas." },
        { GoogleAnalyticsLocalizableStrings.SectionDescription, "O ID de medição é enviado com cada página." },
        { GoogleAnalyticsLocalizableStrings.ServiceAccountKey, "Chave da conta de serviço" },
        { GoogleAnalyticsLocalizableStrings.Settings, "Definições do Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.SettingsDescription, "O ID de medição é enviado com cada página. A propriedade e a conta de serviço alimentam os widgets do painel." },
        { GoogleAnalyticsLocalizableStrings.Show, "Mostrar" },
        { GoogleAnalyticsLocalizableStrings.Title, "Google Analytics" },
        { GoogleAnalyticsLocalizableStrings.Today, "Hoje" },
        { GoogleAnalyticsLocalizableStrings.TopPages, "Páginas principais" },
        { GoogleAnalyticsLocalizableStrings.TopPagesDescription, "As páginas mais vistas nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.Traffic, "Tráfego" },
        { GoogleAnalyticsLocalizableStrings.TrafficDescription, "Visitantes e visualizações de página nos últimos 7, 28 ou 90 dias." },
        { GoogleAnalyticsLocalizableStrings.TrafficSources, "Origens de tráfego" },
        { GoogleAnalyticsLocalizableStrings.TrafficSourcesDescription, "Origem das visitas nos últimos 28 dias." },
        { GoogleAnalyticsLocalizableStrings.UnreadableResponse, "O Google Analytics devolveu uma resposta que não foi possível ler." },
        { GoogleAnalyticsLocalizableStrings.Views, "Visualizações" },
        { GoogleAnalyticsLocalizableStrings.ViewsFormat, "{0} visualizações" },
        { GoogleAnalyticsLocalizableStrings.Visitors, "Visitantes" },
        { GoogleAnalyticsLocalizableStrings.VisitorsDescription, "Utilizadores ativos e visualizações de página de hoje, dos últimos 7 dias e dos últimos 28 dias." },
    };
}
