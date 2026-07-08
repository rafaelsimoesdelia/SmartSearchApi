using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Busca o JWT em <c>Authorize/Token</c> no gateway e reutiliza via <see cref="IIntegrationTokenCache"/>
/// (Redis com fallback em memória) enquanto o token estiver válido.
/// </summary>
public sealed class ExtratoPrevidenciarioAccessTokenProvider(
    IOptions<IntegrationsOptions> integrationsOptions,
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor,
    IIntegrationTokenCache tokenCache,
    ILogger<ExtratoPrevidenciarioAccessTokenProvider> logger
) : IntegrationBase(httpClient, httpContextAccessor), IExtratoPrevidenciarioAccessTokenProvider
{
    private const string IntegrationName = "ApiExtratoPrevidenciario";
    private static readonly TimeSpan DefaultCacheTtl = TimeSpan.FromHours(23);
    private static readonly TimeSpan CacheTtlMargin = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan JwtExpirationClockSkew = TimeSpan.FromSeconds(30);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly IntegrationServiceOptions _serviceOptions = integrationsOptions.Value.Services[
        IntegrationName
    ];

    /// <inheritdoc />
    public async Task<string> GetBearerTokenAsync(
        string organization,
        string registration,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(organization))
        {
            throw new ArgumentException("organization é obrigatório.", nameof(organization));
        }

        if (string.IsNullOrWhiteSpace(registration))
        {
            throw new ArgumentException("registration é obrigatório.", nameof(registration));
        }

        var cpf = GetCpf();
        var deviceId =
            HttpContextAccessor.HttpContext?.User?.FindFirst("deviceId")?.Value ?? "unknown";
        var cacheKey =
            $"token:{IntegrationName}:authorize:{cpf}:{deviceId}:{organization}:{registration}";

        var cached = await tokenCache.GetAsync(cacheKey);
        if (!string.IsNullOrWhiteSpace(cached) && IsJwtStillValid(cached))
        {
            logger.LogInformation(
                "Token api-extrato reutilizado do cache (empresa {Organization}, matrícula {Registration}, chave {CacheKeySuffix}).",
                organization,
                registration,
                $"{cpf}:{deviceId}"
            );
            return cached;
        }

        logger.LogInformation(
            "Token api-extrato não encontrado no cache ou expirado; chamando Authorize/Token (empresa {Organization}, matrícula {Registration}).",
            organization,
            registration
        );

        var path = IntegrationApiPaths
            .ApiExtratoPrevidenciario.AuthorizeToken.Replace(
                "{organization}",
                Uri.EscapeDataString(organization)
            )
            .Replace("{registration}", Uri.EscapeDataString(registration));

        var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Options.Set(SkipAuthKey, true);
        request.Options.Set(IntegrationNameKey, IntegrationName);
        request.Headers.Add("Ocp-Apim-Subscription-Key", _serviceOptions.SubscriptionKey);

        var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<ExtratoAuthorizeTokenResponse>(
            JsonOptions,
            cancellationToken
        );

        var token = payload?.JwtToken;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new InvalidOperationException("Resposta de Authorize/Token não contém jwtToken.");
        }

        var ttl = ResolveCacheTtl(token);
        await tokenCache.SetAsync(cacheKey, token, ttl);

        logger.LogInformation(
            "Token api-extrato obtido no gateway e armazenado em cache por {TtlSeconds:F0}s (empresa {Organization}, matrícula {Registration}).",
            ttl.TotalSeconds,
            organization,
            registration
        );

        return token;
    }

    private static bool IsJwtStillValid(string jwt)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            if (!handler.CanReadToken(jwt))
            {
                return false;
            }

            var token = handler.ReadJwtToken(jwt);
            return token.ValidTo > DateTime.UtcNow.Add(JwtExpirationClockSkew);
        }
        catch
        {
            return false;
        }
    }

    private static TimeSpan ResolveCacheTtl(string jwt)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);
            var remaining = token.ValidTo - DateTime.UtcNow.Add(JwtExpirationClockSkew);
            if (remaining <= CacheTtlMargin)
            {
                return TimeSpan.Zero;
            }

            return remaining.Subtract(CacheTtlMargin);
        }
        catch
        {
            return DefaultCacheTtl;
        }
    }
}
