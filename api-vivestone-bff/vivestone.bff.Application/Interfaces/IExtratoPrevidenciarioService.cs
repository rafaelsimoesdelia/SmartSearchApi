using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Caso de uso do BFF para rentabilidade no gateway (<c>apis/api-extrato</c>).
/// </summary>
public interface IExtratoPrevidenciarioService
{
    /// <summary>
    /// Obtém rentabilidade no período, delegando ao cliente de integração configurado.
    /// </summary>
    /// <param name="codigoEmpresa">Código da empresa do participante.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="codigoPlano">Código do plano.</param>
    /// <param name="meses">Número de meses (ex.: 12).</param>
    /// <param name="tipoRentabilidade">1 = plano, 2 = indicador.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Payload alinhado ao microsserviço (message + rentability/records).</returns>
    Task<GetPeriodRentabilidadeResponse> ObterRentabilidadePeriodoAsync(
        string codigoEmpresa,
        string matricula,
        int codigoPlano,
        int meses,
        int tipoRentabilidade,
        CancellationToken cancellationToken = default
    );
}
