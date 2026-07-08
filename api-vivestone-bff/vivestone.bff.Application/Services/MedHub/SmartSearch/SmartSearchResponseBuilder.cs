using System.Text.Json;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;
using vivestone.bff.Core.Dtos.Requests.MedHub;
using vivestone.bff.Core.Dtos.Responses.MedHub;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Constrói resposta enriquecida da busca inteligente para o frontend.
/// </summary>
public sealed class SmartSearchResponseBuilder : ISmartSearchResponseBuilder
{
    /// <inheritdoc />
    public MedHubSmartSearchResponse Build(
        MedHubSmartSearchRequest request,
        ParsedSearchIntent intent,
        MedHubSearchAddressesRequest medHubRequest,
        JsonElement results
    )
    {
        var (pageResults, totalResults) = BuildResults(request, intent, medHubRequest, results);

        return new MedHubSmartSearchResponse
        {
            Keyword = intent.OriginalQuery,
            InterpretedIntent = BuildIntent(intent),
            EditableFilters = BuildEditableFilters(medHubRequest),
            Results = pageResults,
            TotalResults = totalResults,
            Page = request.Page,
            PerPage = request.PerPage,
        };
    }

    /// <summary>
    /// Com uma especialidade (escolhida na tela ou única inferida), repassa a página paginada pelo MedHub.
    /// Com múltiplas especialidades (fan-out), filtra o lote juntado e pagina localmente.
    /// </summary>
    private static (JsonElement PageResults, int TotalResults) BuildResults(
        MedHubSmartSearchRequest request,
        ParsedSearchIntent intent,
        MedHubSearchAddressesRequest medHubRequest,
        JsonElement results
    )
    {
        // Fan-out ambíguo (múltiplas especialidades, sem filtro server-side): junta os lotes e pagina localmente.
        // Nos demais casos (especialidade única/escolhida ou busca só por filtros), o MedHub já paginou: repassa direto.
        var isFanOut = medHubRequest.SpecialtyRegistration is null && intent.Specialties.Count > 1;
        if (!isFanOut)
        {
            return (results, CountResults(results));
        }

        var filtered = SmartSearchAddressResultsFilter.Filter(results, intent.Specialties);

        var page = request.Page < 1 ? 1 : request.Page;
        var perPage = request.PerPage < 1 ? 1 : request.PerPage;

        var pageItems = filtered.Skip((page - 1) * perPage).Take(perPage);

        return (SmartSearchAddressResultsFilter.ToJsonArray(pageItems), filtered.Count);
    }

    /// <summary>
    /// Monta DTO de intenção interpretada com score global.
    /// </summary>
    private static InterpretedSearchIntentDto BuildIntent(ParsedSearchIntent intent)
    {
        return new InterpretedSearchIntentDto
        {
            Specialties = intent
                .Specialties.Select(static specialty => new SpecialtyIntentDto
                {
                    Id = specialty.Id,
                    Name = specialty.Name,
                    Confidence = Math.Round(specialty.Confidence, 2, MidpointRounding.AwayFromZero),
                })
                .ToArray(),
            AmbiguousSpecialty = !intent.HasExactSpecialty && intent.Specialties.Count > 1,
            Confidence = intent.Specialties.Count > 0
                ? Math.Round(intent.Specialties[0].Confidence, 2, MidpointRounding.AwayFromZero)
                : 0d,
        };
    }

    /// <summary>
    /// Expõe filtros MedHub aplicados para edição via chips no frontend.
    /// </summary>
    private static SmartSearchEditableFiltersDto BuildEditableFilters(
        MedHubSearchAddressesRequest medHubRequest
    )
    {
        return new SmartSearchEditableFiltersDto
        {
            Type = medHubRequest.Type,
            SpecialtyRegistration = medHubRequest.SpecialtyRegistration,
            ProviderName = medHubRequest.Name,
            AttendanceType = medHubRequest.AttendanceType,
            EssentialNetwork = medHubRequest.EssentialNetwork,
            LocalizationType = medHubRequest.LocalizationType,
            MaxDistance = medHubRequest.MaxDistance,
            Lat = medHubRequest.Lat,
            Long = medHubRequest.Long,
            OsmId = medHubRequest.OsmId,
            TableItemId = medHubRequest.TableItemId,
        };
    }

    /// <summary>
    /// Conta itens quando o payload MedHub é um array JSON.
    /// </summary>
    private static int CountResults(JsonElement results) =>
        results.ValueKind == JsonValueKind.Array ? results.GetArrayLength() : 0;
}
