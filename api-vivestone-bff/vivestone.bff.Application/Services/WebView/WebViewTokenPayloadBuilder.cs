using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Enums;

namespace vivestone.bff.Application.Services.WebView;

/// <summary>
/// Monta o payload JWT de WebView a partir do pacote <c>dadosToken</c>.
/// </summary>
public static class WebViewTokenPayloadBuilder
{
    public static Dictionary<string, object> Build(
        WebViewPayloadProfile profile,
        GetDadosTokenDataResponse data,
        DateTimeOffset now,
        TimeSpan ttl,
        string? issuer = null,
        string? audience = null
    )
    {
        return profile switch
        {
            WebViewPayloadProfile.Loan => BuildLoan(data, now, ttl, issuer, audience),
            WebViewPayloadProfile.IrpfDocuments => BuildIrpfDocuments(data, now, ttl),
            _ => BuildDadosTokenFull(data, now, ttl),
        };
    }

    public static Dictionary<string, object> BuildDadosTokenFull(
        GetDadosTokenDataResponse data,
        DateTimeOffset now,
        TimeSpan ttl
    )
    {
        var iat = now.ToUnixTimeSeconds();
        var exp = now.Add(ttl).ToUnixTimeSeconds();
        var cpfDigits = ResolveCpfDigits(data);

        return new Dictionary<string, object>
        {
            ["numIdntfRptant"] = data.NumIdntfRptant ?? 0,
            ["nomePlano"] = data.NomePlano ?? string.Empty,
            ["cpfParticipante"] = data.CpfParticipante ?? ParseCpfLong(cpfDigits),
            ["perfil"] = data.Perfil ?? string.Empty,
            ["admissao"] = data.Admissao ?? string.Empty,
            ["numeroPlano"] = data.NumeroPlano ?? string.Empty,
            ["nbf"] = iat,
            ["contribuicoes"] = data.Contribuicoes ?? Array.Empty<object>(),
            ["organization"] = data.Organization ?? string.Empty,
            ["nomeParticipante"] = data.NomeParticipante ?? string.Empty,
            ["cpf"] = cpfDigits,
            ["adesaoPlano"] = data.AdesaoPlano ?? string.Empty,
            ["celular"] = data.Celular ?? string.Empty,
            ["registration"] = data.Registration ?? string.Empty,
            ["dataNascimento"] = data.DataNascimento ?? string.Empty,
            ["exp"] = exp,
            ["iat"] = iat,
            ["email"] = data.Email ?? string.Empty,
        };
    }

    public static Dictionary<string, object> BuildLoan(
        GetDadosTokenDataResponse data,
        DateTimeOffset now,
        TimeSpan ttl,
        string? issuer,
        string? audience
    )
    {
        var iat = now.ToUnixTimeSeconds();
        var exp = now.Add(ttl).ToUnixTimeSeconds();
        var cpfDigits = ResolveCpfDigits(data);
        var displayName = (data.NomeParticipante ?? string.Empty).Trim();

        if (string.IsNullOrEmpty(displayName))
        {
            displayName = "Participante Vivest";
        }

        return new Dictionary<string, object>
        {
            ["iss"] = issuer ?? string.Empty,
            ["aud"] = audience ?? string.Empty,
            ["cpfParticipante"] = cpfDigits,
            ["cpf"] = cpfDigits,
            ["name"] = displayName,
            ["nomeParticipante"] = displayName,
            ["nbf"] = iat,
            ["iat"] = iat,
            ["exp"] = exp,
        };
    }

    public static Dictionary<string, object> BuildIrpfDocuments(
        GetDadosTokenDataResponse data,
        DateTimeOffset now,
        TimeSpan ttl
    )
    {
        var iat = now.ToUnixTimeSeconds();
        var exp = now.Add(ttl).ToUnixTimeSeconds();
        var cpfDigits = ResolveCpfDigits(data);
        var nome = (data.NomeParticipante ?? string.Empty).Trim().ToUpperInvariant();

        return new Dictionary<string, object>
        {
            ["cpfParticipante"] = ParseCpfLong(cpfDigits),
            ["cpf"] = cpfDigits,
            ["organization"] = data.Organization ?? string.Empty,
            ["nomeParticipante"] = nome,
            ["registration"] = data.Registration ?? string.Empty,
            ["nbf"] = iat,
            ["iat"] = iat,
            ["exp"] = exp,
        };
    }

    private static string ResolveCpfDigits(GetDadosTokenDataResponse data)
    {
        if (data.Cpf is > 0)
        {
            return data.Cpf.Value.ToString();
        }

        if (data.CpfParticipante is > 0)
        {
            return data.CpfParticipante.Value.ToString();
        }

        return string.Empty;
    }

    private static long ParseCpfLong(string cpfDigits) =>
        long.TryParse(cpfDigits, out var parsed) ? parsed : 0L;
}
