using System.Globalization;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Chamadas à API de cadastro que usam os paths <c>dadosToken</c> e <c>dados-simulador-aposentadoria</c>
/// (<c>IntegrationApiPaths.ApiDadosCadastrais</c>),
/// com JWT de integração em cache por <c>codEmpresa + numRegistro + numPlano</c>.
/// </summary>
public sealed class DadosTokenIntegration(
    HttpClient httpClient,
    IOptions<IntegrationsOptions> integrationsOptions,
    IHttpContextAccessor httpContextAccessor
) : IntegrationBase(httpClient, httpContextAccessor), IDadosTokenIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiDadosCadastrais"
    ];

    public async Task<GetDadosCadastraisResponse<GetDadosTokenDataResponse>> ObterDadosTokenAsync(
        int empresa,
        double matricula,
        int numPlano
    )
    {
        var pathTemplate = IntegrationApiPaths.ApiDadosCadastrais.DadosToken;

        var path = pathTemplate
            .Replace("{codEmpresa}", empresa.ToString(CultureInfo.InvariantCulture))
            .Replace("{numRegistro}", matricula.ToString(CultureInfo.InvariantCulture))
            .Replace("{numPlano}", numPlano.ToString(CultureInfo.InvariantCulture));

        var request = BuildAuthenticatedGet(path, empresa, matricula, numPlano);

        var response = await _httpClient.SendAsync(request);

        return (
            await response.Content.ReadFromJsonAsync<
                GetDadosCadastraisResponse<GetDadosTokenDataResponse>
            >()
        )!;
    }

    public async Task<
        GetDadosCadastraisResponse<GetSimuladorAposentadoriaDataResponse>
    > GetDadosSimuladorAposentadoriaAsync(int codEmpresa, double numRegistro, int numPlano)
    {
        var pathTemplate = IntegrationApiPaths.ApiDadosCadastrais.DadosSimuladorAposentadoria;

        var path = pathTemplate
            .Replace("{codEmpresa}", codEmpresa.ToString(CultureInfo.InvariantCulture))
            .Replace("{numRegistro}", numRegistro.ToString(CultureInfo.InvariantCulture))
            .Replace("{numPlano}", numPlano.ToString(CultureInfo.InvariantCulture));

        var request = BuildAuthenticatedGet(path, codEmpresa, numRegistro, numPlano);

        var response = await _httpClient.SendAsync(request);

        return (
            await response.Content.ReadFromJsonAsync<
                GetDadosCadastraisResponse<GetSimuladorAposentadoriaDataResponse>
            >()
        )!;
    }

    private HttpRequestMessage BuildAuthenticatedGet(
        string path,
        int empresa,
        double matricula,
        int numPlano
    )
    {
        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();
        data["Organization"] = empresa.ToString(CultureInfo.InvariantCulture);
        data["Registration"] = matricula.ToString(CultureInfo.InvariantCulture);
        data["numPlano"] = numPlano.ToString(CultureInfo.InvariantCulture);

        request.Options.Set(IntegrationNameKey, "ApiDadosCadastrais");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        return request;
    }
}
