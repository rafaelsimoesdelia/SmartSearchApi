using System.Text.Json;
using vivestone.bff.Application.Exceptions;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;
using vivestone.bff.Core.Dtos.Requests.MedHub;
using vivestone.bff.Core.Dtos.Responses.MedHub;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Orquestra inferência de especialidade por palavra-chave e consulta MedHub com filtros da tela.
/// </summary>
public sealed class MedHubSmartSearchService(
    ISpecialtyCatalogProvider specialtyCatalogProvider,
    ISearchIntentParser searchIntentParser,
    ISmartSearchQueryMapper smartSearchQueryMapper,
    IMedHubService medHubService,
    ISmartSearchResponseBuilder smartSearchResponseBuilder
) : IMedHubSmartSearchService
{
    /// <summary>
    /// Máximo de endereços buscados por especialidade quando a consulta é ambígua (filtro server-side no MedHub).
    /// </summary>
    private const int PerSpecialtyFetchSize = 100;

    private readonly ISpecialtyCatalogProvider _specialtyCatalogProvider = specialtyCatalogProvider;
    private readonly ISearchIntentParser _searchIntentParser = searchIntentParser;
    private readonly ISmartSearchQueryMapper _smartSearchQueryMapper = smartSearchQueryMapper;
    private readonly IMedHubService _medHubService = medHubService;
    private readonly ISmartSearchResponseBuilder _smartSearchResponseBuilder =
        smartSearchResponseBuilder;

    /// <inheritdoc />
    public async Task<MedHubSmartSearchResponse> SearchAsync(
        MedHubSmartSearchRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidateRequest(request);

        var chosenSpecialty = TrimOrNull(request.SpecialtyRegistration);
        var keyword = TrimOrNull(request.Keyword);

        var catalog = await _specialtyCatalogProvider
            .GetCatalogAsync(cancellationToken)
            .ConfigureAwait(false);

        var intent = keyword is null
            ? new ParsedSearchIntent(string.Empty, [], HasExactSpecialty: false)
            : _searchIntentParser.Parse(keyword, catalog);

        // Só exige especialidade quando o usuário digitou uma palavra-chave e não escolheu especialidade.
        // Sem palavra-chave e sem especialidade escolhida, a busca usa apenas os demais filtros da tela.
        if (chosenSpecialty is null && keyword is not null)
        {
            EnsureSpecialtyIdentified(intent);
        }

        var medHubRequest = _smartSearchQueryMapper.Map(request, intent);

        var upstreamResults = await FetchResultsAsync(
                medHubRequest,
                intent,
                chosenSpecialty,
                cancellationToken
            )
            .ConfigureAwait(false);

        return _smartSearchResponseBuilder.Build(request, intent, medHubRequest, upstreamResults);
    }

    /// <summary>
    /// Decide a estratégia de busca: especialidade escolhida na tela, especialidade única ou fan-out ambíguo.
    /// </summary>
    private async Task<JsonElement> FetchResultsAsync(
        MedHubSearchAddressesRequest medHubRequest,
        ParsedSearchIntent intent,
        string? chosenSpecialty,
        CancellationToken cancellationToken
    )
    {
        // Usuário escolheu uma especialidade (chip): filtra direto por ela (server-side, paginação no MedHub).
        if (chosenSpecialty is not null)
        {
            medHubRequest.SpecialtyRegistration = chosenSpecialty;
            return await _medHubService
                .SearchAddressesAsync(medHubRequest, cancellationToken)
                .ConfigureAwait(false);
        }

        // Match exato: busca precisa pela especialidade digitada (as relacionadas ficam só como sugestão).
        // Múltiplas especialidades sugeridas (ambíguo): consulta por especialidade e junta os resultados.
        if (!intent.HasExactSpecialty && intent.Specialties.Count > 1)
        {
            return await FetchAndMergePerSpecialtyAsync(medHubRequest, intent, cancellationToken)
                .ConfigureAwait(false);
        }

        // Especialidade única inferida ou exata: já aplicada em medHubRequest pelo mapper.
        return await _medHubService
            .SearchAddressesAsync(medHubRequest, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Remove espaços e converte string vazia em null.
    /// </summary>
    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>
    /// Com múltiplas especialidades, consulta o MedHub por especialidade (server-side, em paralelo),
    /// junta os resultados na ordem de confiança e remove endereços duplicados.
    /// </summary>
    private async Task<JsonElement> FetchAndMergePerSpecialtyAsync(
        MedHubSearchAddressesRequest baseRequest,
        ParsedSearchIntent intent,
        CancellationToken cancellationToken
    )
    {
        var tasks = intent
            .Specialties.Select(specialty =>
                _medHubService.SearchAddressesAsync(
                    BuildPerSpecialtyRequest(baseRequest, specialty.Name),
                    cancellationToken
                )
            )
            .ToArray();

        var responses = await Task.WhenAll(tasks).ConfigureAwait(false);

        return MergeDistinctAddresses(responses);
    }

    /// <summary>
    /// Clona os filtros da tela aplicando a especialidade alvo e o lote máximo por especialidade.
    /// </summary>
    private static MedHubSearchAddressesRequest BuildPerSpecialtyRequest(
        MedHubSearchAddressesRequest baseRequest,
        string specialtyRegistration
    ) =>
        new()
        {
            Document = baseRequest.Document,
            HealthPlanId = baseRequest.HealthPlanId,
            Type = baseRequest.Type,
            Name = baseRequest.Name,
            SpecialtyRegistration = specialtyRegistration,
            AttendanceType = baseRequest.AttendanceType,
            EssentialNetwork = baseRequest.EssentialNetwork,
            LocalizationType = baseRequest.LocalizationType,
            MaxDistance = baseRequest.MaxDistance,
            Lat = baseRequest.Lat,
            Long = baseRequest.Long,
            OsmId = baseRequest.OsmId,
            TableItemId = baseRequest.TableItemId,
            Page = 1,
            PerPage = PerSpecialtyFetchSize,
        };

    /// <summary>
    /// Concatena arrays de endereços preservando a ordem e descartando ids repetidos.
    /// </summary>
    private static JsonElement MergeDistinctAddresses(IReadOnlyList<JsonElement> responses)
    {
        var merged = new List<JsonElement>();
        var seenAddressIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var response in responses)
        {
            if (response.ValueKind != JsonValueKind.Array)
            {
                continue;
            }

            foreach (var address in response.EnumerateArray())
            {
                if (!TryGetAddressId(address, out var addressId) || seenAddressIds.Add(addressId))
                {
                    merged.Add(address.Clone());
                }
            }
        }

        return SmartSearchAddressResultsFilter.ToJsonArray(merged);
    }

    /// <summary>
    /// Extrai o id do endereço para deduplicação entre especialidades.
    /// </summary>
    private static bool TryGetAddressId(JsonElement address, out string addressId)
    {
        if (
            address.ValueKind == JsonValueKind.Object
            && address.TryGetProperty("id", out var idProperty)
            && idProperty.ValueKind == JsonValueKind.String
        )
        {
            addressId = idProperty.GetString()!;
            return true;
        }

        addressId = string.Empty;
        return false;
    }

    /// <summary>
    /// Valida parâmetros mínimos da busca inteligente.
    /// </summary>
    private static void ValidateRequest(MedHubSmartSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.HealthPlanId))
        {
            throw new ArgumentException("healthPlanId é obrigatório.", nameof(request));
        }

        if (request.Page < 1)
        {
            throw new ArgumentException("page é obrigatório e deve ser maior que 0.", nameof(request));
        }

        if (request.PerPage < 1)
        {
            throw new ArgumentException(
                "perPage é obrigatório e deve ser maior que 0.",
                nameof(request)
            );
        }
    }

    /// <summary>
    /// Garante que a palavra-chave mapeou ao menos uma especialidade do catálogo.
    /// </summary>
    private static void EnsureSpecialtyIdentified(ParsedSearchIntent intent)
    {
        if (intent.Specialties.Count == 0)
        {
            throw new SmartSearchNotFoundException(SmartSearchMessages.NoSpecialtyForKeyword);
        }
    }
}
