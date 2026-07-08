using System.Text.Json;

namespace vivestone.bff.Application.Interfaces.MedHub;

/// <summary>
/// Caso de uso do endpoint <c>GET /api/v1/medhub/health-plans</c>.
/// </summary>
/// <remarks>
/// Obtém o catálogo na origem MedHub e aplica políticas de apresentação do BFF
/// (ordenação alfabética por <c>name</c>) antes de devolver ao cliente autenticado.
/// </remarks>
public interface IMedHubHealthPlansService
{
    /// <summary>
    /// Consulta o catálogo de planos na API MedHub e retorna a lista ordenada por <c>name</c>.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelamento da operação.</param>
    /// <returns>
    /// Array JSON de planos de saúde, com a mesma estrutura da origem, ordenado alfabeticamente.
    /// </returns>
    Task<JsonElement> GetOrderedCatalogAsync(CancellationToken cancellationToken = default);
}
