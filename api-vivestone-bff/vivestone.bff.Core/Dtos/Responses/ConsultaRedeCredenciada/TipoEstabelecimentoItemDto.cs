namespace vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

/// <summary>
/// Tipo de estabelecimento vinculado ao plano consultado.
/// </summary>
public sealed class TipoEstabelecimentoItemDto
{
    public int CodTipoEstabelecimento { get; set; }

    public string DescEstabelecimento { get; set; } = string.Empty;
}
