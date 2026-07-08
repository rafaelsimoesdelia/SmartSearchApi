using vivestone.bff.Core.Enums;

namespace vivestone.bff.Core.Configuration;

/// <summary>
/// Configuração por tipo de WebView (URL base, secret e perfil de payload).
/// </summary>
public sealed class WebViewTokenTypeOptions
{
    public string BaseUrl { get; set; } = string.Empty;

    public string Secret { get; set; } = string.Empty;

    public int? TtlMinutes { get; set; }

    public string? Issuer { get; set; }

    public string? Audience { get; set; }

    public WebViewPayloadProfile PayloadProfile { get; set; } =
        WebViewPayloadProfile.DadosTokenFull;
}
