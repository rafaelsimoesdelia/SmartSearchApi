namespace vivestone.bff.Application.Models.MedHub.SmartSearch;

/// <summary>
/// Entrada do catálogo MedHub <c>/specialty-registration</c> normalizada para resolução de intenção.
/// </summary>
public sealed record SpecialtyCatalogEntry(string Id, string Name, string? ExternalId);

/// <summary>
/// Especialidade identificada a partir da palavra-chave clínica.
/// </summary>
public sealed record SpecialtyMatch(string Id, string Name, double Confidence);

/// <summary>
/// Intenção extraída de uma palavra-chave clínica (sintoma, exame ou parte do corpo).
/// </summary>
/// <param name="OriginalQuery">Consulta original informada pelo usuário.</param>
/// <param name="Specialties">Especialidades resolvidas (a primeira é a principal/exata quando aplicável).</param>
/// <param name="HasExactSpecialty">
/// Indica que a palavra-chave é idêntica ao nome de uma especialidade do catálogo. Nesse caso a
/// primeira da lista é a exata (usada na busca) e as demais são sugestões relacionadas por fuzzy.
/// </param>
public sealed record ParsedSearchIntent(
    string OriginalQuery,
    IReadOnlyList<SpecialtyMatch> Specialties,
    bool HasExactSpecialty = false
);

/// <summary>
/// Mensagens de regra de negócio da busca inteligente.
/// </summary>
public static class SmartSearchMessages
{
    public const string NoSpecialtyForKeyword =
        "Nenhuma especialidade identificada para a palavra-chave informada.";
}
