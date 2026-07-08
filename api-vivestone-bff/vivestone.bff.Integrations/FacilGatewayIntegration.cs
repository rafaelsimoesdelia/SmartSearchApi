using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

/// <summary>
/// Encaminha POST para o catch-all <c>apis/facil</c> no API Gateway (APIM).
/// Não utiliza o fluxo <c>facil-autorizacao</c>; é exclusivo para a API Fácil (webapi).
/// </summary>
public sealed class FacilGatewayIntegration(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor,
    IOptions<IntegrationsOptions> integrationsOptions
) : IFacilGatewayIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiFacil"
    ];

    /// <summary>
    /// Cabeçalhos da requisição ao BFF que não devem ser repassados ao APIM/Fácil (hop-by-hop, hop do host, chave APIM do servidor).
    /// <c>Content-Type</c> fica no <see cref="HttpContent"/>; não duplicar em <see cref="HttpRequestMessage.Headers"/>.
    /// <c>Accept-Encoding</c> não deve ser repassado (ex.: <c>br</c> do Postman): evita corpo comprimido que o cliente exibe como binário.
    /// </summary>
    private static readonly HashSet<string> DoNotForwardRequestHeaderNames = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        "Host",
        "Connection",
        "Transfer-Encoding",
        "Content-Length",
        "Expect",
        "Upgrade",
        "TE",
        "Content-Type",
        "Ocp-Apim-Subscription-Key",
        "Cookie",
        "Accept-Encoding",
    };

    /// <inheritdoc />
    public async Task<HttpResponseMessage> PostAsync(
        string pathRelativeToFacilRoot,
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    )
    {
        var normalized = pathRelativeToFacilRoot.Trim().TrimStart('/').Replace('\\', '/');
        if (string.IsNullOrEmpty(normalized))
        {
            throw new ArgumentException(
                "Informe o sufixo após /facil/ (ex.: Api/Beneficiario/Carencias).",
                nameof(pathRelativeToFacilRoot)
            );
        }

        if (normalized.Contains("..", StringComparison.Ordinal))
        {
            throw new ArgumentException("Caminho inválido.", nameof(pathRelativeToFacilRoot));
        }

        var requestUri = $"{ApiFacil.GatewayPrefix}/{normalized}";
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);

        var upstreamContentType = NormalizeContentTypeForFacilUpstream(contentType);
        request.Content = new FacilProxyRequestContent(requestBody, upstreamContentType);

        CopyIncomingHeadersToOutgoing(request);

        var subscriptionKey = _serviceOptions.SubscriptionKey?.Trim();
        if (string.IsNullOrEmpty(subscriptionKey))
        {
            throw new InvalidOperationException(
                "Integrations:Services:ApiFacil:SubscriptionKey não está configurada (ou está vazia)."
            );
        }

        request.Headers.TryAddWithoutValidation("Ocp-Apim-Subscription-Key", subscriptionKey);

        return await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Repassa cabeçalhos do cliente (ex.: <c>Authorization</c>, <c>OtherData</c> usado pelo Fácil em extrato IR)
    /// para a requisição ao gateway, exceto hop-by-hop e a chave de assinatura APIM (definida pelo BFF).
    /// </summary>
    private void CopyIncomingHeadersToOutgoing(HttpRequestMessage request)
    {
        var headers = httpContextAccessor.HttpContext?.Request.Headers;
        if (headers is null || headers.Count == 0)
        {
            return;
        }

        foreach (var pair in headers)
        {
            if (DoNotForwardRequestHeaderNames.Contains(pair.Key))
            {
                continue;
            }

            if (pair.Key.StartsWith("Proxy-", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            foreach (var value in pair.Value)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    request.Headers.TryAddWithoutValidation(pair.Key, value);
                }
            }
        }
    }

    /// <summary>
    /// Garante <c>application/json</c> quando o cliente omite o tipo (comum atrás de proxies) ou envia
    /// <c>text/plain</c> com corpo JSON (ex.: Test do APIM). A webapi Fácil usa formatters JSON no modelo <c>Filtro</c>.
    /// </summary>
    private static string NormalizeContentTypeForFacilUpstream(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
        {
            return "application/json; charset=utf-8";
        }

        var semicolon = contentType.IndexOf(';', StringComparison.Ordinal);
        var media = (semicolon >= 0 ? contentType[..semicolon] : contentType).Trim();
        if (!media.Equals("text/plain", StringComparison.OrdinalIgnoreCase))
        {
            return contentType;
        }

        return semicolon >= 0
            ? "application/json" + contentType[semicolon..]
            : "application/json; charset=utf-8";
    }

    /// <summary>
    /// Corpo HTTP que encaminha o stream sem tomar posse dele (evita <see cref="StreamContent"/> fechar <see cref="HttpRequest.Body"/>).
    /// </summary>
    private sealed class FacilProxyRequestContent : HttpContent
    {
        private readonly Stream _source;

        /// <summary>Inicializa o conteúdo com o stream da requisição recebida e o tipo MIME informado.</summary>
        /// <param name="source">Stream do corpo da requisição ao BFF.</param>
        /// <param name="contentType">Cabeçalho Content-Type do cliente; opcional.</param>
        public FacilProxyRequestContent(Stream source, string? contentType)
        {
            _source = source;
            if (
                !string.IsNullOrWhiteSpace(contentType)
                && MediaTypeHeaderValue.TryParse(contentType, out var parsed)
            )
            {
                Headers.ContentType = parsed;
            }
        }

        /// <inheritdoc />
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        {
            return _source.CopyToAsync(stream);
        }

        /// <inheritdoc />
        protected override bool TryComputeLength(out long length)
        {
            length = -1;
            return false;
        }
    }
}
