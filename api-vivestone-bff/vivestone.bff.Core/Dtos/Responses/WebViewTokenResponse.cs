namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// URL pronta para abertura em WebView no app.
/// </summary>
public sealed record WebViewTokenResponse
{
    /// <summary>URL completa com JWT na query string, pronta para o <c>WebView</c>.</summary>
    public required string Url { get; init; }

    public required DateTimeOffset ExpiresAt { get; init; }
}
