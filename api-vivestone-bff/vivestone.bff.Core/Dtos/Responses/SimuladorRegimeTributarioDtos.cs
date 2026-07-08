using System.Text.Json.Serialization;

namespace vivestone.bff.Core.Dtos.Responses;

/// <summary>
/// Envelope raiz retornado pelo microsserviço <c>api-simulador-regime-tributario</c>
/// em <c>GET /v1/simulacao/{{empresa}}/{{plano}}/{{matricula}}/{{tipoSimulacao}}</c>.
/// </summary>
public sealed class GetSimuladorRegimeTributarioDadosResponse
{
    /// <summary>
    /// Contêiner do payload de negócio (contrato Carter/OpenAPI do upstream).
    /// </summary>
    [JsonPropertyName("dados")]
    public GetSimuladorRegimeTributarioDadosWrapper? Dados { get; set; }
}

/// <summary>
/// Resultado intermediário com os dados de simulação consultados.
/// </summary>
public sealed class GetSimuladorRegimeTributarioDadosWrapper
{
    /// <summary>
    /// Dados de regime, saldo e empresa para a simulação solicitada.
    /// </summary>
    [JsonPropertyName("dadosSimulacao")]
    public SimuladorRegimeTributarioDadosSimulacaoDto? DadosSimulacao { get; set; }
}

/// <summary>
/// Dados de simulação: empresa, saldo consolidado e regime de tributação vigente.
/// </summary>
public sealed class SimuladorRegimeTributarioDadosSimulacaoDto
{
    /// <summary>
    /// Razão social ou nome da empresa vinculada ao plano.
    /// </summary>
    [JsonPropertyName("nomeEmpresa")]
    public string? NomeEmpresa { get; set; }

    /// <summary>
    /// Saldo total consolidado e data de atualização.
    /// </summary>
    [JsonPropertyName("saldoTotalConsolidado")]
    public SimuladorRegimeTributarioSaldoDto? SaldoTotalConsolidado { get; set; }

    /// <summary>
    /// Regime de tributação atual do participante no plano.
    /// </summary>
    [JsonPropertyName("regimeTributacao")]
    public SimuladorRegimeTributarioRegimeDto? RegimeTributacao { get; set; }
}

/// <summary>
/// Saldo consolidado retornado pelas procedures de simulação de IR.
/// </summary>
public sealed class SimuladorRegimeTributarioSaldoDto
{
    /// <summary>
    /// Valor do saldo total consolidado.
    /// </summary>
    [JsonPropertyName("saldoTotalConsolidado")]
    public decimal SaldoTotalConsolidado { get; set; }

    /// <summary>
    /// Data de atualização/cotação do saldo.
    /// </summary>
    [JsonPropertyName("dataAtualizacao")]
    public DateTime DataAtualizacao { get; set; }
}

/// <summary>
/// Identificação e descrição do regime de tributação (progressivo/regressivo).
/// </summary>
public sealed class SimuladorRegimeTributarioRegimeDto
{
    /// <summary>
    /// Código do regime na origem (Oracle).
    /// </summary>
    [JsonPropertyName("regimeTributacaoId")]
    public int RegimeTributacaoId { get; set; }

    /// <summary>
    /// Descrição legível do regime (ex.: Progressivo, Regressivo).
    /// </summary>
    [JsonPropertyName("descricaoTributacaoId")]
    public string? DescricaoTributacaoId { get; set; }
}
