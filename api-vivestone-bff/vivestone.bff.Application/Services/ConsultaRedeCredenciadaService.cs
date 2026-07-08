using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Responses.ConsultaRedeCredenciada;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

/// <summary>
/// Orquestra consultas de rede credenciada repassadas ao produto APIM <c>api-prestadores</c>.
/// </summary>
public sealed class ConsultaRedeCredenciadaService(IConsultaRedeCredenciadaIntegration integration)
    : IConsultaRedeCredenciadaService
{
    private readonly IConsultaRedeCredenciadaIntegration _integration = integration;

    /// <inheritdoc />
    public Task<ConsultaRedeCredenciadaTiposEstabelecimentoResponse> ObterTiposEstabelecimentoPorPlanoAsync(
        int codPlano,
        CancellationToken cancellationToken = default
    )
    {
        if (codPlano <= 0)
        {
            throw new ArgumentException(
                "O parâmetro codPlano é obrigatório e deve ser maior que zero.",
                nameof(codPlano)
            );
        }

        return _integration.ObterTiposEstabelecimentoPorPlanoAsync(codPlano, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ConsultaRedeCredenciadaEspecialidadesResponse> ObterEspecialidadesAsync(
        int codPlano,
        int? codTipoEstabelecimento,
        CancellationToken cancellationToken = default
    )
    {
        if (codPlano <= 0)
        {
            throw new ArgumentException(
                "O parâmetro codPlano é obrigatório e deve ser maior que zero.",
                nameof(codPlano)
            );
        }

        if (codTipoEstabelecimento is <= 0)
        {
            throw new ArgumentException(
                "Quando informado, o parâmetro codTipoEstabelecimento deve ser maior que zero.",
                nameof(codTipoEstabelecimento)
            );
        }

        return _integration.ObterEspecialidadesAsync(
            codPlano,
            codTipoEstabelecimento,
            cancellationToken
        );
    }
}
