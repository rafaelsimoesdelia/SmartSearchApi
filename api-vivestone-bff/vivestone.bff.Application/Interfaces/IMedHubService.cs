using System.Text.Json;
using vivestone.bff.Core.Dtos.Requests.MedHub;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Operações MedHub expostas pelo BFF ao app autenticado (proxy com políticas de segurança).
/// </summary>
public interface IMedHubService
{
    Task<JsonElement> GetSpecialtyRegistrationsAsync(CancellationToken cancellationToken = default);

    Task<JsonElement> GetGooglePlacesAutocompleteAsync(
        string input,
        CancellationToken cancellationToken = default
    );

    Task<JsonElement> GetGooglePlacesDetailsAsync(
        string placeId,
        CancellationToken cancellationToken = default
    );

    Task<JsonElement> GetTableItemsAsync(
        string filter,
        string healthPlanId,
        int page,
        int perPage,
        CancellationToken cancellationToken = default
    );

    Task<JsonElement> SearchAddressesAsync(
        MedHubSearchAddressesRequest request,
        CancellationToken cancellationToken = default
    );

    Task<JsonElement> GetAddressDetailAsync(
        string addressId,
        string healthPlanId,
        CancellationToken cancellationToken = default
    );

    Task<JsonElement> GetSubnetAsync(
        string subnetId,
        string serviceProviderId,
        CancellationToken cancellationToken = default
    );
}
