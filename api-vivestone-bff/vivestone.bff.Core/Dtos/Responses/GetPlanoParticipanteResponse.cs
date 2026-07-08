using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Representa os dados do plano de previdência retornados pela API de extrato de movimentação (upstream),
/// após agregação de plano de benefício e situação do participante.
/// </summary>
public sealed class GetPlanoParticipanteResponse
{
    /// <summary>
    /// Descrição do plano de benefício (texto institucional).
    /// </summary>
    [JsonPropertyName("descricao")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Número de inscrição do plano no órgão regulador (CNPB ou equivalente conforme origem).
    /// </summary>
    [JsonPropertyName("cnpb")]
    public string Cnpb { get; set; } = string.Empty;

    /// <summary>
    /// Identificador numérico associado ao CNPJ do plano na origem (contrato JSON do microsserviço).
    /// </summary>
    [JsonPropertyName("cnpj")]
    public decimal Cnpj { get; set; }

    /// <summary>
    /// Situação do participante no plano (descrição da situação cadastral).
    /// </summary>
    [JsonPropertyName("situacao")]
    public string Situacao { get; set; } = string.Empty;
}
