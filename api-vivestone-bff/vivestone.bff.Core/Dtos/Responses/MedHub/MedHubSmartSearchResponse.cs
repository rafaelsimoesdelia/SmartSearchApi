using System.Text.Json;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses.MedHub;

/// <summary>
/// Resposta da busca inteligente com especialidades inferidas e resultados MedHub.
/// </summary>
public sealed class MedHubSmartSearchResponse
{
    /// <summary>Quantidade de resultados retornados nesta página.</summary>
    /// <example>1</example>
    [JsonPropertyOrder(1)]
    public int TotalResults { get; set; }

    /// <summary>Página atual.</summary>
    [JsonPropertyOrder(2)]
    public int Page { get; set; }

    /// <summary>Tamanho da página.</summary>
    [JsonPropertyOrder(3)]
    public int PerPage { get; set; }

    /// <summary>Lista de endereços/prestadores retornada pelo MedHub.</summary>
    [JsonPropertyOrder(4)]
    public JsonElement Results { get; set; }

    /// <summary>Palavra-chave clínica enviada no body.</summary>
    /// <example>emagrecimento</example>
    [JsonPropertyOrder(5)]
    public string Keyword { get; set; } = string.Empty;

    /// <summary>Especialidades sugeridas a partir da palavra-chave.</summary>
    [JsonPropertyOrder(6)]
    public InterpretedSearchIntentDto InterpretedIntent { get; set; } = new();

    /// <summary>Filtros efetivamente enviados ao MedHub <c>GET /address</c> (editáveis no app).</summary>
    [JsonPropertyOrder(7)]
    public SmartSearchEditableFiltersDto EditableFilters { get; set; } = new();
}

/// <summary>Intenção inferida a partir da palavra-chave clínica.</summary>
public sealed class InterpretedSearchIntentDto
{
    /// <summary>Especialidades sugeridas, ordenadas por relevância (maior confiança primeiro).</summary>
    public IReadOnlyList<SpecialtyIntentDto> Specialties { get; set; } = [];

    /// <summary><c>true</c> quando há mais de uma especialidade sugerida (consulta ambígua).</summary>
    public bool AmbiguousSpecialty { get; set; }

    /// <summary>Confiança da melhor sugestão (0 a 1).</summary>
    public double Confidence { get; set; }
}

/// <summary>Especialidade inferida na busca inteligente.</summary>
public sealed class SpecialtyIntentDto
{
    /// <summary>Id no catálogo MedHub.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>Nome da especialidade (valor de <c>specialtyRegistration</c> no MedHub).</summary>
    /// <example>NUTRICIONISTA</example>
    public string Name { get; set; } = string.Empty;

    /// <summary>Score de confiança (0 a 1).</summary>
    /// <example>0.92</example>
    public double Confidence { get; set; }
}

/// <summary>Filtros repassados ao MedHub na busca de endereços.</summary>
public sealed class SmartSearchEditableFiltersDto
{
    /// <example>PRONTO-ATENDIMENTO</example>
    public string? Type { get; set; }

    /// <summary>
    /// Especialidade usada na busca MedHub. <c>null</c> quando há múltiplas sugestões — o app deve escolher uma especialidade.
    /// </summary>
    public string? SpecialtyRegistration { get; set; }

    /// <summary>Nome do prestador credenciado (mesmo campo do request).</summary>
    /// <example>PITANGUEIRAS</example>
    public string? ProviderName { get; set; }

    /// <example>PRESENTIAL</example>
    public string? AttendanceType { get; set; }

    public bool? EssentialNetwork { get; set; }

    /// <example>FILL_ADDRESS</example>
    public string? LocalizationType { get; set; }

    /// <example>20000</example>
    public decimal? MaxDistance { get; set; }

    /// <example>-23.0217198</example>
    public decimal? Lat { get; set; }

    /// <example>-43.4904314</example>
    public decimal? Long { get; set; }

    /// <example>ChIJaf-nuxvomwAR6r_8rjuW6x8</example>
    public string? OsmId { get; set; }

    public string? TableItemId { get; set; }
}
