using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Orquestra chamadas ao extrato de rentabilidade (<c>apis/api-extrato</c>) via <see cref="IExtratoPrevidenciarioIntegration"/>.
/// </summary>
/// <param name="integration">Implementação HTTP registrada na injeção de dependências.</param>
public sealed class ExtratoPrevidenciarioService(IExtratoPrevidenciarioIntegration integration)
    : IExtratoPrevidenciarioService
{
    private readonly IExtratoPrevidenciarioIntegration _integration = integration;

    /// <inheritdoc />
    public Task<GetPeriodRentabilidadeResponse> ObterRentabilidadePeriodoAsync(
        string codigoEmpresa,
        string matricula,
        int codigoPlano,
        int meses,
        int tipoRentabilidade,
        CancellationToken cancellationToken = default
    ) =>
        _integration.ObterRentabilidadePeriodoAsync(
            codigoEmpresa,
            matricula,
            codigoPlano,
            meses,
            tipoRentabilidade,
            cancellationToken
        );
}
