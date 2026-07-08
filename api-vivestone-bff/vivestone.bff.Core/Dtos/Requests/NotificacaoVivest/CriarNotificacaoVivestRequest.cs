using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;

/// <summary>Corpo para criação de notificação (destinatário = CPF do JWT na API de notificação).</summary>
public sealed class CriarNotificacaoVivestRequest
{
    [JsonPropertyName("desNotificacao")]
    public string DesNotificacao { get; set; } = string.Empty;

    [JsonPropertyName("desTextoCustomizado")]
    public string? DesTextoCustomizado { get; set; }

    [JsonPropertyName("indPossuiLink")]
    public string? IndPossuiLink { get; set; }

    [JsonPropertyName("desLink")]
    public string? DesLink { get; set; }

    [JsonPropertyName("dataExpiracao")]
    public DateTime? DataExpiracao { get; set; }
}
