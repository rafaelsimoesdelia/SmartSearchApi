using System.Text.Json;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services.MedHub;

/// <summary>
/// Orquestra a consulta do catálogo MedHub e aplica ordenação alfabética por <c>name</c>.
/// </summary>
/// <remarks>
/// Depende de <see cref="IMedHubIntegration"/> para a chamada HTTP à origem e de
/// <see cref="IMedHubHealthPlanCatalogOrderer"/> para a regra de ordenação (DIP / SRP).
/// </remarks>
public sealed class MedHubHealthPlansService(
    IMedHubIntegration medHubIntegration,
    IMedHubHealthPlanCatalogOrderer catalogOrderer
) : IMedHubHealthPlansService
{
    private readonly IMedHubIntegration _medHubIntegration = medHubIntegration;
    private readonly IMedHubHealthPlanCatalogOrderer _catalogOrderer = catalogOrderer;

    /// <inheritdoc />
    public async Task<JsonElement> GetOrderedCatalogAsync(
        CancellationToken cancellationToken = default
    )
    {
        var upstreamCatalog = await _medHubIntegration
            .GetHealthPlansAsync(cancellationToken)
            .ConfigureAwait(false);

        return _catalogOrderer.OrderByNameAscending(upstreamCatalog);
    }
}
