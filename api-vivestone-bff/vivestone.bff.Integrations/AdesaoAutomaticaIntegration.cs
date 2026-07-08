using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

public class AdesaoAutomaticaIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
    ) : IntegrationBase(httpClient, httpContextAccessor), IAdesaoAutomaticaIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services["ApiExtratoMovimentacao"];
    public async Task<GetTitularBeneficiarioResponse?> ObterTitularBeneficiarioAsync(int codEmpresa, double numRegistro, int numPlano)
    {
        var path = ApiAdesaoAutomatica.TitularBeneficiario;

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var data = CreateBaseData();
        data.Add("organization", codEmpresa.ToString());
        data.Add("registration", numRegistro.ToString());
        data.Add("numeroPlano", numPlano.ToString());

        request.Options.Set(IntegrationNameKey, "ApiDadosCadastraisParticipant");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request);

        if (response.StatusCode == HttpStatusCode.NoContent || response.Content == null)
        {
            return null;
        }

        return (await response.Content.ReadFromJsonAsync<GetTitularBeneficiarioResponse?>());
    }
}
