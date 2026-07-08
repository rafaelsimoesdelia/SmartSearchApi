using vivestone.bff.Application.Interfaces.MedHub;

using vivestone.bff.Application.Models.MedHub.SmartSearch;



namespace vivestone.bff.Application.Services.MedHub.SmartSearch;



/// <summary>

/// Extrai especialidades de palavra-chave clínica via índice de keywords.

/// </summary>

public sealed class SearchIntentParser(ISpecialtyIntentResolver specialtyIntentResolver)

    : ISearchIntentParser

{

    private readonly ISpecialtyIntentResolver _specialtyIntentResolver = specialtyIntentResolver;



    /// <inheritdoc />

    public ParsedSearchIntent Parse(string query, IReadOnlyList<SpecialtyCatalogEntry> catalog)

    {

        var sanitizedQuery = SanitizeQuery(query);

        var specialties = _specialtyIntentResolver.Resolve(sanitizedQuery, catalog);

        var hasExactSpecialty = HasExactSpecialty(sanitizedQuery, specialties);

        return new ParsedSearchIntent(
            OriginalQuery: query.Trim(),
            Specialties: specialties,
            HasExactSpecialty: hasExactSpecialty
        );

    }



    /// <summary>

    /// Detecta quando a palavra-chave é idêntica ao nome da especialidade principal (primeira da lista).

    /// </summary>

    private static bool HasExactSpecialty(

        string sanitizedQuery,

        IReadOnlyList<SpecialtyMatch> specialties

    )

    {

        if (specialties.Count == 0)

        {

            return false;

        }

        var normalizedQuery = SmartSearchTextNormalizer.Normalize(sanitizedQuery);

        return SmartSearchTextNormalizer

            .Normalize(specialties[0].Name)

            .Equals(normalizedQuery, StringComparison.Ordinal);

    }



    /// <summary>

    /// Normaliza espaços da consulta original antes da interpretação.

    /// </summary>

    private static string SanitizeQuery(string query) =>

        string.IsNullOrWhiteSpace(query) ? string.Empty : query.Trim();

}


