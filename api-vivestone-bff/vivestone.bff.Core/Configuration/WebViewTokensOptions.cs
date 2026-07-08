namespace vivestone.bff.Core.Configuration;

/// <summary>
/// Opções de emissão de JWT para WebViews externas (Fase 9 — kits / portal).
/// </summary>
public sealed class WebViewTokensOptions
{
    public const string SectionName = "WebViewTokens";

    public int DefaultTtlMinutes { get; set; } = 30;

    public Dictionary<string, WebViewTokenTypeOptions> Types { get; set; } =
        new(StringComparer.OrdinalIgnoreCase);
}
