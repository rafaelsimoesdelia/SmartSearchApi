using vivestone.bff.Application.Models.MedHub.SmartSearch;
using vivestone.bff.Application.Services.MedHub.SmartSearch;

namespace vivestone.bff.Application.Models.MedHub.SmartSearch;

/// <summary>
/// Índice invertido keyword → especialidade para busca inteligente.
/// </summary>
public sealed class SpecialtySearchIndex
{
    private const double OverrideMatchConfidence = 0.92;
    private const double GeneratedMatchConfidence = 0.82;
    private const double StemOverrideMatchConfidence = 0.84;
    private const double StemGeneratedMatchConfidence = 0.76;
    private const double FuzzyOverrideMatchConfidence = 0.78;
    private const double FuzzyGeneratedMatchConfidence = 0.72;
    private const double FuzzyMinimumSimilarity = 0.82;
    private const double ConfidenceStepPerRank = 0.04;
    private const double MinimumMatchConfidence = 0.5;
    public const int DefaultMaxSuggestions = 6;

    private const int MinimumStemTokenLength = 4;

    /// <summary>
    /// Tamanho mínimo da consulta para habilitar match por "contains" (keyword contém o termo digitado),
    /// evitando casar fragmentos curtos demais.
    /// </summary>
    private const int MinimumContainsQueryLength = 4;

    /// <summary>
    /// Termos genéricos que não devem, sozinhos, relacionar uma consulta a uma especialidade
    /// por raiz lexical (ex.: "exame de sangue" não é oftalmologia por causa de "exame de vista").
    /// </summary>
    private static readonly HashSet<string> GenericStemStopwords = new(StringComparer.Ordinal)
    {
        "exame",
        "exames",
        "consulta",
        "consultas",
        "avaliacao",
        "avaliacoes",
        "teste",
        "testes",
        "procedimento",
        "procedimentos",
        "tratamento",
        "tratamentos",
        "especialista",
        "especialistas",
        "medico",
        "medica",
        "medicos",
        "medicas",
        "doenca",
        "doencas",
        "sintoma",
        "sintomas",
    };

    private readonly Dictionary<string, List<SpecialtyKeywordMapping>> _byKeyword;
    private readonly string[] _keywordsByLengthDesc;

    private enum MatchKind
    {
        Exact = 0,
        Stem = 1,
        Fuzzy = 2,
    }

    private readonly record struct ScoredMapping(SpecialtyKeywordMapping Mapping, MatchKind Kind);

    /// <summary>
    /// Cria índice com mapeamentos agrupados por keyword para lookup eficiente.
    /// </summary>
    public SpecialtySearchIndex(IReadOnlyList<SpecialtyKeywordMapping> mappings)
    {
        _byKeyword = new Dictionary<string, List<SpecialtyKeywordMapping>>(StringComparer.Ordinal);

        foreach (var mapping in mappings)
        {
            if (!_byKeyword.TryGetValue(mapping.Keyword, out var candidates))
            {
                candidates = [];
                _byKeyword[mapping.Keyword] = candidates;
            }

            candidates.Add(mapping);
        }

        _keywordsByLengthDesc = _byKeyword
            .Keys.OrderByDescending(static key => key.Length)
            .ToArray();
    }

    /// <summary>
    /// Resolve a melhor especialidade (atalho para a primeira sugestão).
    /// </summary>
    public SpecialtyMatch? Match(string normalizedQuery) =>
        MatchMany(normalizedQuery, maxSuggestions: 1).FirstOrDefault();

    /// <summary>
    /// Resolve especialidades sugeridas por match exato, raiz lexical e fuzzy.
    /// </summary>
    public IReadOnlyList<SpecialtyMatch> MatchMany(
        string normalizedQuery,
        int maxSuggestions = DefaultMaxSuggestions
    )
    {
        if (
            string.IsNullOrWhiteSpace(normalizedQuery)
            || _keywordsByLengthDesc.Length == 0
            || maxSuggestions <= 0
        )
        {
            return [];
        }

        var scoredCandidates = new List<ScoredMapping>();
        var exactKeywords = new HashSet<string>(StringComparer.Ordinal);
        var seen = new HashSet<(string Keyword, string EntryId)>();

        AddExactCandidates(normalizedQuery, scoredCandidates, exactKeywords);
        AddStemCandidates(normalizedQuery, exactKeywords, seen, scoredCandidates);
        AddContainsCandidates(normalizedQuery, exactKeywords, seen, scoredCandidates);

        if (scoredCandidates.Count == 0)
        {
            AddFuzzyCandidates(normalizedQuery, scoredCandidates);
        }

        if (scoredCandidates.Count == 0)
        {
            return [];
        }

        var rankedMappings = RankDistinctMappings(scoredCandidates, normalizedQuery);
        var limit = Math.Min(maxSuggestions, rankedMappings.Count);

        var matches = new List<SpecialtyMatch>(limit);
        for (var rank = 0; rank < limit; rank++)
        {
            var scored = rankedMappings[rank];
            matches.Add(
                new SpecialtyMatch(
                    scored.Mapping.Entry.Id,
                    scored.Mapping.Entry.Name,
                    CalculateConfidence(scored.Mapping.Source, rank, scored.Kind)
                )
            );
        }

        return matches;
    }

    /// <summary>
    /// Adiciona candidatos com keyword contida na consulta (tier mais longo).
    /// </summary>
    private void AddExactCandidates(
        string normalizedQuery,
        List<ScoredMapping> scoredCandidates,
        HashSet<string> exactKeywords
    )
    {
        var tierCandidates = FindBestTierCandidates(normalizedQuery);
        if (tierCandidates is null or { Count: 0 })
        {
            return;
        }

        foreach (var mapping in tierCandidates)
        {
            exactKeywords.Add(mapping.Keyword);
            scoredCandidates.Add(new ScoredMapping(mapping, MatchKind.Exact));
        }
    }

    /// <summary>
    /// Adiciona candidatos de outros grupos com raiz lexical compartilhada (ex.: emagrecimento ↔ emagrecer).
    /// </summary>
    private void AddStemCandidates(
        string normalizedQuery,
        HashSet<string> exactKeywords,
        HashSet<(string Keyword, string EntryId)> seen,
        List<ScoredMapping> scoredCandidates
    )
    {
        var queryTerms = BuildQueryTerms(normalizedQuery);

        foreach (var keyword in _byKeyword.Keys)
        {
            if (exactKeywords.Contains(keyword))
            {
                continue;
            }

            if (!IsStemRelatedToQuery(queryTerms, keyword))
            {
                continue;
            }

            foreach (var mapping in _byKeyword[keyword])
            {
                if (!seen.Add((mapping.Keyword, mapping.Entry.Id)))
                {
                    continue;
                }

                scoredCandidates.Add(new ScoredMapping(mapping, MatchKind.Stem));
            }
        }
    }

    /// <summary>
    /// Adiciona candidatos cujas keywords contêm o termo digitado (ex.: "pele" → "problema de pele",
    /// "pele seca"), ampliando o alcance para palavras que não batem exatamente com nenhuma keyword.
    /// </summary>
    private void AddContainsCandidates(
        string normalizedQuery,
        HashSet<string> exactKeywords,
        HashSet<(string Keyword, string EntryId)> seen,
        List<ScoredMapping> scoredCandidates
    )
    {
        if (normalizedQuery.Length < MinimumContainsQueryLength)
        {
            return;
        }

        foreach (var keyword in _byKeyword.Keys)
        {
            if (exactKeywords.Contains(keyword))
            {
                continue;
            }

            if (!keyword.Contains(normalizedQuery, StringComparison.Ordinal))
            {
                continue;
            }

            foreach (var mapping in _byKeyword[keyword])
            {
                if (!seen.Add((mapping.Keyword, mapping.Entry.Id)))
                {
                    continue;
                }

                scoredCandidates.Add(new ScoredMapping(mapping, MatchKind.Stem));
            }
        }
    }

    /// <summary>
    /// Monta os tokens relevantes da consulta para comparação de raiz, descartando termos genéricos
    /// (ex.: "exame", "consulta") que não caracterizam uma especialidade por si só.
    /// </summary>
    private static IReadOnlyList<string> BuildQueryTerms(string normalizedQuery)
    {
        return ExtractMeaningfulTokens(normalizedQuery);
    }

    /// <summary>
    /// Verifica se a keyword compartilha raiz lexical com algum token relevante da consulta,
    /// comparando token a token (evita falso positivo por prefixo genérico em keywords compostas).
    /// </summary>
    private static bool IsStemRelatedToQuery(IReadOnlyList<string> queryTerms, string keyword)
    {
        if (queryTerms.Count == 0)
        {
            return false;
        }

        var keywordTokens = ExtractMeaningfulTokens(keyword);
        if (keywordTokens.Count == 0)
        {
            return false;
        }

        foreach (var queryToken in queryTerms)
        {
            foreach (var keywordToken in keywordTokens)
            {
                if (SmartSearchPortugueseStemmer.ShareRoot(queryToken, keywordToken))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Extrai tokens com comprimento mínimo, ignorando termos genéricos (stopwords clínicas).
    /// </summary>
    private static IReadOnlyList<string> ExtractMeaningfulTokens(string value)
    {
        var tokens = new List<string>();

        foreach (var token in value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (token.Length < MinimumStemTokenLength || GenericStemStopwords.Contains(token))
            {
                continue;
            }

            tokens.Add(token);
        }

        return tokens;
    }

    /// <summary>
    /// Adiciona candidatos por similaridade textual quando não há match exato ou por raiz.
    /// </summary>
    private void AddFuzzyCandidates(string normalizedQuery, List<ScoredMapping> scoredCandidates)
    {
        var bestSimilarity = 0d;
        var bestKeywords = new List<string>();

        foreach (var keyword in _byKeyword.Keys)
        {
            if (!SmartSearchTextSimilarity.IsEligibleKeyword(keyword))
            {
                continue;
            }

            var similarity = SmartSearchTextSimilarity.Calculate(normalizedQuery, keyword);
            if (similarity < FuzzyMinimumSimilarity)
            {
                continue;
            }

            if (similarity > bestSimilarity + 0.0001d)
            {
                bestSimilarity = similarity;
                bestKeywords = [keyword];
                continue;
            }

            if (Math.Abs(similarity - bestSimilarity) <= 0.0001d)
            {
                bestKeywords.Add(keyword);
            }
        }

        foreach (var keyword in bestKeywords)
        {
            foreach (var mapping in _byKeyword[keyword])
            {
                scoredCandidates.Add(new ScoredMapping(mapping, MatchKind.Fuzzy));
            }
        }
    }

    /// <summary>
    /// Localiza candidatos do tier de keyword mais longa compatível com a consulta.
    /// </summary>
    private List<SpecialtyKeywordMapping>? FindBestTierCandidates(string normalizedQuery)
    {
        for (var index = 0; index < _keywordsByLengthDesc.Length; )
        {
            var keywordLength = _keywordsByLengthDesc[index].Length;
            List<SpecialtyKeywordMapping>? tierCandidates = null;

            while (
                index < _keywordsByLengthDesc.Length
                && _keywordsByLengthDesc[index].Length == keywordLength
            )
            {
                var keyword = _keywordsByLengthDesc[index];
                if (normalizedQuery.Contains(keyword, StringComparison.Ordinal))
                {
                    tierCandidates ??= [];
                    tierCandidates.AddRange(_byKeyword[keyword]);
                }

                index++;
            }

            if (tierCandidates is { Count: > 0 })
            {
                return tierCandidates;
            }
        }

        return null;
    }

    /// <summary>
    /// Deduplica por especialidade priorizando match exato &gt; raiz &gt; fuzzy e, dentro do mesmo tier:
    /// nome que contém o texto digitado, depois a especialidade com mais keywords casando o termo
    /// (relevância por frequência, ex.: "pele" → dermatologia, que concentra as keywords de pele).
    /// </summary>
    private static List<ScoredMapping> RankDistinctMappings(
        IReadOnlyList<ScoredMapping> candidates,
        string normalizedQuery
    )
    {
        bool NameContainsQuery(ScoredMapping candidate) =>
            SmartSearchTextNormalizer
                .Normalize(candidate.Mapping.Entry.Name)
                .Contains(normalizedQuery, StringComparison.Ordinal);

        return candidates
            .GroupBy(static candidate => candidate.Mapping.Entry.Id, StringComparer.Ordinal)
            .Select(static group => new
            {
                Best = group
                    .OrderBy(static candidate => candidate.Kind)
                    .ThenByDescending(static candidate => candidate.Mapping.Source)
                    .ThenBy(static candidate => candidate.Mapping.FragmentPriority)
                    .ThenByDescending(static candidate => candidate.Mapping.KeywordLength)
                    .ThenBy(static candidate => candidate.Mapping.Entry.Name.Length)
                    .ThenBy(
                        static candidate => candidate.Mapping.Entry.Name,
                        StringComparer.OrdinalIgnoreCase
                    )
                    .First(),
                MatchCount = group
                    .Where(static candidate =>
                        candidate.Mapping.Source == SpecialtyKeywordSource.Override
                    )
                    .Select(static candidate => candidate.Mapping.Keyword)
                    .Distinct(StringComparer.Ordinal)
                    .Count(),
            })
            .OrderBy(static candidate => candidate.Best.Kind)
            .ThenByDescending(candidate => NameContainsQuery(candidate.Best))
            .ThenByDescending(static candidate => candidate.MatchCount)
            .ThenByDescending(static candidate => candidate.Best.Mapping.Source)
            .ThenBy(static candidate => candidate.Best.Mapping.FragmentPriority)
            .ThenByDescending(static candidate => candidate.Best.Mapping.KeywordLength)
            .ThenBy(static candidate => candidate.Best.Mapping.Entry.Name.Length)
            .ThenBy(
                static candidate => candidate.Best.Mapping.Entry.Name,
                StringComparer.OrdinalIgnoreCase
            )
            .Select(static candidate => candidate.Best)
            .ToList();
    }

    /// <summary>
    /// Calcula confiança decrescente por posição e tipo de match.
    /// </summary>
    private static double CalculateConfidence(
        SpecialtyKeywordSource source,
        int rank,
        MatchKind matchKind
    )
    {
        var baseConfidence = (source, matchKind) switch
        {
            (SpecialtyKeywordSource.Override, MatchKind.Exact) => OverrideMatchConfidence,
            (SpecialtyKeywordSource.Override, MatchKind.Stem) => StemOverrideMatchConfidence,
            (SpecialtyKeywordSource.Override, MatchKind.Fuzzy) => FuzzyOverrideMatchConfidence,
            (_, MatchKind.Stem) => StemGeneratedMatchConfidence,
            (_, MatchKind.Fuzzy) => FuzzyGeneratedMatchConfidence,
            _ => GeneratedMatchConfidence,
        };

        var confidence = Math.Max(
            MinimumMatchConfidence,
            baseConfidence - rank * ConfidenceStepPerRank
        );

        return Math.Round(confidence, 2, MidpointRounding.AwayFromZero);
    }
}
