using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Orquestra a consulta de dados de simulação de regime tributário delegando à integração HTTP.
/// </summary>
public sealed class SimuladorRegimeTributarioService(
    ISimuladorRegimeTributarioIntegration integration
) : ISimuladorRegimeTributarioService
{
    private readonly ISimuladorRegimeTributarioIntegration _integration = integration;

    /// <inheritdoc />
    public Task<GetSimuladorRegimeTributarioDadosResponse> GetDadosSimulacaoAsync(
        int codEmpresa,
        int codPlano,
        long matricula,
        int tipoSimulacao,
        CancellationToken cancellationToken = default
    ) =>
        _integration.GetDadosSimulacaoAsync(
            codEmpresa,
            codPlano,
            matricula,
            tipoSimulacao,
            cancellationToken
        );
}
