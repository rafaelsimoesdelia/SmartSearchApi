using System.Text.Json;
using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Entities;

/// <summary>
/// Payload de entrada do simulador de aposentadoria da Vivest.
/// Aceita campos atuais e aliases legados para os aportes mensais.
/// </summary>
public sealed class CalcularInvestimentoRequest
{
    /// <summary>Aporte inicial.</summary>
    public decimal? Vp { get; set; }

    /// <summary>Aporte mensal básico do participante.</summary>
    public decimal? BasicaParticipante { get; set; }

    /// <summary>Aporte mensal básico da empresa.</summary>
    public decimal? BasicaEmpresa { get; set; }

    /// <summary>Aporte mensal voluntário do participante.</summary>
    public decimal? VoluntariaParticipante { get; set; }

    /// <summary>Aporte mensal voluntário da empresa.</summary>
    public decimal? VoluntariaEmpresa { get; set; }

    /// <summary>Alias legado de <see cref="BasicaParticipante"/>.</summary>
    [JsonPropertyName("pmt_bp")]
    public decimal? PmtBp { get; set; }

    /// <summary>Alias legado de <see cref="BasicaEmpresa"/>.</summary>
    [JsonPropertyName("pmt_bs")]
    public decimal? PmtBs { get; set; }

    /// <summary>Alias legado de <see cref="VoluntariaParticipante"/>.</summary>
    [JsonPropertyName("pmt_vp")]
    public decimal? PmtVp { get; set; }

    /// <summary>Alias legado de <see cref="VoluntariaEmpresa"/>.</summary>
    [JsonPropertyName("pmt_vs")]
    public decimal? PmtVs { get; set; }

    /// <summary>Taxa anual em decimal (ex.: 0.08 representa 8%).</summary>
    [JsonPropertyName("r_anual")]
    public decimal? RAnual { get; set; }

    /// <summary>Data de início no formato YYYY-MM-DD.</summary>
    public string? DataInicio { get; set; }

    /// <summary>Data de fim no formato YYYY-MM-DD.</summary>
    public string? DataFim { get; set; }

    /// <summary>Valor do aporte extra opcional.</summary>
    [JsonPropertyName("pmt_extra")]
    public decimal? PmtExtra { get; set; }

    /// <summary>Periodicidade do aporte extra: "6 meses", "12 meses" ou "Nenhum".</summary>
    [JsonPropertyName("freq_extra")]
    public string? FreqExtra { get; set; }

    /// <summary>
    /// Flag de 13º aporte. Aceita boolean ou string ("true"/"false").
    /// Quando ausente, considera <c>true</c>.
    /// </summary>
    [JsonPropertyName("considerar_decimo")]
    public JsonElement? ConsiderarDecimo { get; set; }
}

/// <summary>Resposta de sucesso do cálculo de investimento.</summary>
public sealed class CalcularInvestimentoSuccessResponse
{
    /// <summary>Indicador de sucesso do cálculo.</summary>
    public bool Success { get; init; } = true;

    /// <summary>Valor futuro total da carteira no fim do período.</summary>
    public decimal ValorFuturoTotal { get; init; }

    /// <summary>Quebra do valor futuro por tipo de saldo.</summary>
    public required DetalhesInvestimentoResponse Detalhes { get; init; }

    /// <summary>Totais aportados sem rentabilidade.</summary>
    public required TotaisAportesResponse TotaisAportes { get; init; }

    /// <summary>Métricas de rentabilidade.</summary>
    public required RentabilidadeResponse Rentabilidade { get; init; }

    /// <summary>Parâmetros normalizados usados no cálculo.</summary>
    public required ParametrosEntradaInvestimentoResponse ParametrosEntrada { get; init; }

    /// <summary>Períodos completos considerados no cálculo.</summary>
    public required PeriodosCalculadosResponse PeriodosCalculados { get; init; }
}

/// <summary>Resposta de erro de validação do endpoint.</summary>
public sealed class CalcularInvestimentoErrorResponse
{
    /// <summary>Indicador de sucesso do processamento.</summary>
    public bool Success { get; init; } = false;

    /// <summary>Mensagem de erro amigável para o cliente.</summary>
    public required string Error { get; init; }
}

/// <summary>Detalhamento do valor futuro por categoria de aporte.</summary>
public sealed class DetalhesInvestimentoResponse
{
    public decimal VfAporteInicial { get; init; }
    public decimal VfBasicaParticipante { get; init; }
    public decimal VfBasicaEmpresa { get; init; }
    public decimal VfVoluntariaParticipante { get; init; }
    public decimal VfVoluntariaEmpresa { get; init; }
    public decimal VfAportesExtrasOpcionais { get; init; }
}

/// <summary>Totais aportados (sem considerar rendimento financeiro).</summary>
public sealed class TotaisAportesResponse
{
    public decimal AporteInicial { get; init; }
    public decimal TotalBasicaParticipante { get; init; }
    public decimal TotalBasicaEmpresa { get; init; }
    public decimal TotalVoluntariaParticipante { get; init; }
    public decimal TotalVoluntariaEmpresa { get; init; }
    public decimal TotalAportesExtrasOpcionais { get; init; }
    public decimal TotalAportadoSemRentabilidade { get; init; }
}

/// <summary>Indicadores de rendimento absoluto e percentual.</summary>
public sealed class RentabilidadeResponse
{
    public decimal ValorRendimento { get; init; }
    public decimal PercentualSobreAportado { get; init; }
}

/// <summary>Eco dos parâmetros efetivamente usados no cálculo.</summary>
public sealed class ParametrosEntradaInvestimentoResponse
{
    public decimal Vp { get; init; }
    public decimal BasicaParticipante { get; init; }
    public decimal BasicaEmpresa { get; init; }
    public decimal VoluntariaParticipante { get; init; }
    public decimal VoluntariaEmpresa { get; init; }

    [JsonPropertyName("r_anual")]
    public decimal RAnual { get; init; }

    public required string DataInicio { get; init; }
    public required string DataFim { get; init; }

    [JsonPropertyName("pmt_extra")]
    public decimal PmtExtra { get; init; }

    [JsonPropertyName("freq_extra")]
    public required string FreqExtra { get; init; }

    [JsonPropertyName("considerar_decimo")]
    public bool ConsiderarDecimo { get; init; }
}

/// <summary>Contadores de períodos inteiros aplicados na simulação.</summary>
public sealed class PeriodosCalculadosResponse
{
    public int AnosCompletos { get; init; }
    public int MesesCompletos { get; init; }
    public int DecimosAplicados { get; init; }
}

/// <summary>
/// Resultado interno do serviço de cálculo.
/// Mantém a responsabilidade de transportar sucesso/erro entre serviço e controller.
/// </summary>
public sealed class CalcularInvestimentoResultado
{
    private CalcularInvestimentoResultado() { }

    public bool Sucesso { get; private init; }
    public string? Erro { get; private init; }
    public CalcularInvestimentoSuccessResponse? Resposta { get; private init; }

    public static CalcularInvestimentoResultado ComSucesso(
        CalcularInvestimentoSuccessResponse resposta
    ) => new() { Sucesso = true, Resposta = resposta };

    public static CalcularInvestimentoResultado ComErro(string erro) =>
        new() { Sucesso = false, Erro = erro };
}
