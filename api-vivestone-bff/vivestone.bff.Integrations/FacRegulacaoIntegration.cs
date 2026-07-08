using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using vivestone.bff.Core.Dtos.Requests.FacRegulacao;
using vivestone.bff.Core.Dtos.Responses.FacRegulacao;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations
{
    public class FacRegulacaoIntegration(
        HttpClient httpClient,
        IHttpContextAccessor httpContextAccessor,
        IOptions<IntegrationsOptions> options,
        IMemoryCache memoryCache,
        ILogger<FacRegulacaoIntegration> logger
    ) : IntegrationBase(httpClient, httpContextAccessor), IFacRegulacaointegration
    {
        private readonly FacRegulacaoOptions _options = options.Value.FacRegulacao;
        private const string _cacheKey = "facregulacao-token";
        private readonly ILogger<FacRegulacaoIntegration> logger = logger;

        public async Task<FacRegulacaoResponse> ExecuteAsync(FacRegulacaoRequest request)
        {
            var token = await GetTokenAsync();

            var uriBuilder = new UriBuilder(_httpClient.BaseAddress!)
            {
                Path = request.Path
            };

            if (request.Query is { Count: > 0 })
            {
                uriBuilder.Query = string.Join("&",
                    request.Query.Select(q =>
                        $"{q.Key}={Uri.EscapeDataString(q.Value)}"));
            }

            var httpRequest = new HttpRequestMessage(
                new HttpMethod(request.MetodoHttp),
                uriBuilder.Uri);

            httpRequest.Headers.Authorization = new AuthenticationHeaderValue(token.TokenType, token.AccessToken);

            foreach (var header in request.Headers)
            {
                if (!header.Key.Equals("Host", StringComparison.OrdinalIgnoreCase) && !header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    httpRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            if (request.Form is { Count: > 0 })
            {
                httpRequest.Content = new FormUrlEncodedContent(request.Form);
            }
            else if (!string.IsNullOrEmpty(request.Body))
            {
                httpRequest.Content = new StringContent(
                    request.Body,
                    Encoding.UTF8,
                    request.ContentType ?? "application/json");
            }

            var response = await _httpClient.SendAsync(httpRequest);

            var body = await response.Content.ReadAsStringAsync();            

            return new FacRegulacaoResponse
            {
                StatusCode = response.StatusCode,
                Body = body
            };
        }

        public async Task<FacRegulacaoTokenResponse> GetTokenAsync()
        {
            if (memoryCache.TryGetValue(_cacheKey, out FacRegulacaoTokenResponse? cached)
                && cached is not null)
                return cached;

            var token = await AutenticarAsync()
                ?? throw new InvalidOperationException("Falha ao obter token da FacRegulacao");

            memoryCache.Set(
                _cacheKey,
                token,
                TimeSpan.FromSeconds(token.ExpiresIn - 60));

            return token;
        }

        private async Task<FacRegulacaoTokenResponse?> AutenticarAsync()
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"] = "password",
                ["username"] = _options.Username.Trim(),
                ["password"] = _options.Password.Trim()
            });

            var request = new HttpRequestMessage(HttpMethod.Post, FacRegulacao.Token)
            {
                Content = content
            };

            request.Headers.Add("X-SINQIA-Rota", "Cadastro");            

            logger.LogInformation("[FacRegulacao][AutenticarAsync] Iniciando requisição de token | url: {Url}", request.RequestUri);

            var stopwatch = Stopwatch.StartNew();

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.SendAsync(request);
                stopwatch.Stop();

                logger.LogInformation(
                    "[FacRegulacao][AutenticarAsync] Resposta recebida | Status: {StatusCode} | Tempo: {ElapsedMs}ms | url: {Url}",
                    (int)response.StatusCode, stopwatch.ElapsedMilliseconds, request.RequestUri);
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogError(ex,
                    "[FacRegulacao][AutenticarAsync] Exceção na requisição | Tempo: {ElapsedMs}ms | url: {Url}",
                    stopwatch.ElapsedMilliseconds, request.RequestUri);
                throw;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<FacRegulacaoTokenResponse>();
        }
    }
}