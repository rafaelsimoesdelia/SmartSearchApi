using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Cliente HTTP para rentabilidade no API Gateway (<c>apis/api-extrato/v1/Rentability/…</c>).
/// </summary>
public interface IExtratoPrevidenciarioIntegration
{
    /// <summary>
    /// Obtém a rentabilidade por período no upstream
    /// (<c>GetPeriodRentability/{codigoPlano}/{meses}/{tipoRentabilidade}</c>).
    /// </summary>
    /// <param name="codigoEmpresa">Código da empresa (organization no token do extrato).</param>
    /// <param name="matricula">Matrícula do participante (registration).</param>
    /// <param name="codigoPlano">Código do plano de benefício (product code).</param>
    /// <param name="meses">Quantidade de meses retroativos (monthsToReturn).</param>
    /// <param name="tipoRentabilidade">1 = plano, 2 = indicador.</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Envelope com <c>message</c> e lista de rentabilidade.</returns>
    Task<GetPeriodRentabilidadeResponse> ObterRentabilidadePeriodoAsync(
        string codigoEmpresa,
        string matricula,
        int codigoPlano,
        int meses,
        int tipoRentabilidade,
        CancellationToken cancellationToken = default
    );
}
