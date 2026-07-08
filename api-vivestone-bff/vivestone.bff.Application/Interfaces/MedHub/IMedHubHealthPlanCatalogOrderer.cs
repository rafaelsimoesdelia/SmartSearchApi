using System.Text.Json;

namespace vivestone.bff.Application.Interfaces.MedHub;

/// <summary>
/// Responsável por ordenar o catálogo de planos de saúde MedHub retornado como JSON.
/// </summary>
/// <remarks>
/// Separa a regra de ordenação da orquestração HTTP (SRP). Implementações devem preservar
/// o formato original de cada objeto do array, alterando apenas a sequência dos elementos.
/// </remarks>
public interface IMedHubHealthPlanCatalogOrderer
{
    /// <summary>
    /// Reordena os itens de um array JSON em ordem alfabética ascendente pelo campo <c>name</c>.
    /// </summary>
    /// <param name="catalog">
    /// Elemento raiz retornado pela API MedHub (<c>GET /health-plan</c>).
    /// Deve ser um array JSON; outros formatos são devolvidos sem alteração.
    /// A ordenação é alfabética, case-insensitive e accent-insensitive, compatível com
    /// <c>InvariantGlobalization</c> (sem cultura ICU específica).
    /// </param>
    /// <returns>
    /// Novo <see cref="JsonElement"/> representando o catálogo ordenado.
    /// Itens sem <c>name</c> válido permanecem no final, na ordem relativa entre si.
    /// </returns>
    JsonElement OrderByNameAscending(JsonElement catalog);
}
