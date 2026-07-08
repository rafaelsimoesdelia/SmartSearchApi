using vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Serviço de consulta à rede credenciada via api-prestadores no APIM.
/// </summary>
public interface IConsultaRedeCredenciadaService
{
    /// <summary>
    /// Lista tipos de estabelecimento disponíveis para o plano informado.
    /// </summary>
    Task<ConsultaRedeCredenciadaTiposEstabelecimentoResponse> ObterTiposEstabelecimentoPorPlanoAsync(
        int codPlano,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lista especialidades vinculadas ao plano informado e, opcionalmente, ao tipo de estabelecimento.
    /// </summary>
    Task<ConsultaRedeCredenciadaEspecialidadesResponse> ObterEspecialidadesAsync(
        int codPlano,
        int? codTipoEstabelecimento,
        CancellationToken cancellationToken = default
    );
}
