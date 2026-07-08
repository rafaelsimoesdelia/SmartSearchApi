using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using vivestone.bff.Application.Exceptions;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Security;
using vivestone.bff.Application.Services.WebView;
using vivestone.bff.Core.Configuration;
using vivestone.bff.Core.Constants;
using vivestone.bff.Core.Dtos.Requests;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Enums;

namespace vivestone.bff.Application.Services.WebView;

/// <summary>
/// Obtém <c>dadosToken</c>, valida CPF da sessão e assina JWT para WebView.
/// </summary>
public sealed class WebViewTokenService(
    IDadosCadastraisService dadosCadastraisService,
    IJwtTokenGenerator jwtTokenGenerator,
    IHttpContextAccessor httpContextAccessor,
    IOptions<WebViewTokensOptions> options
) : IWebViewTokenService
{
    private readonly IDadosCadastraisService _dadosCadastraisService = dadosCadastraisService;
    private readonly IJwtTokenGenerator _jwtTokenGenerator = jwtTokenGenerator;
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly WebViewTokensOptions _options = options.Value;

    public async Task<WebViewTokenResponse> CreateTokenAsync(
        string tipo,
        DadosParticipanteRequest request,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var normalizedTipo = (tipo ?? string.Empty).Trim().ToLowerInvariant();
        if (!WebViewTokenTypes.All.Contains(normalizedTipo))
        {
            throw new ArgumentException(
                $"Tipo de WebView não suportado: '{tipo}'. Valores aceitos: {string.Join(", ", WebViewTokenTypes.All)}."
            );
        }

        if (!_options.Types.TryGetValue(normalizedTipo, out var typeOptions))
        {
            throw new ArgumentException($"Tipo de WebView não configurado: '{normalizedTipo}'.");
        }

        if (string.IsNullOrWhiteSpace(typeOptions.Secret))
        {
            throw new InvalidOperationException(
                $"Secret não configurado para WebView '{normalizedTipo}'."
            );
        }

        if (string.IsNullOrWhiteSpace(typeOptions.BaseUrl))
        {
            throw new InvalidOperationException(
                $"BaseUrl não configurada para WebView '{normalizedTipo}'."
            );
        }

        if (typeOptions.PayloadProfile == WebViewPayloadProfile.Loan)
        {
            if (
                string.IsNullOrWhiteSpace(typeOptions.Issuer)
                || string.IsNullOrWhiteSpace(typeOptions.Audience)
            )
            {
                throw new InvalidOperationException(
                    $"Issuer e Audience são obrigatórios para WebView '{normalizedTipo}'."
                );
            }
        }

        var participanteResponse = await _dadosCadastraisService
            .GetDadosParticipanteAsync(request)
            .ConfigureAwait(false);

        if (participanteResponse.Data is null)
        {
            throw new ArgumentException(
                "Não foi possível obter os dados do participante para gerar o token da WebView."
            );
        }

        ValidateSessionCpf(participanteResponse.Data);

        var now = DateTimeOffset.UtcNow;
        var ttl = TimeSpan.FromMinutes(typeOptions.TtlMinutes ?? _options.DefaultTtlMinutes);

        var payload = WebViewTokenPayloadBuilder.Build(
            typeOptions.PayloadProfile,
            participanteResponse.Data,
            now,
            ttl,
            typeOptions.Issuer,
            typeOptions.Audience
        );

        var token = _jwtTokenGenerator.GenerateTokenFromPayload(payload, typeOptions.Secret);
        var baseUrl = EnsureTokenBaseUrl(typeOptions.BaseUrl);
        var expiresAt = now.Add(ttl);

        return new WebViewTokenResponse { Url = $"{baseUrl}{token}", ExpiresAt = expiresAt };
    }

    private void ValidateSessionCpf(GetDadosTokenDataResponse participante)
    {
        var sessionCpf = NormalizeCpf(GetCpfFromClaims());
        var participanteCpf = NormalizeCpf(
            participante.Cpf?.ToString() ?? participante.CpfParticipante?.ToString()
        );

        if (
            string.IsNullOrEmpty(sessionCpf)
            || string.IsNullOrEmpty(participanteCpf)
            || !string.Equals(sessionCpf, participanteCpf, StringComparison.Ordinal)
        )
        {
            throw new CpfDocumentMismatchException();
        }
    }

    private string GetCpfFromClaims()
    {
        var cpf = _httpContextAccessor.HttpContext?.User?.FindFirst("cpf")?.Value;
        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new UnauthorizedAccessException(
                "A claim 'cpf' não está presente no contexto de autenticação da sessão."
            );
        }

        return cpf;
    }

    private static string NormalizeCpf(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length <= 11 ? digits : digits[..11];
    }

    private static string EnsureTokenBaseUrl(string baseUrl)
    {
        if (baseUrl.Contains("token=", StringComparison.OrdinalIgnoreCase))
        {
            return baseUrl;
        }

        var separator = baseUrl.Contains('?') ? "&" : "?";
        return $"{baseUrl}{separator}token=";
    }
}
