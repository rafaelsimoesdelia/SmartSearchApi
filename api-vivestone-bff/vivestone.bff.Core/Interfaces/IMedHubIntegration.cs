using System.Text.Json;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Cliente HTTP para a API MedHub (rede credenciada), sem autenticação do participante na origem —
/// o BFF aplica autenticação na borda e repassa chamadas GET.
/// </summary>
public interface IMedHubIntegration
{
    /// <summary>GET <c>/health-plan</c></summary>
    Task<JsonElement> GetHealthPlansAsync(CancellationToken cancellationToken = default);

    /// <summary>GET <c>/specialty-registration</c></summary>
    Task<JsonElement> GetSpecialtyRegistrationsAsync(CancellationToken cancellationToken = default);

    /// <summary>GET <c>/google-places/autocomplete</c></summary>
    Task<JsonElement> GetGooglePlacesAutocompleteAsync(
        string input,
        CancellationToken cancellationToken = default
    );

    /// <summary>GET <c>/google-places/details</c></summary>
    Task<JsonElement> GetGooglePlacesDetailsAsync(
        string placeId,
        CancellationToken cancellationToken = default
    );

    /// <summary>GET <c>/table-item</c></summary>
    Task<JsonElement> GetTableItemsAsync(
        string filter,
        string healthPlanId,
        int page,
        int perPage,
        CancellationToken cancellationToken = default
    );

    /// <summary>GET <c>/address</c> com query string já montada (documento validado na camada de aplicação).</summary>
    Task<JsonElement> GetAddressesAsync(
        string queryStringWithoutQuestionMark,
        CancellationToken cancellationToken = default
    );

    /// <summary>GET <c>/address/{id}</c></summary>
    Task<JsonElement> GetAddressByIdAsync(
        string addressId,
        string healthPlanId,
        CancellationToken cancellationToken = default
    );

    /// <summary>GET <c>/subnet/{id}</c></summary>
    Task<JsonElement> GetSubnetAsync(
        string subnetId,
        string serviceProviderId,
        CancellationToken cancellationToken = default
    );
}
