namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Resposta de <c>GET …/Authorize/Token/{{organization}}/{{registration}}</c> no gateway api-extrato.
/// </summary>
public sealed class ExtratoAuthorizeTokenResponse
{
    /// <summary>JWT emitido pelo microsserviço de extrato (HS512, claims organization e registration).</summary>
    public string? JwtToken { get; set; }
}
