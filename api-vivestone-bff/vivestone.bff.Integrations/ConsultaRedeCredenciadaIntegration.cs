using System.Globalization;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

/// <summary>
/// Proxy HTTP para o produto <c>api-prestadores</c> no API Gateway (somente <c>Ocp-Apim-Subscription-Key</c>).
/// </summary>
public sealed class ConsultaRedeCredenciadaIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
) : IntegrationBase(httpClient, httpContextAccessor), IConsultaRedeCredenciadaIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiPrestadores"
    ];

    /// <inheritdoc />
    public Task<ConsultaRedeCredenciadaTiposEstabelecimentoResponse> ObterTiposEstabelecimentoPorPlanoAsync(
        int codPlano,
        CancellationToken cancellationToken = default
    )
    {
        var path = ApiPrestadores.TiposEstabelecimentoPorPlano.Replace(
            "{codPlano}",
            codPlano.ToString(CultureInfo.InvariantCulture)
        );

        return SendGetAsync<ConsultaRedeCredenciadaTiposEstabelecimentoResponse>(
            path,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<ConsultaRedeCredenciadaEspecialidadesResponse> ObterEspecialidadesAsync(
        int codPlano,
        int? codTipoEstabelecimento,
        CancellationToken cancellationToken = default
    )
    {
        var path = ApiPrestadores.EspecialidadesPorPlano.Replace(
            "{codPlano}",
            codPlano.ToString(CultureInfo.InvariantCulture)
        );

        if (codTipoEstabelecimento.HasValue)
        {
            path +=
                $"&codTipoEstabelecimento={codTipoEstabelecimento.Value.ToString(CultureInfo.InvariantCulture)}";
        }

        return SendGetAsync<ConsultaRedeCredenciadaEspecialidadesResponse>(path, cancellationToken);
    }

    private async Task<T> SendGetAsync<T>(string path, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);

        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(IntegrationNameKey, "ApiPrestadores");
        request.Options.Set(DataKey, CreateBaseData());

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request, cancellationToken);

        return (await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken))!;
    }
}
