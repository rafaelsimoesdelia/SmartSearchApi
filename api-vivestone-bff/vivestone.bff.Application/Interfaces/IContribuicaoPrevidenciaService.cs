using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

public interface IContribuicaoPrevidenciaService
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
