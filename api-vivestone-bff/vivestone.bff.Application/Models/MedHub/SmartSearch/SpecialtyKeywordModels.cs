namespace vivestone.bff.Application.Models.MedHub.SmartSearch;

/// <summary>
/// Grupo de palavras-chave curadas que apontam para especialidades por nome parcial.
/// </summary>
public sealed class SpecialtyKeywordOverrideGroup
{
    /// <summary>Termos leigos ou frases compostas definidos pelo produto.</summary>
    public IReadOnlyList<string> Keywords { get; init; } = [];

    /// <summary>Fragmentos do nome oficial MedHub usados para resolver a especialidade.</summary>
    public IReadOnlyList<string> SpecialtyNameContains { get; init; } = [];
}

/// <summary>
/// Entrada do índice invertido keyword → especialidade.
/// </summary>
public sealed record SpecialtyKeywordMapping(
    string Keyword,
    SpecialtyCatalogEntry Entry,
    int KeywordLength,
    SpecialtyKeywordSource Source,
    int FragmentPriority = 0
);

/// <summary>Origem da palavra-chave no índice de busca.</summary>
public enum SpecialtyKeywordSource
{
    /// <summary>Gerada automaticamente a partir do nome oficial.</summary>
    Generated = 0,

    /// <summary>Definida manualmente em arquivo de overrides.</summary>
    Override = 1,
}
