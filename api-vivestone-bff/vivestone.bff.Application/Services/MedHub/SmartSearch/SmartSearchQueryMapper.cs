using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;
using vivestone.bff.Core.Dtos.Requests.MedHub;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Combina filtros da tela MedHub com a especialidade inferida pela palavra-chave.
/// </summary>
public sealed class SmartSearchQueryMapper : ISmartSearchQueryMapper
{
    /// <inheritdoc />
    public MedHubSearchAddressesRequest Map(
        MedHubSmartSearchRequest request,
        ParsedSearchIntent intent
    )
    {
        var medHubRequest = new MedHubSearchAddressesRequest
        {
            HealthPlanId = request.HealthPlanId.Trim(),
            Type = TrimOrNull(request.Type),
            Name = TrimOrNull(request.ProviderName),
            AttendanceType = TrimOrNull(request.AttendanceType),
            EssentialNetwork = request.EssentialNetwork,
            LocalizationType = TrimOrNull(request.LocalizationType),
            MaxDistance = request.MaxDistance,
            Lat = request.Lat,
            Long = request.Long,
            OsmId = TrimOrNull(request.OsmId),
            TableItemId = TrimOrNull(request.TableItemId),
            Page = request.Page,
            PerPage = request.PerPage,
        };

        ApplyInferredSpecialty(medHubRequest, intent);
        return medHubRequest;
    }

    /// <summary>
    /// Aplica a especialidade na busca quando ela é única (consulta não ambígua) ou quando a
    /// palavra-chave é idêntica a uma especialidade (match exato prevalece sobre as sugestões relacionadas).
    /// </summary>
    private static void ApplyInferredSpecialty(
        MedHubSearchAddressesRequest request,
        ParsedSearchIntent intent
    )
    {
        if (intent.Specialties.Count == 0)
        {
            return;
        }

        if (!intent.HasExactSpecialty && intent.Specialties.Count != 1)
        {
            return;
        }

        request.SpecialtyRegistration = intent.Specialties[0].Name;
    }

    /// <summary>
    /// Remove espaços e converte string vazia em null.
    /// </summary>
    private static string? TrimOrNull(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }
}
