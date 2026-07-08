using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Dtos.Requests.FacilAutorizacao;
using vivestone.bff.Core.Dtos.Requests.FacilAutorizacao.vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Dtos.Responses.FacilAutorizacao.vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations
{
    public class FacilAutorizacaoIntegration(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IOptions<IntegrationsOptions> integrationsOptions
    ) : IntegrationBase(httpClient, httpContextAccessor), IFacilAutorizacaoIntegration
    {
        private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions
            .Value
            .Services["FacilAutorizacao"];

        public Task<DemonstrativoUtilizacaoResponse> DemonstrativoUtilizacao(
            DemonstrativoUtilizacaoRequest request
        ) =>
            PostFacilAutorizacaoFinanceiroAsync(
                ApiFacilAutorizacao.DemonstrativoUtilizacao,
                JsonSerializer.Serialize(request)
            );

        public Task<DemonstrativoUtilizacaoResponse> DemonstrativoIr(
            DemonstrativoIrRequest request
        ) =>
            PostFacilAutorizacaoFinanceiroAsync(
                ApiFacilAutorizacao.DemonstrativoIr,
                JsonSerializer.Serialize(request)
            );

        private async Task<DemonstrativoUtilizacaoResponse> PostFacilAutorizacaoFinanceiroAsync(
            string path,
            string jsonBody
        )
        {
            var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);

            httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

            httpRequest.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest);

            var contentType = response.Content.Headers.ContentType?.MediaType;

            if (contentType == "application/json")
            {
                var jsonContent = await response.Content.ReadAsStringAsync();

                var base64 = ExtractBase64(jsonContent);

                return new DemonstrativoUtilizacaoResponse
                {
                    Base64 = base64,
                    ContentType = contentType,
                    Sucesso = response.IsSuccessStatusCode,
                    MensagemErro = response.IsSuccessStatusCode ? null : jsonContent,
                };
            }

            if (contentType == "application/pdf" || contentType == "application/octet-stream")
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                var base64 = Convert.ToBase64String(bytes);

                return new DemonstrativoUtilizacaoResponse
                {
                    Base64 = base64,
                    ContentType = contentType,
                    Sucesso = response.IsSuccessStatusCode,
                };
            }

            var raw = await response.Content.ReadAsStringAsync();

            return new DemonstrativoUtilizacaoResponse
            {
                Base64 = raw,
                ContentType = contentType ?? "text/plain",
                Sucesso = response.IsSuccessStatusCode,
                MensagemErro = response.IsSuccessStatusCode ? null : raw,
            };
        }

        private static string? ExtractBase64(string json)
        {
            using var doc = JsonDocument.Parse(json);

            var root = doc.RootElement;

            string[] possibleFields = ["conteudo", "content", "arquivo", "pdf"];

            foreach (var field in possibleFields)
            {
                if (root.TryGetProperty(field, out var prop))
                {
                    return prop.GetString();
                }
            }

            return null;
        }
    }
}
