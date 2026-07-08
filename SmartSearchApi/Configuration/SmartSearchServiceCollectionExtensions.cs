using FluentValidation;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Services;
using vivestone.bff.Application.Services.MedHub;
using vivestone.bff.Application.Services.MedHub.SmartSearch;
using vivestone.bff.Application.Validation;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations;
using vivestone.bff.Integrations.Configuration;

namespace SmartSearchApi.Configuration;

public static class SmartSearchServiceCollectionExtensions
{
    public static IServiceCollection AddSmartSearchServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<IntegrationsOptions>(configuration.GetSection("Integrations"));

        services.AddMemoryCache();
        services.AddHttpContextAccessor();

        services.AddValidatorsFromAssemblyContaining<MedHubSmartSearchRequestValidator>();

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

        services.AddHttpClient<IMedHubIntegration, MedHubIntegration>((_, client) =>
        {
            var timeoutSeconds = configuration.GetValue("HttpClient:TimeoutSeconds", 60);
            client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
        });

        return services;
    }
}
