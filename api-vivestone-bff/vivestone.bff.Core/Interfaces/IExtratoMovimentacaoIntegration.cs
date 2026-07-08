using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Cliente HTTP para a API de extrato de movimentação / previdência exposta no API Gateway.
/// </summary>
public interface IExtratoMovimentacaoIntegration
{
    /// <summary>
    /// Obtém o saldo total de contribuições no upstream.
    /// </summary>
    /// <param name="empresa">Código da empresa (patrocinadora / vínculo contratual).</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="plano">Código do plano de benefício.</param>
    /// <param name="dataRef">Data de referência opcional para o cálculo do saldo.</param>
    /// <param name="codigoRepresentante">Código do representante legal, quando aplicável.</param>
    /// <returns>DTO com saldos agregados conforme contrato do microsserviço.</returns>
    Task<GetSaldosTotaisContribuicaoResponse> ObterSaldoTotalAsync(
        int empresa,
        long matricula,
        short plano,
        DateTime? dataRef = null,
        int? codigoRepresentante = null
    );

    /// <summary>
    /// Obtém descrição, identificadores regulatórios e situação do plano do participante no upstream.
    /// </summary>
    /// <param name="empresa">Código da empresa.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="plano">Código do plano de benefício.</param>
    /// <returns>DTO alinhado ao endpoint <c>GET /v1/Planos/{{empresa}}/{{matricula}}/{{plano}}</c> do microsserviço.</returns>
    Task<GetPlanoParticipanteResponse> ObterDadosPlanoAsync(int empresa, long matricula, int plano);
}
