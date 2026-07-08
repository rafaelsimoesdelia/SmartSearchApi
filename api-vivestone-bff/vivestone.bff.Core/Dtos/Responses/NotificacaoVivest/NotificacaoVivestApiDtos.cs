using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses.NotificacaoVivest;

/// <summary>Envelope REST retornado pela Notificacao.Api (NotificacaoVivest).</summary>
public sealed class NotificacaoVivestApiEnvelopeDto<TData>
    where TData : class
{
    [JsonPropertyName("status")]
    public string Status { get; init; } = "success";

    [JsonPropertyName("message")]
    public string? Message { get; init; }

    [JsonPropertyName("data")]
    public TData? Data { get; init; }
}

/// <summary>Itens da página + metadados de paginação.</summary>
public sealed class NotificacaoVivestListaPaginadaDto
{
    [JsonPropertyName("content")]
    public List<NotificacaoVivestItemDto> Content { get; init; } = [];

    [JsonPropertyName("totalElements")]
    public int TotalElements { get; init; }

    [JsonPropertyName("totalPages")]
    public int TotalPages { get; init; }

    [JsonPropertyName("page")]
    public int Page { get; init; }

    [JsonPropertyName("size")]
    public int Size { get; init; }

    [JsonPropertyName("numberOfElements")]
    public int NumberOfElements { get; init; }
}

/// <summary>Representação de uma notificação na listagem.</summary>
public sealed class NotificacaoVivestItemDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }

    [JsonPropertyName("desNotificacao")]
    public string? DesNotificacao { get; init; }

    [JsonPropertyName("desTextoCustomizado")]
    public string? DesTextoCustomizado { get; init; }

    [JsonPropertyName("dataCadastro")]
    public DateTime DataCadastro { get; init; }

    [JsonPropertyName("dataLeitura")]
    public DateTime? DataLeitura { get; init; }

    [JsonPropertyName("indPossuiLink")]
    public string? IndPossuiLink { get; init; }

    [JsonPropertyName("desLink")]
    public string? DesLink { get; init; }

    [JsonPropertyName("dataExpiracao")]
    public DateTime? DataExpiracao { get; init; }

    [JsonPropertyName("lida")]
    public bool Lida { get; init; }
}

/// <summary>Payload do endpoint de contagem de não lidas.</summary>
public sealed class NotificacaoVivestNaoLidasCountDto
{
    [JsonPropertyName("count")]
    public int Count { get; init; }
}

/// <summary>Payload vazio em operações de escrita.</summary>
public sealed class NotificacaoVivestOperacaoVaziaDto { }

/// <summary>Retorno da criação (<c>POST</c>).</summary>
public sealed class NotificacaoVivestCriadaDto
{
    [JsonPropertyName("id")]
    public long Id { get; init; }
}
