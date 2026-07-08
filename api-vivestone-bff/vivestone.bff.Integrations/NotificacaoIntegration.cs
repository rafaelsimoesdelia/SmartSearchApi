using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;
using vivestone.bff.Core.Dtos.Responses.NotificacaoVivest;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Integrations;

/// <summary>
/// Proxy HTTP para Notificacao.Api.
/// Com <c>Integrations:Services:ApiNotificacao:ParticipantJwt</c> configurado, envia um Bearer alinhado ao
/// <c>JwtSettings</c> da API de notificação (claim <c>cpf</c>); caso contrário repassa o Bearer do cliente.
/// Mantém <c>Ocp-Apim-Subscription-Key</c> como na Adesão.
/// </summary>
public sealed class NotificacaoIntegration(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor
) : IntegrationBase(httpClient, httpContextAccessor), INotificacaoIntegration
{
    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services["ApiNotificacao"];    

    /// <inheritdoc />
    public async Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestListaPaginadaDto>
    > ListarAsync(
        string modulo,
        NotificacaoVivestListarQuery query,
        CancellationToken cancellationToken
    )
    {
        var pathTemplate = IntegrationApiPaths.ApiNotificacao.NotificacaoVivestUsuarioModulo;
        var path =
            pathTemplate.Replace("{modulo}", Uri.EscapeDataString(modulo))
            + $"?page={query.Page}&size={query.Size}";

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        request.Options.Set(IntegrationNameKey, "ApiNotificacao");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return (
            await response
                .Content.ReadFromJsonAsync<
                    NotificacaoVivestApiEnvelopeDto<NotificacaoVivestListaPaginadaDto>
                >(cancellationToken: cancellationToken)
                .ConfigureAwait(false)
        )!;
    }

    /// <inheritdoc />
    public async Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestNaoLidasCountDto>
    > ContarNaoLidasAsync(string modulo, CancellationToken cancellationToken)
    {
        var pathTemplate = ApiNotificacao.NotificacaoVivestUsuarioNaoLidasCount;
        var path = pathTemplate.Replace("{modulo}", Uri.EscapeDataString(modulo));        

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        var request = new HttpRequestMessage(HttpMethod.Get, path);

        request.Options.Set(IntegrationNameKey, "ApiNotificacao");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return (
            await response
                .Content.ReadFromJsonAsync<
                    NotificacaoVivestApiEnvelopeDto<NotificacaoVivestNaoLidasCountDto>
                >(cancellationToken: cancellationToken)
                .ConfigureAwait(false)
        )!;
    }

    /// <inheritdoc />
    public async Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestCriadaDto>> CriarAsync(
        string modulo,
        CriarNotificacaoVivestRequest body,
        CancellationToken cancellationToken
    )
    {
        var pathTemplate = IntegrationApiPaths.ApiNotificacao.NotificacaoVivestUsuarioModulo;
        var path = pathTemplate.Replace("{modulo}", Uri.EscapeDataString(modulo));       

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(body),
        };

        request.Options.Set(IntegrationNameKey, "ApiNotificacao");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return (
            await response
                .Content.ReadFromJsonAsync<
                    NotificacaoVivestApiEnvelopeDto<NotificacaoVivestCriadaDto>
                >(cancellationToken: cancellationToken)
                .ConfigureAwait(false)
        )!;
    }

    /// <inheritdoc />
    public async Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>
    > MarcarLidaAsync(long idNotificacaoUsuario, CancellationToken cancellationToken)
    {
        var pathTemplate = IntegrationApiPaths.ApiNotificacao.NotificacaoVivestUsuarioPorId;
        var path = pathTemplate.Replace("{idNotificacaoUsuario}", idNotificacaoUsuario.ToString());

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        var request = new HttpRequestMessage(HttpMethod.Put, path);

        request.Options.Set(IntegrationNameKey, "ApiNotificacao");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return (
            await response
                .Content.ReadFromJsonAsync<
                    NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>
                >(cancellationToken: cancellationToken)
                .ConfigureAwait(false)
        )!;
    }

    /// <inheritdoc />
    public async Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>
    > MarcarTodasLidasAsync(string modulo, CancellationToken cancellationToken)
    {
        var pathTemplate =
            ApiNotificacao
            .NotificacaoVivestUsuarioMarcarTodasLidas;
        var path = pathTemplate.Replace("{modulo}", Uri.EscapeDataString(modulo));

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        var request = new HttpRequestMessage(HttpMethod.Put, path);

        request.Options.Set(IntegrationNameKey, "ApiNotificacao");
        request.Options.Set(SkipAuthKey, false);
        request.Options.Set(DataKey, data);

        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient
            .SendAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return (
            await response
                .Content.ReadFromJsonAsync<
                    NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>
                >(cancellationToken: cancellationToken)
                .ConfigureAwait(false)
        )!;
    }

    public async Task ConfirmacaoSms(NotificacaoConfirmacaoSmsRequest request, CancellationToken cancellationToken)
    {
        string path = ApiNotificacao.NotificacaoConfirmacaoSms;

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        httpRequest.Options.Set(IntegrationNameKey, "ApiNotificacao");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);

    }

    public async Task ConfirmacaoEmail(NotificacaoConfirmacaoEmailRequest request, CancellationToken cancellationToken)
    {
        string path = ApiNotificacao.NotificacaoConfirmacaoEmail;

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        httpRequest.Options.Set(IntegrationNameKey, "ApiNotificacao");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);

    }

    public async Task Validar(NotificacaoValidarRequest request, CancellationToken cancellationToken)
    {
        string path = ApiNotificacao.NotificacaoConfirmacaoValidar;

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path);

        var aud = _serviceOptions.ParticipantJwt.Audience;
        var issuer = _serviceOptions.ParticipantJwt.Issuer;

        var data = CreateBaseData();
        data.Add("aud", aud);
        data.Add("iss", issuer);

        httpRequest.Options.Set(IntegrationNameKey, "ApiNotificacao");
        httpRequest.Options.Set(SkipAuthKey, false);
        httpRequest.Options.Set(DataKey, data);

        httpRequest.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var json = JsonSerializer.Serialize(request);
        httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

        await _httpClient.SendAsync(httpRequest, cancellationToken).ConfigureAwait(false);
    }
}
