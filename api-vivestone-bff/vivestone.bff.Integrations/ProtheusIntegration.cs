using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.DadosCadastrais;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations
{

    public class ProtheusIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
    ) : IntegrationBase(httpClient, httpContextAccessor), IProtheusIntegration
    {
        private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services["ApiProtheus"];
        public async Task<GetBoletosResponse?> ObterBoletoAsync(decimal cpf)
        {
            var pathTemplate = ApiProtheus.Boletos;

            var path = pathTemplate
                .Replace("{cpf}", cpf.ToString("00000000000"));

            var request = new HttpRequestMessage(HttpMethod.Get, path);

            var data = CreateBaseData();

            request.Options.Set(IntegrationNameKey, "ApiProtheus");
            request.Options.Set(SkipAuthKey, true);
            request.Options.Set(DataKey, data);

            request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

            var response = await _httpClient.SendAsync(request);


            if (response.StatusCode == HttpStatusCode.NoContent || response.Content == null)
            {
                return null;
            }

            return (await response.Content.ReadFromJsonAsync<GetBoletosResponse?>());
        }
    }
}
