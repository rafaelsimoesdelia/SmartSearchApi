using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

/// <summary>
/// Orquestra chamadas ao microsserviço de extrato de movimentação via <see cref="IExtratoMovimentacaoIntegration"/>.
/// </summary>
/// <param name="integration">Implementação HTTP registrada na injeção de dependências.</param>
public sealed class ExtratoMovimentacaoService(IExtratoMovimentacaoIntegration integration)
    : IExtratoMovimentacaoService
{
    private readonly IExtratoMovimentacaoIntegration _integration = integration;

    /// <inheritdoc />
    public async Task<GetSaldosTotaisContribuicaoResponse> ObterSaldoTotalAsync(
        int empresa,
        long matricula,
        short plano,
        DateTime? dataRef = null,
        int? codigoRepresentante = null
    ) =>
        await _integration.ObterSaldoTotalAsync(
            empresa,
            matricula,
            plano,
            dataRef,
            codigoRepresentante
        );

    /// <inheritdoc />
    public Task<GetPlanoParticipanteResponse> ObterDadosPlanoAsync(
        int empresa,
        long matricula,
        int plano
    ) => _integration.ObterDadosPlanoAsync(empresa, matricula, plano);
}
