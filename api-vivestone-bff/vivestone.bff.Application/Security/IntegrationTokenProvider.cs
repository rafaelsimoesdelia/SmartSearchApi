using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Application.Security;

/// <summary>
/// Emite JWT de integração para microsserviços que exigem <c>Authorization: Bearer</c> próprio (ex.: dados cadastrais)
/// e reutiliza tokens via cache (Redis / memória).
/// </summary>
/// <remarks>
/// Integrações que usam apenas <c>Ocp-Apim-Subscription-Key</c> no handler delegado (ex.: extrato de movimentação com <c>SkipAuth</c>)
/// não passam por este provedor.
/// </remarks>
public sealed class IntegrationTokenProvider(
    IJwtTokenGenerator jwtGenerator,
    IIntegrationTokenCache tokenCache,
    IOptions<IntegrationsOptions> options,
    ILogger<IntegrationTokenProvider> logger
) : IIntegrationTokenProvider
{
    private const string ApiDadosCadastraisName = "ApiDadosCadastrais";
    private const string ApiDadosCadastraisParticipantName = "ApiDadosCadastraisParticipant";
    private const string ApiNotificacaoName = "ApiNotificacao";

    /// <summary>Validade do JWT emitido para integrações (também usado no TTL do cache, com margem).</summary>
    public static readonly TimeSpan IntegrationJwtLifetime = TimeSpan.FromMinutes(10);

    private static readonly TimeSpan CacheTtlMargin = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan JwtExpirationClockSkew = TimeSpan.FromSeconds(30);

    private readonly IJwtTokenGenerator _jwtGenerator = jwtGenerator;
    private readonly IIntegrationTokenCache _tokenCache = tokenCache;
    private readonly IOptions<IntegrationsOptions> _options = options;
    private readonly ILogger<IntegrationTokenProvider> _logger = logger;

    /// <summary>
    /// Obtém ou gera o JWT de integração para o nome de integração informado, aplicando cache com TTL alinhado à expiração do token.
    /// </summary>
    /// <param name="integrationName">Identificador lógico da integração (ex.: <c>ApiDadosCadastrais</c>).</param>
    /// <param name="data">Claims mínimas exigidas pelo gerador (normalmente <c>cpf</c> ou conjunto empresa/registro/plano).</param>
    /// <returns>JWT assinado conforme segredo configurado em <see cref="IntegrationsOptions"/>.</returns>
    /// <exception cref="InvalidOperationException">Quando o nome da integração não possui emissor configurado neste provedor.</exception>
    /// <exception cref="KeyNotFoundException">Quando faltam chaves obrigatórias em <paramref name="data"/> para montar o token ou a chave de cache.</exception>
    public async Task<string> GetToken(string integrationName, IDictionary<string, string> data)
    {
        var cacheKey = BuildCacheKey(integrationName, data);

        var cachedToken = await _tokenCache.GetAsync(cacheKey);
        if (!string.IsNullOrWhiteSpace(cachedToken) && IsCachedJwtStillValid(cachedToken))
        {
            _logger.LogDebug(
                "Integração JWT: reutilizando token do cache (válido). Integration={IntegrationName}, CacheKey={CacheKey}",
                integrationName,
                cacheKey
            );
            return cachedToken;
        }

        if (!string.IsNullOrWhiteSpace(cachedToken))
        {
            _logger.LogDebug(
                "Integração JWT: token em cache expirado ou inválido; gerando novo. Integration={IntegrationName}, CacheKey={CacheKey}",
                integrationName,
                cacheKey
            );
        }
        else
        {
            _logger.LogDebug(
                "Integração JWT: sem token em cache; gerando novo. Integration={IntegrationName}, CacheKey={CacheKey}",
                integrationName,
                cacheKey
            );
        }

        var expiresIn = IntegrationJwtLifetime;
        var ttl = expiresIn.Subtract(CacheTtlMargin);

        var token = integrationName switch
        {
            ApiDadosCadastraisName => _jwtGenerator.GenerateToken(
                data,
                _options.Value.Services[integrationName].JwtSecret,
                expiresIn
            ),
            ApiDadosCadastraisParticipantName => _jwtGenerator.GenerateToken(
                data,
                _options.Value.Services[ApiDadosCadastraisName].JwtSecretParticipant,
                expiresIn
            ),
            ApiNotificacaoName => _jwtGenerator.GenerateToken(
                data,
                _options.Value.Services[ApiNotificacaoName].ParticipantJwt.SecretKey,
                expiresIn
            ),
            _ => throw new InvalidOperationException("Integração desconhecida"),
        };

        await _tokenCache.SetAsync(cacheKey, token, ttl);

        return token;
    }

    /// <summary>
    /// Chave padrão: <c>token:{integração}:{cpf}</c>.
    /// Para dados de participante (empresa + matrícula + plano): <c>token:ApiDadosCadastrais:dadosToken:{codEmpresa}:{numRegistro}:{numPlano}</c>.
    /// </summary>
    internal static string BuildCacheKey(string integrationName, IDictionary<string, string> data)
    {
        if (
            (
                string.Equals(integrationName, ApiDadosCadastraisName, StringComparison.Ordinal)
                || string.Equals(
                    integrationName,
                    ApiDadosCadastraisParticipantName,
                    StringComparison.Ordinal
                )
            )
            && data.TryGetValue("Organization", out var emp)
            && data.TryGetValue("Registration", out var reg)
            && data.TryGetValue("numPlano", out var plano)
            && !string.IsNullOrWhiteSpace(emp)
            && !string.IsNullOrWhiteSpace(reg)
            && !string.IsNullOrWhiteSpace(plano)
        )
        {
            return $"token:{integrationName}:dadosToken:{emp}:{reg}:{plano}";
        }

        if (!data.TryGetValue("cpf", out var cpf) || string.IsNullOrWhiteSpace(cpf))
        {
            throw new KeyNotFoundException("A chave 'cpf' é obrigatória no payload de integração.");
        }

        return $"token:{integrationName}:{cpf}";
    }

    private static bool IsCachedJwtStillValid(string jwt)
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
}
