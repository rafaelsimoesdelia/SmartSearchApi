using vivestone.bff.Core.Dtos.Responses;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Caso de uso do BFF para extrato de movimentação e consultas correlatas de previdência.
/// </summary>
public interface IExtratoMovimentacaoService
{
    /// <summary>
    /// Obtém o saldo total de contribuições, delegando ao cliente de integração configurado.
    /// </summary>
    /// <param name="empresa">Código da empresa.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="plano">Código do plano.</param>
    /// <param name="dataRef">Data de referência opcional.</param>
    /// <param name="codigoRepresentante">Representante opcional.</param>
    /// <returns>Resposta do upstream já materializada como DTO do núcleo.</returns>
    Task<GetSaldosTotaisContribuicaoResponse> ObterSaldoTotalAsync(
        int empresa,
        long matricula,
        short plano,
        DateTime? dataRef = null,
        int? codigoRepresentante = null
    );

    /// <summary>
    /// Obtém os dados cadastrais/resumo do plano do participante (descrição, CNPB, CNPJ numérico, situação).
    /// </summary>
    /// <param name="empresa">Código da empresa.</param>
    /// <param name="matricula">Matrícula do participante.</param>
    /// <param name="plano">Código do plano.</param>
    /// <returns>Resposta do microsserviço de extrato de movimentação.</returns>
    Task<GetPlanoParticipanteResponse> ObterDadosPlanoAsync(int empresa, long matricula, int plano);
}
