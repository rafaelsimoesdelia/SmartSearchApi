using System.Globalization;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Proxy HTTP para <c>api-simulador-regime-tributario</c> (rotas em
/// <see cref="IntegrationApiPaths.ApiSimuladorRegimeTributario"/>).
/// Envia <c>Ocp-Apim-Subscription-Key</c> configurada em
/// <c>Integrations:Services:ApiSimuladorRegimeTributario</c>.
/// </summary>
public sealed class SimuladorRegimeTributarioIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient
) : ISimuladorRegimeTributarioIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions =
        integrationsOptions.Value.Services.GetValueOrDefault("ApiSimuladorRegimeTributario")
        ?? new IntegrationServiceOptions();

    /// <inheritdoc />
    public async Task<GetSimuladorRegimeTributarioDadosResponse> GetDadosSimulacaoAsync(
        int codEmpresa,
        int codPlano,
        long matricula,
        int tipoSimulacao,
        CancellationToken cancellationToken = default
    )
    {
        var path = IntegrationApiPaths
            .ApiSimuladorRegimeTributario.DadosSimulacao.Replace(
                "{empresa}",
                codEmpresa.ToString(CultureInfo.InvariantCulture),
                StringComparison.Ordinal
            )
            .Replace(
                "{plano}",
                codPlano.ToString(CultureInfo.InvariantCulture),
                StringComparison.Ordinal
            )
            .Replace(
                "{matricula}",
                matricula.ToString(CultureInfo.InvariantCulture),
                StringComparison.Ordinal
            )
            .Replace(
                "{tipoSimulacao}",
                tipoSimulacao.ToString(CultureInfo.InvariantCulture),
                StringComparison.Ordinal
            );

        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        if (!string.IsNullOrWhiteSpace(_serviceOptions.SubscriptionKey))
        {
            request.Headers.TryAddWithoutValidation(
                "Ocp-Apim-Subscription-Key",
                _serviceOptions.SubscriptionKey
            );
        }

        using var response = await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        var payload =
            await response
                .Content.ReadFromJsonAsync<GetSimuladorRegimeTributarioDadosResponse>(
                    cancellationToken: cancellationToken
                )
                .ConfigureAwait(false);

        return payload ?? new GetSimuladorRegimeTributarioDadosResponse();
    }
}
