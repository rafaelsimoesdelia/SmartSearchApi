using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Caso de uso de consulta ao simulador de regime tributário (proxy via BFF).
/// </summary>
public interface ISimuladorRegimeTributarioService
{
    /// <summary>
    /// Obtém regime de tributação, saldo e dados da empresa para o vínculo informado.
    /// </summary>
    /// <param name="codEmpresa">Código da empresa.</param>
    /// <param name="codPlano">Código do plano.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="tipoSimulacao">Tipo de simulação no upstream (<c>1</c> benefício, <c>2</c> resgate).</param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    Task<GetSimuladorRegimeTributarioDadosResponse> GetDadosSimulacaoAsync(
        int codEmpresa,
        int codPlano,
        long matricula,
        int tipoSimulacao,
        CancellationToken cancellationToken = default
    );
}
