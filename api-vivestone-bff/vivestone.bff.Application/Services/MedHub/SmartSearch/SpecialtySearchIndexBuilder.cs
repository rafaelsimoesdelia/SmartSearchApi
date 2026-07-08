using Microsoft.Extensions.Caching.Memory;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Constrói índice invertido combinando geração automática e overrides JSON.
/// </summary>
public sealed class SpecialtySearchIndexBuilder(
    ISpecialtyKeywordOverrideProvider overrideProvider,
    IMemoryCache memoryCache
) : ISpecialtySearchIndexBuilder
{
    private const string CacheKey = "medhub:specialty-search-index:v11";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    private readonly ISpecialtyKeywordOverrideProvider _overrideProvider = overrideProvider;
    private readonly IMemoryCache _memoryCache = memoryCache;

    /// <inheritdoc />
    public SpecialtySearchIndex Build(IReadOnlyList<SpecialtyCatalogEntry> catalog)
    {
        if (
            _memoryCache.TryGetValue(CacheKey, out SpecialtySearchIndex? cached)
            && cached is not null
        )
        {
            return cached;
        }

        var index = BuildIndex(catalog);
        _memoryCache.Set(CacheKey, index, CacheDuration);
        return index;
    }

    /// <summary>
    /// Materializa índice a partir do catálogo MedHub e overrides JSON.
    /// </summary>
    private SpecialtySearchIndex BuildIndex(IReadOnlyList<SpecialtyCatalogEntry> catalog)
    {
        var mappings = new List<SpecialtyKeywordMapping>();
        var seen = new HashSet<(string Keyword, string EntryId)>(
            capacity: Math.Max(catalog.Count * 32, 256)
        );

        AppendOverrideMappings(mappings, catalog, _overrideProvider.GetOverrides(), seen);
        AppendGeneratedMappings(mappings, catalog, seen);
        return new SpecialtySearchIndex(mappings);
    }

    /// <summary>
    /// Indexa palavras-chave geradas automaticamente a partir dos nomes oficiais.
    /// </summary>
    private static void AppendGeneratedMappings(
        List<SpecialtyKeywordMapping> mappings,
        IReadOnlyList<SpecialtyCatalogEntry> catalog,
        HashSet<(string Keyword, string EntryId)> seen
    )
    {
        foreach (var entry in catalog)
        {
            foreach (var keyword in SpecialtyNameKeywordGenerator.Generate(entry.Name))
            {
                AppendMapping(mappings, keyword, entry, SpecialtyKeywordSource.Generated, seen);
            }
        }
    }

    /// <summary>
    /// Indexa palavras-chave curadas em JSON externo.
    /// </summary>
    private static void AppendOverrideMappings(
        List<SpecialtyKeywordMapping> mappings,
        IReadOnlyList<SpecialtyCatalogEntry> catalog,
        IReadOnlyList<SpecialtyKeywordOverrideGroup> overrides,
        HashSet<(string Keyword, string EntryId)> seen
    )
    {
        foreach (var group in overrides)
        {
            for (var priority = 0; priority < group.SpecialtyNameContains.Count; priority++)
            {
                var fragment = group.SpecialtyNameContains[priority];
                foreach (var entry in ResolveEntriesByNameContains(catalog, fragment))
                {
                    foreach (var keyword in group.Keywords)
                    {
                        AppendMapping(
                            mappings,
                            keyword,
                            entry,
                            SpecialtyKeywordSource.Override,
                            seen,
                            priority
                        );
                    }
                }
            }
        }
    }

    /// <summary>
    /// Resolve entradas do catálogo cujo nome contém o fragmento alvo.
    /// </summary>
    private static IEnumerable<SpecialtyCatalogEntry> ResolveEntriesByNameContains(
        IReadOnlyList<SpecialtyCatalogEntry> catalog,
        string nameContainsFragment
    )
    {
        var normalizedFragment = SmartSearchTextNormalizer.Normalize(nameContainsFragment);
        if (string.IsNullOrWhiteSpace(normalizedFragment))
        {
            yield break;
        }

        foreach (var entry in catalog)
        {
            var normalizedName = SmartSearchTextNormalizer.Normalize(entry.Name);
            if (
                normalizedName.Contains(normalizedFragment, StringComparison.Ordinal)
                && !ShouldExcludeFragmentMatch(normalizedName, normalizedFragment)
            )
            {
                yield return entry;
            }
        }
    }

    /// <summary>
    /// Evita falsos positivos de fragmentos genéricos em especialidades de áreas distintas
    /// (ex.: "ortopedia" em maxilofacial, "endoscopia" digestiva em ginecológica/otorrino/pediátrica).
    /// </summary>
    private static bool ShouldExcludeFragmentMatch(string normalizedName, string normalizedFragment)
    {
        if (normalizedFragment.Equals("ortopedia", StringComparison.Ordinal))
        {
            return normalizedName.Contains("facial", StringComparison.Ordinal)
                || normalizedName.Contains("buco", StringComparison.Ordinal)
                || normalizedName.Contains("maxilo", StringComparison.Ordinal)
                || normalizedName.Contains("ortodontia", StringComparison.Ordinal);
        }

        if (normalizedFragment.Equals("endoscopia", StringComparison.Ordinal))
        {
            return normalizedName.Contains("ginecologica", StringComparison.Ordinal)
                || normalizedName.Contains("otorrino", StringComparison.Ordinal)
                || normalizedName.Contains("pediatrica", StringComparison.Ordinal);
        }

        return false;
    }

    /// <summary>
    /// Adiciona mapeamento evitando keywords duplicadas para a mesma especialidade.
    /// </summary>
    private static void AppendMapping(
        List<SpecialtyKeywordMapping> mappings,
        string keyword,
        SpecialtyCatalogEntry entry,
        SpecialtyKeywordSource source,
        HashSet<(string Keyword, string EntryId)> seen,
        int fragmentPriority = 0
    )
    {
        var normalizedKeyword = SmartSearchTextNormalizer.Normalize(keyword);
        if (string.IsNullOrWhiteSpace(normalizedKeyword) || normalizedKeyword.Length < 3)
        {
            return;
        }

        if (!seen.Add((normalizedKeyword, entry.Id)))
        {
            return;
        }

        mappings.Add(
            new SpecialtyKeywordMapping(
                normalizedKeyword,
                entry,
                normalizedKeyword.Length,
                source,
                fragmentPriority
            )
        );
    }
}
