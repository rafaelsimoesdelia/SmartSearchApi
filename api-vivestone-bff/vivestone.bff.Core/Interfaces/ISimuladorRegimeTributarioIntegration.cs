using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Integração HTTP com o microsserviço <c>api-simulador-regime-tributario</c> via API Gateway.
/// Utiliza apenas <c>Ocp-Apim-Subscription-Key</c> (sem JWT de integração).
/// </summary>
public interface ISimuladorRegimeTributarioIntegration
{
    /// <summary>
    /// Consulta dados iniciais de simulação (regime, saldo e empresa) no upstream.
    /// </summary>
    /// <param name="codEmpresa">Código da empresa.</param>
    /// <param name="codPlano">Código do plano de benefício.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="tipoSimulacao">
    /// Tipo de simulação conforme upstream: <c>1</c> = benefício, <c>2</c> = resgate.
    /// </param>
    /// <param name="cancellationToken">Token de cancelamento.</param>
    /// <returns>Envelope JSON repassado do microsserviço.</returns>
    Task<GetSimuladorRegimeTributarioDadosResponse> GetDadosSimulacaoAsync(
        int codEmpresa,
        int codPlano,
        long matricula,
        int tipoSimulacao,
        CancellationToken cancellationToken = default
    );
}
