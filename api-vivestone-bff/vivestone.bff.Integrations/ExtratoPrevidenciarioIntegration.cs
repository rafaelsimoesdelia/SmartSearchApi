using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Cliente HTTP para <c>apis/api-extrato</c>: obtém Bearer via <see cref="IExtratoPrevidenciarioAccessTokenProvider"/>
/// e chama rentabilidade com subscription key do APIM.
/// </summary>
public sealed class ExtratoPrevidenciarioIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor,
    IExtratoPrevidenciarioAccessTokenProvider accessTokenProvider
) : IntegrationBase(httpClient, httpContextAccessor), IExtratoPrevidenciarioIntegration
{
    private static readonly JsonSerializerOptions UpstreamJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiExtratoPrevidenciario"
    ];

    /// <inheritdoc />
    public async Task<GetPeriodRentabilidadeResponse> ObterRentabilidadePeriodoAsync(
        string codigoEmpresa,
        string matricula,
        int codigoPlano,
        int meses,
        int tipoRentabilidade,
        CancellationToken cancellationToken = default
    )
    {
        var bearer = await accessTokenProvider.GetBearerTokenAsync(
            codigoEmpresa,
            matricula,
            cancellationToken
        );

        var path = IntegrationApiPaths
            .ApiExtratoPrevidenciario.RentabilidadePeriodo.Replace(
                "{codigoPlano}",
                codigoPlano.ToString(CultureInfo.InvariantCulture)
            )
            .Replace("{meses}", meses.ToString(CultureInfo.InvariantCulture))
            .Replace(
                "{tipoRentabilidade}",
                tipoRentabilidade.ToString(CultureInfo.InvariantCulture)
            );

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();

        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(IntegrationNameKey, "ApiExtratoPrevidenciario");
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

        var response = await _httpClient.SendAsync(request, cancellationToken);

        var payload = await response.Content.ReadFromJsonAsync<GetPeriodRentabilidadeResponse>(
            UpstreamJsonOptions,
            cancellationToken
        );

        return NormalizeResponse(payload);
    }

    private static GetPeriodRentabilidadeResponse NormalizeResponse(
        GetPeriodRentabilidadeResponse? payload
    )
    {
        if (payload is null)
        {
            return new GetPeriodRentabilidadeResponse();
        }

        if (payload.Rentability is null && payload.Records is not null)
        {
            payload.Rentability = payload.Records;
        }

        return payload;
    }
}
