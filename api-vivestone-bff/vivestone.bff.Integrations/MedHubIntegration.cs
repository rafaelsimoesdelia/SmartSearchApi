using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using vivestone.bff.Core.Interfaces;
using vivestone.bff.Integrations.Configuration;

namespace vivestone.bff.Integrations;

/// <summary>
/// Implementação de <see cref="IMedHubIntegration"/> usando <see cref="HttpClient"/> dedicado (sem JWT do gateway Vivest).
/// </summary>
public sealed class MedHubIntegration(
    HttpClient httpClient,
    IOptions<IntegrationsOptions> integrationsOptions
) : IMedHubIntegration
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly MedHubOptions _medHub = integrationsOptions.Value.MedHub;

    /// <inheritdoc />
    public Task<JsonElement> GetHealthPlansAsync(CancellationToken cancellationToken = default) =>
        SendGetJsonAsync("health-plan", cancellationToken);

    /// <inheritdoc />
    public Task<JsonElement> GetSpecialtyRegistrationsAsync(
        CancellationToken cancellationToken = default
    ) => SendGetJsonAsync("specialty-registration", cancellationToken);

    /// <inheritdoc />
    public Task<JsonElement> GetGooglePlacesAutocompleteAsync(
        string input,
        CancellationToken cancellationToken = default
    )
    {
        var query = QueryHelpers.AddQueryString(
            "google-places/autocomplete",
            new Dictionary<string, string?> { ["input"] = input }
        );
        return SendGetJsonAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetGooglePlacesDetailsAsync(
        string placeId,
        CancellationToken cancellationToken = default
    )
    {
        var query = QueryHelpers.AddQueryString(
            "google-places/details",
            new Dictionary<string, string?> { ["placeId"] = placeId }
        );
        return SendGetJsonAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetTableItemsAsync(
        string filter,
        string healthPlanId,
        int page,
        int perPage,
        CancellationToken cancellationToken = default
    )
    {
        var query = QueryHelpers.AddQueryString(
            "table-item",
            new Dictionary<string, string?>
            {
                ["filter"] = filter,
                ["healthPlanId"] = healthPlanId,
                ["page"] = page.ToString(),
                ["perPage"] = perPage.ToString(),
            }
        );
        return SendGetJsonAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetAddressesAsync(
        string queryStringWithoutQuestionMark,
        CancellationToken cancellationToken = default
    )
    {
        var path = string.IsNullOrEmpty(queryStringWithoutQuestionMark)
            ? "address"
            : $"address?{queryStringWithoutQuestionMark}";
        return SendGetJsonAsync(path, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetAddressByIdAsync(
        string addressId,
        string healthPlanId,
        CancellationToken cancellationToken = default
    )
    {
        var relative = QueryHelpers.AddQueryString(
            $"address/{Uri.EscapeDataString(addressId)}",
            new Dictionary<string, string?> { ["healthPlanId"] = healthPlanId }
        );
        return SendGetJsonAsync(relative, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetSubnetAsync(
        string subnetId,
        string serviceProviderId,
        CancellationToken cancellationToken = default
    )
    {
        var relative = QueryHelpers.AddQueryString(
            $"subnet/{Uri.EscapeDataString(subnetId)}",
            new Dictionary<string, string?> { ["serviceProviderId"] = serviceProviderId }
        );
        return SendGetJsonAsync(relative, cancellationToken);
    }

    private async Task<JsonElement> SendGetJsonAsync(
        string relativePathAndQuery,
        CancellationToken cancellationToken
    )
    {
        var uri = BuildAbsoluteUri(relativePathAndQuery);

        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        request.Headers.TryAddWithoutValidation("Accept", "application/json");

        using var response = await _httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken
        );

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var document = await JsonDocument.ParseAsync(
            stream,
            cancellationToken: cancellationToken
        );
        return document.RootElement.Clone();
    }

    private Uri BuildAbsoluteUri(string relativePathAndQuery)
    {
        var baseText = _medHub.BaseUrl?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(baseText))
        {
            throw new InvalidOperationException(
                "Integrações MedHub não configuradas: defina Integrations:MedHub:BaseUrl."
            );
        }

        var root = baseText.EndsWith("/", StringComparison.Ordinal) ? baseText : baseText + "/";
        return new Uri(new Uri(root, UriKind.Absolute), relativePathAndQuery);
    }
}
