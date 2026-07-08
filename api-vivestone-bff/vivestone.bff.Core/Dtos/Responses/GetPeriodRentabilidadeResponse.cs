namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Envelope retornado pelo upstream em <c>apis/api-extrato/v1/Rentability/GetPeriodRentability/…</c> (JSON com
/// <c>message</c> e <c>records</c> ou <c>rentability</c>, conforme versão publicada no gateway).
/// </summary>
/// <remarks>
/// Propriedades alinhadas ao JSON do upstream; deserialização usa comparação case-insensitive.
/// </remarks>
public sealed class GetPeriodRentabilidadeResponse
{
    /// <summary>Mensagem descritiva retornada pelo upstream (ex.: status de sucesso).</summary>
    public string? Message { get; set; }

    /// <summary>Lista mensal (alias legado do microsserviço .NET — propriedade JSON <c>records</c>).</summary>
    public IReadOnlyList<RentabilidadePeriodoItemDto>? Records { get; set; }

    /// <summary>Lista mensal (alguns ambientes APIM expõem <c>rentability</c>).</summary>
    public IReadOnlyList<RentabilidadePeriodoItemDto>? Rentability { get; set; }
}

/// <summary>
/// Um registro de rentabilidade no período (espelha o modelo do extrato previdenciário).
/// </summary>
public sealed class RentabilidadePeriodoItemDto
{
    /// <summary>Código do plano ou identificador de produto no upstream.</summary>
    public int ProductCode { get; set; }

    /// <summary>Competência no formato retornado pelo microsserviço (ex.: <c>MM/yyyy</c>).</summary>
    public string? YearMonth { get; set; }

    /// <summary>Percentual de rentabilidade do período.</summary>
    public decimal Percentage { get; set; }
}
