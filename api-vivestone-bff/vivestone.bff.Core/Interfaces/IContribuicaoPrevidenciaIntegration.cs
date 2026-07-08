using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Integração HTTP com contribuição previdenciária (via API Gateway), sem JWT de serviço.
/// </summary>
public interface IContribuicaoPrevidenciaIntegration
{
    Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetBasicaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    );

    Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetVoluntariaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    );
}
