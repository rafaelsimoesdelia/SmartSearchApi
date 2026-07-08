using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

public sealed class ContribuicaoPrevidenciaService(IContribuicaoPrevidenciaIntegration integration)
    : IContribuicaoPrevidenciaService
{
    private readonly IContribuicaoPrevidenciaIntegration _integration = integration;

    public Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetBasicaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    ) =>
        _integration.GetBasicaAtualAsync(
            codEmpresa,
            numRegistroEmpregado,
            codPlano,
            cancellationToken
        );

    public Task<IReadOnlyList<GetContribuicaoAtualParticipanteDto>> GetVoluntariaAtualAsync(
        int codEmpresa,
        long numRegistroEmpregado,
        int codPlano,
        CancellationToken cancellationToken = default
    ) =>
        _integration.GetVoluntariaAtualAsync(
            codEmpresa,
            numRegistroEmpregado,
            codPlano,
            cancellationToken
        );
}
