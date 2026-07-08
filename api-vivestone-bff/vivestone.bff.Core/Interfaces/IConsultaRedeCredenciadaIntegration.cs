using vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Cliente HTTP para consultas de rede credenciada no produto APIM <c>api-prestadores</c>.
/// </summary>
public interface IConsultaRedeCredenciadaIntegration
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
