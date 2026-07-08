using System.Net;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

/// <summary>
/// Encaminha chamadas ao produto <c>apis/squidex</c> no gateway (APIM injeta Bearer para www3).
/// </summary>
public sealed class SquidexIntegration(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor,
    IOptions<IntegrationsOptions> integrationsOptions
) : IntegrationBase(httpClient, httpContextAccessor), ISquidexIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        "ApiSquidex"
    ];

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetDocumentosAsync(CancellationToken cancellationToken) =>
        SendSquidexAsync(HttpMethod.Get, ApiSquidex.Documentos, content: null, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetModalAsync(Guid modalId, CancellationToken cancellationToken)
    {
        var path = ApiSquidex.ModalTemplate.Replace("{modalId}", modalId.ToString("D"), StringComparison.Ordinal);
        return SendSquidexAsync(HttpMethod.Get, path, content: null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetPesquisaAsync(CancellationToken cancellationToken)
    {
        var path = $"{ApiSquidex.PesquisaSiteSettings}?publish=true";
        return SendSquidexAsync(HttpMethod.Get, path, content: null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<HttpResponseMessage> PostPesquisaAsync(
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    )
    {
        var path = $"{ApiSquidex.PesquisaSiteSettings}?publish=true";
        return SendSquidexAsync(
            HttpMethod.Post,
            path,
            new SquidexProxyRequestContent(requestBody, contentType),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetNoticiasAsync(CancellationToken cancellationToken) =>
        SendSquidexAsync(HttpMethod.Get, ApiSquidex.NoticiasLista, content: null, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetNoticiaPorIdAsync(string noticiaId, CancellationToken cancellationToken)
    {
        EnsureSafePathSegment(noticiaId, nameof(noticiaId));
        var path = ApiSquidex.NoticiaPorIdTemplate.Replace(
            "{noticiaId}",
            Uri.EscapeDataString(noticiaId),
            StringComparison.Ordinal
        );
        return SendSquidexAsync(HttpMethod.Get, path, content: null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetAssetAsync(string idImagem, CancellationToken cancellationToken)
    {
        EnsureSafePathSegment(idImagem, nameof(idImagem));
        var path = ApiSquidex.AssetTemplate.Replace(
            "{idImagem}",
            Uri.EscapeDataString(idImagem),
            StringComparison.Ordinal
        );
        return SendSquidexAsync(HttpMethod.Get, path, content: null, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendSquidexAsync(
        HttpMethod method,
        string requestUri,
        HttpContent? content,
        CancellationToken cancellationToken
    )
    {
        using var request = new HttpRequestMessage(method, requestUri) { Content = content };

        var data = CreateBaseData();

        request.Options.Set(IntegrationNameKey, "ApiSquidex");
        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(DataKey, data);

        var subscriptionKey = _serviceOptions.SubscriptionKey?.Trim();
        if (string.IsNullOrEmpty(subscriptionKey))
        {
            throw new InvalidOperationException(
                "Integrations:Services:ApiSquidex:SubscriptionKey não está configurada (ou está vazia)."
            );
        }

        request.Headers.TryAddWithoutValidation("Ocp-Apim-Subscription-Key", subscriptionKey);

        return await _httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);
    }

    private static void EnsureSafePathSegment(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("Identificador obrigatório.", paramName);
        }

        if (value.Contains("..", StringComparison.Ordinal) || value.Contains('/', StringComparison.Ordinal))
        {
            throw new ArgumentException("Identificador inválido.", paramName);
        }
    }

    /// <summary>
    /// Corpo HTTP que encaminha o stream sem assumir posse (evita fechar <see cref="HttpRequest.Body"/>).
    /// </summary>
    private sealed class SquidexProxyRequestContent : HttpContent
    {
        private readonly Stream _source;

        public SquidexProxyRequestContent(Stream source, string? contentType)
        {
            _source = source;
            if (
                !string.IsNullOrWhiteSpace(contentType)
                && MediaTypeHeaderValue.TryParse(contentType, out var parsed)
            )
            {
                Headers.ContentType = parsed;
            }
            else
            {
                Headers.ContentType = new MediaTypeHeaderValue("application/json")
                {
                    CharSet = "utf-8",
                };
            }
        }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            _source.CopyToAsync(stream);

        protected override bool TryComputeLength(out long length)
        {
            length = -1;
            return false;
        }
    }
}
