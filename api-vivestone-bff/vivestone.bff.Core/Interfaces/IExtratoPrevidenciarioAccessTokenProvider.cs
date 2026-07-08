namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Obtém o JWT do extrato previdenciário (<c>GET …/Authorize/Token/{{organization}}/{{registration}}</c>) com cache distribuído.
/// </summary>
public interface IExtratoPrevidenciarioAccessTokenProvider
{
    /// <summary>
    /// Retorna um Bearer válido para chamadas a <c>api-extrato</c> (rentabilidade, etc.).
    /// </summary>
    /// <param name="organization">Código da empresa (organization no extrato).</param>
    /// <param name="registration">Matrícula do participante.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task<string> GetBearerTokenAsync(
        string organization,
        string registration,
        CancellationToken cancellationToken = default
    );
}
