using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Interfaces.MedHub;

/// <summary>
/// Fornece overrides curados de palavras-chave para especialidades MedHub.
/// </summary>
public interface ISpecialtyKeywordOverrideProvider
{
    /// <summary>
    /// Obtém grupos de keywords definidos externamente (JSON), sem hardcode em código.
    /// </summary>
    IReadOnlyList<SpecialtyKeywordOverrideGroup> GetOverrides();
}

/// <summary>
/// Constrói índice invertido de palavras-chave a partir do catálogo MedHub e overrides.
/// </summary>
public interface ISpecialtySearchIndexBuilder
{
    /// <summary>
    /// Gera índice de busca para resolver especialidades a partir de texto livre.
    /// </summary>
    SpecialtySearchIndex Build(IReadOnlyList<SpecialtyCatalogEntry> catalog);
}
