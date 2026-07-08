using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using vivestone.bff.Application.Exceptions;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Requests.MedHub;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

/// <summary>
/// Casos de uso MedHub (Rede Credenciada): exige JWT do app, valida CPF na busca por endereços e delega à integração HTTP.
/// </summary>
public sealed class MedHubService(
    IHttpContextAccessor httpContextAccessor,
    IMedHubIntegration medHubIntegration
) : IMedHubService
{
    private static readonly JsonElement EmptyJsonArray = ParseJson("[]");

    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly IMedHubIntegration _medHubIntegration = medHubIntegration;

    /// <inheritdoc />
    public Task<JsonElement> GetSpecialtyRegistrationsAsync(
        CancellationToken cancellationToken = default
    ) => _medHubIntegration.GetSpecialtyRegistrationsAsync(cancellationToken);

    /// <inheritdoc />
    public async Task<JsonElement> GetGooglePlacesAutocompleteAsync(
        string input,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(input) || input.Trim().Length < 3)
        {
            return EmptyJsonArray;
        }

        return await _medHubIntegration.GetGooglePlacesAutocompleteAsync(
            input.Trim(),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<JsonElement> GetGooglePlacesDetailsAsync(
        string placeId,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(placeId))
        {
            throw new ArgumentException("placeId é obrigatório.", nameof(placeId));
        }

        return _medHubIntegration.GetGooglePlacesDetailsAsync(placeId.Trim(), cancellationToken);
    }

    /// <inheritdoc />
    public async Task<JsonElement> GetTableItemsAsync(
        string filter,
        string healthPlanId,
        int page,
        int perPage,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(filter) || filter.Trim().Length < 3)
        {
            return EmptyJsonArray;
        }

        if (string.IsNullOrWhiteSpace(healthPlanId))
        {
            throw new ArgumentException("healthPlanId é obrigatório.", nameof(healthPlanId));
        }

        return await _medHubIntegration.GetTableItemsAsync(
            filter.Trim(),
            healthPlanId.Trim(),
            page,
            perPage,
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<JsonElement> SearchAddressesAsync(
        MedHubSearchAddressesRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.HealthPlanId))
        {
            throw new ArgumentException("healthPlanId é obrigatório.", nameof(request));
        }

        if (!string.IsNullOrWhiteSpace(request.Document))
        {
            var documentDigits = NormalizeCpf(request.Document);
            if (documentDigits.Length != 11)
            {
                throw new ArgumentException("document (CPF) inválido.", nameof(request));
            }

            var authenticatedDigits = NormalizeCpf(GetCpfFromClaims());
            if (!string.Equals(documentDigits, authenticatedDigits, StringComparison.Ordinal))
            {
                throw new CpfDocumentMismatchException();
            }
        }

        var query = MedHubAddressQueryBuilder.Build(request);
        return _medHubIntegration.GetAddressesAsync(query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<JsonElement> GetAddressDetailAsync(
        string addressId,
        string healthPlanId,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(addressId))
        {
            throw new ArgumentException("addressId é obrigatório.", nameof(addressId));
        }

        if (string.IsNullOrWhiteSpace(healthPlanId))
        {
            throw new ArgumentException("healthPlanId é obrigatório.", nameof(healthPlanId));
        }

        return _medHubIntegration.GetAddressByIdAsync(
            addressId.Trim(),
            healthPlanId.Trim(),
            cancellationToken
        );
    }

    /// <inheritdoc />
    public Task<JsonElement> GetSubnetAsync(
        string subnetId,
        string serviceProviderId,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(subnetId))
        {
            throw new ArgumentException("subnetId é obrigatório.", nameof(subnetId));
        }

        if (string.IsNullOrWhiteSpace(serviceProviderId))
        {
            throw new ArgumentException(
                "serviceProviderId é obrigatório.",
                nameof(serviceProviderId)
            );
        }

        return _medHubIntegration.GetSubnetAsync(
            subnetId.Trim(),
            serviceProviderId.Trim(),
            cancellationToken
        );
    }

    private static string NormalizeCpf(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return new string([.. value.Where(char.IsDigit)]); // validação de tamanho é realizada no chamador
    }

    private string GetCpfFromClaims()
    {
        var cpf = _httpContextAccessor.HttpContext?.User?.FindFirst("cpf")?.Value;
        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new UnauthorizedAccessException(
                "A claim 'cpf' não está presente no contexto de autenticação da sessão."
            );
        }

        return cpf;
    }

    private static JsonElement ParseJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}

/// <summary>
/// Monta a query string de <c>/address</c> compatível com o app (inclui parâmetros <c>type</c> e <c>specialtyRegistration</c> sem re-encode).
/// </summary>
internal static class MedHubAddressQueryBuilder
{
    public static string Build(MedHubSearchAddressesRequest r)
    {
        var parts = new List<string>();

        AppendEncoded(parts, "document", r.Document);
        AppendEncoded(parts, "healthPlanId", r.HealthPlanId);
        AppendRaw(parts, "type", r.Type);
        AppendEncoded(parts, "name", r.Name);
        AppendRaw(parts, "specialtyRegistration", r.SpecialtyRegistration);
        AppendEncoded(parts, "attendanceType", r.AttendanceType);

        if (r.EssentialNetwork == true)
        {
            parts.Add("essentialNetwork=true");
        }

        AppendEncoded(parts, "localizationType", r.LocalizationType);
        AppendDecimal(parts, "maxDistance", r.MaxDistance);
        AppendDecimal(parts, "lat", r.Lat);
        AppendDecimal(parts, "long", r.Long);
        AppendEncoded(parts, "osmId", r.OsmId);
        AppendEncoded(parts, "tableItemId", r.TableItemId);

        parts.Add(FormattableString.Invariant($"page={r.Page}"));
        parts.Add(FormattableString.Invariant($"perPage={r.PerPage}"));

        return string.Join("&", parts);
    }

    private static void AppendEncoded(List<string> parts, string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        parts.Add($"{key}={Uri.EscapeDataString(value.Trim())}");
    }

    private static void AppendRaw(List<string> parts, string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        parts.Add($"{key}={value.Trim()}");
    }

    private static void AppendDecimal(List<string> parts, string key, decimal? value)
    {
        if (value is null)
        {
            return;
        }

        parts.Add(
            $"{key}={Uri.EscapeDataString(value.Value.ToString(CultureInfo.InvariantCulture))}"
        );
    }
}
