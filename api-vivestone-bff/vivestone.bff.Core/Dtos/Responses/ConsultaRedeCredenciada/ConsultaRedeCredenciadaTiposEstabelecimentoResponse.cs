namespace vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

/// <summary>
/// Resposta agrupada da consulta de tipos de estabelecimento por plano (api-prestadores).
/// </summary>
public sealed class ConsultaRedeCredenciadaTiposEstabelecimentoResponse
{
    public int CodPlano { get; set; }

    public string NomePlano { get; set; } = string.Empty;

    public List<TipoEstabelecimentoItemDto> TiposEstabelecimento { get; set; } = [];
}
