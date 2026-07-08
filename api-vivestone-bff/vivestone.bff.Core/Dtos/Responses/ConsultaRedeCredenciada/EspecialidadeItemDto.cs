namespace vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

/// <summary>
/// Especialidade vinculada ao plano e tipo de estabelecimento consultados.
/// </summary>
public sealed class EspecialidadeItemDto
{
    public int CodEspecialidade { get; set; }

    public string DescEspecialidade { get; set; } = string.Empty;
}
