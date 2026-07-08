using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Resolve especialidade usando índice dinâmico (catálogo MedHub + overrides JSON).
/// </summary>
public sealed class SpecialtyIntentResolver(ISpecialtySearchIndexBuilder searchIndexBuilder)
    : ISpecialtyIntentResolver
{
    private readonly ISpecialtySearchIndexBuilder _searchIndexBuilder = searchIndexBuilder;

    /// <inheritdoc />
    public IReadOnlyList<SpecialtyMatch> Resolve(
        string query,
        IReadOnlyList<SpecialtyCatalogEntry> catalog
    )
    {
        if (string.IsNullOrWhiteSpace(query) || catalog.Count == 0)
        {
            return [];
        }

        var normalizedQuery = SmartSearchTextNormalizer.Normalize(query);

        var index = _searchIndexBuilder.Build(catalog);
        var matches = index.MatchMany(normalizedQuery);

        var exactSpecialty = FindExactCatalogMatch(normalizedQuery, catalog);
        if (exactSpecialty is null)
        {
            return matches;
        }

        // Palavra-chave idêntica a uma especialidade: usa a exata como principal (busca precisa)
        // e mantém as relacionadas (fuzzy/override) como sugestões, sem duplicar a exata.
        var suggestions = new List<SpecialtyMatch>(matches.Count + 1) { exactSpecialty };
        suggestions.AddRange(
            matches.Where(match =>
                !match.Id.Equals(exactSpecialty.Id, StringComparison.Ordinal)
            )
        );

        return suggestions;
    }

    /// <summary>
    /// Localiza a especialidade do catálogo cujo nome é idêntico à palavra-chave normalizada.
    /// </summary>
    private static SpecialtyMatch? FindExactCatalogMatch(
        string normalizedQuery,
        IReadOnlyList<SpecialtyCatalogEntry> catalog
    )
    {
        foreach (var entry in catalog)
        {
            if (
                SmartSearchTextNormalizer.Normalize(entry.Name).Equals(
                    normalizedQuery,
                    StringComparison.Ordinal
                )
            )
            {
                return new SpecialtyMatch(entry.Id, entry.Name, 1d);
            }
        }

        return null;
    }
}
