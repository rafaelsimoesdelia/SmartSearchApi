namespace vivestone.bff.Integrations.Configuration;

/// <summary>
/// Alinhado ao <c>JwtSettings</c> da API de Notificação: emite um Bearer curto com claim <c>cpf</c>
/// para o caminho de validação de sessão participante (evita cair no fluxo legado <c>idSecret</c>).
/// </summary>
public sealed class ParticipantJwtForwardOptions
{
    /// <summary>Segredo simétrico (mesmo valor que a API de Notificação usa em JwtSettings:SecretKey).</summary>
    public string SecretKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;
}
