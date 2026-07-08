using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Proxy para contribuição no API Gateway (rotas em <c>IntegrationApiPaths.ApiContribuicaoPrevidencia</c>).
/// Não envia Bearer de integração; opcionalmente envia <c>Ocp-Apim-Subscription-Key</c>.
/// </summary>
public sealed class ContribuicaoPrevidenciaIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient
) : IContribuicaoPrevidenciaIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions =
        integrationsOptions.Value.Services.GetValueOrDefault("ApiContribuicaoPrevidencia")
        ?? new IntegrationServiceOptions();

    /// <inheritdoc />
    public Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetBasicaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    ) =>
        SendGetListAsync(
            IntegrationApiPaths.ApiContribuicaoPrevidencia.ContribuicaoBasicaAtual,
            codEmpresa,
            numRegistroEmpregado,
            codPlano,
            cancellationToken
        );

    /// <inheritdoc />
    public Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetVoluntariaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    ) =>
        SendGetListAsync(
            IntegrationApiPaths.ApiContribuicaoPrevidencia.ContribuicaoVoluntariaAtual,
            codEmpresa,
            numRegistroEmpregado,
            codPlano,
            cancellationToken
        );

    private async Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> SendGetListAsync(
        string pathTemplate,
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken
    )
    {
        var query =
            $"cod_empresa={Uri.EscapeDataString(codEmpresa.ToString())}"
            + $"&num_rgtro_emprg={Uri.EscapeDataString(numRegistroEmpregado.ToString())}"
            + $"&cod_plano={Uri.EscapeDataString(codPlano.ToString())}";
        var path = $"{pathTemplate}?{query}";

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

        var list = await response
            .Content.ReadFromJsonAsync<List<GetContribuicaoAtualParticipanteDto>>(
                cancellationToken: cancellationToken
            )
            .ConfigureAwait(false);

        return list ?? [];
    }
}
