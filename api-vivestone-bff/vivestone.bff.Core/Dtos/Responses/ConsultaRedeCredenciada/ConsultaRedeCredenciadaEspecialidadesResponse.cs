namespace vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

/// <summary>
/// Resposta agrupada da consulta de especialidades por plano e tipo de estabelecimento (api-prestadores).
/// </summary>
public sealed class ConsultaRedeCredenciadaEspecialidadesResponse
{
    public int CodPlano { get; set; }

    public string NomePlano { get; set; } = string.Empty;

    public int CodTipoEstabelecimento { get; set; }

    public string DescEstabelecimento { get; set; } = string.Empty;

    public List<EspecialidadeItemDto> Especialidades { get; set; } = [];
}
