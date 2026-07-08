using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using vivestone.bff.Application.Context;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Security;
using vivestone.bff.Application.Services;
using vivestone.bff.Application.Services.MedHub;
using vivestone.bff.Application.Services.MedHub.SmartSearch;
using vivestone.bff.Application.Services.WebView;
using vivestone.bff.Application.Validation;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations;

namespace vivestone.bff.Application;

/// <summary>
/// Centraliza o registro de dependências da camada de aplicação no container de DI.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registra serviços de domínio da camada Application e validadores FluentValidation.
    /// </summary>
    /// <param name="services">Coleção de serviços da aplicação.</param>
    /// <returns>A própria coleção de serviços para encadeamento fluente.</returns>
    public static IServiceCollection AddVivestoneBffApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CalcularInvestimentoRequestValidator>();

        services.AddScoped<ISimuladorAposentadoriaService, SimuladorAposentadoriaService>();
        services.AddScoped<IExtratoMovimentacaoService, ExtratoMovimentacaoService>();
        services.AddScoped<IExtratoPrevidenciarioService, ExtratoPrevidenciarioService>();
        services.AddScoped<IContribuicaoPrevidenciaService, ContribuicaoPrevidenciaService>();
        services.AddScoped<ISimuladorRegimeTributarioService, SimuladorRegimeTributarioService>();
        services.AddScoped<IFacilAutorizacaoService, FacilAutorizacaoService>();
        services.AddScoped<IDadosCadastraisService, DadosCadastraisService>();
        services.AddScoped<INotificacaoService, NotificacaoService>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IIntegrationTokenProvider, IntegrationTokenProvider>();
        services.AddScoped<IIntegrationTokenCache, IntegrationTokenCache>();
        services.AddScoped<IProtheusService, ProtheusService>();
        services.AddScoped<IFacRegulacaoService, FacRegulacaoService>();

        services.AddScoped<IMedHubHealthPlanCatalogOrderer, MedHubHealthPlanCatalogOrderer>();
        services.AddScoped<IMedHubHealthPlansService, MedHubHealthPlansService>();
        services.AddScoped<IMedHubService, MedHubService>();
        services.AddScoped<IMedHubSmartSearchService, MedHubSmartSearchService>();
        services.AddScoped<ISearchIntentParser, SearchIntentParser>();
        services.AddScoped<ISpecialtyIntentResolver, SpecialtyIntentResolver>();
        services.AddScoped<ISpecialtyCatalogProvider, SpecialtyCatalogProvider>();
        services.AddScoped<ISpecialtyKeywordOverrideProvider, SpecialtyKeywordOverrideProvider>();
        services.AddScoped<ISpecialtySearchIndexBuilder, SpecialtySearchIndexBuilder>();
        services.AddScoped<ISmartSearchQueryMapper, SmartSearchQueryMapper>();
        services.AddScoped<ISmartSearchResponseBuilder, SmartSearchResponseBuilder>();
        services.AddScoped<IFacilGatewayService, FacilGatewayService>();
        services.AddScoped<ISquidexService, SquidexService>();
        services.AddScoped<IAdesaoAutomaticaService, AdesaoAutomaticaService>();
        services.AddScoped<IWebViewTokenService, WebViewTokenService>();
        services.AddScoped<IConsultaRedeCredenciadaService, ConsultaRedeCredenciadaService>();

        return services;
    }
}
