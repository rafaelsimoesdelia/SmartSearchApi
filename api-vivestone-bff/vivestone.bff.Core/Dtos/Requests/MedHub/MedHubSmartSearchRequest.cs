using System.ComponentModel.DataAnnotations;

namespace vivestone.bff.Core.Dtos.Requests.MedHub;

/// <summary>
/// Corpo da requisição <c>POST /api/v1/medhub/smart-search</c>.
/// Combina palavra-chave clínica com os filtros da tela de rede credenciada (exceto CPF).
/// </summary>
/// <remarks>
/// A localização deve vir do Google Places (<see cref="Lat"/>, <see cref="Long"/>, <see cref="OsmId"/>, <see cref="LocalizationType"/>).
/// Não envie <see cref="SpecialtyRegistration"/> junto com <see cref="Keyword"/> — a especialidade é inferida automaticamente.
/// Campos obrigatórios: <see cref="HealthPlanId"/>, <see cref="Page"/> e <see cref="PerPage"/>.
/// </remarks>
public sealed class MedHubSmartSearchRequest
{
    /// <summary>
    /// Palavra-chave clínica (opcional): sintoma, exame ou parte do corpo (ex.: <c>emagrecimento</c>, <c>dor no corpo</c>, <c>dedo quebrado</c>).
    /// Quando vazia, a busca usa apenas os demais filtros informados.
    /// </summary>
    /// <example>emagrecimento</example>
    public string? Keyword { get; set; }

    /// <summary>Identificador do plano de saúde no MedHub.</summary>
    /// <example>019a9c2c-a661-72c8-a0ec-6dd087c7f135</example>
    [Required(ErrorMessage = "HealthPlanId é obrigatório.")]
    public string HealthPlanId { get; set; } = string.Empty;

    /// <summary>Tipo de estabelecimento MedHub (ex.: <c>PRONTO-ATENDIMENTO</c>).</summary>
    /// <example>PRONTO-ATENDIMENTO</example>
    public string? Type { get; set; }

    /// <summary>Nome do prestador credenciado — repassado ao MedHub como <c>name</c>.</summary>
    /// <example>PITANGUEIRAS</example>
    public string? ProviderName { get; set; }

    /// <summary>
    /// Especialidade escolhida na tela (ex.: ao clicar em uma sugestão). Quando preenchida, a busca filtra
    /// diretamente por ela no MedHub; quando vazia, a especialidade é inferida a partir de <see cref="Keyword"/>.
    /// </summary>
    public string? SpecialtyRegistration { get; set; }

    /// <summary>Tipo de atendimento (ex.: <c>PRESENTIAL</c>, <c>TELEMEDICINE</c>).</summary>
    /// <example>PRESENTIAL</example>
    public string? AttendanceType { get; set; }

    /// <summary>Quando <c>true</c>, filtra somente rede essencial.</summary>
    public bool? EssentialNetwork { get; set; }

    /// <summary>Modo de localização MedHub (ex.: <c>FILL_ADDRESS</c>, <c>RADIUS</c>).</summary>
    /// <example>FILL_ADDRESS</example>
    public string? LocalizationType { get; set; }

    /// <summary>Distância máxima em <b>metros</b> (ex.: <c>20000</c> = 20 km).</summary>
    /// <example>20000</example>
    public decimal? MaxDistance { get; set; }

    /// <summary>Latitude do endereço selecionado no autocomplete.</summary>
    /// <example>-23.0217198</example>
    public decimal? Lat { get; set; }

    /// <summary>Longitude do endereço selecionado no autocomplete.</summary>
    /// <example>-43.4904314</example>
    public decimal? Long { get; set; }

    /// <summary>Identificador do lugar (Google Places / OSM) retornado por <c>GET /google-places/details</c>.</summary>
    /// <example>ChIJaf-nuxvomwAR6r_8rjuW6x8</example>
    public string? OsmId { get; set; }

    /// <summary>Código ou id do procedimento da tabela MedHub.</summary>
    public string? TableItemId { get; set; }

    /// <summary>Página da paginação (padrão: 1).</summary>
    /// <example>1</example>
    public int Page { get; set; } = 1;

    /// <summary>Itens por página (padrão: 10).</summary>
    /// <example>10</example>
    public int PerPage { get; set; } = 10;
}
