using vivestone.bff.Core.Entities;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Serviço de aplicação responsável por executar a simulação de aposentadoria.
/// </summary>
public interface ISimuladorAposentadoriaService
{
    /// <summary>
    /// Calcula a evolução do investimento previdenciário da Vivest.
    /// </summary>
    /// <param name="request">Payload do simulador com parâmetros financeiros e período.</param>
    /// <returns>Resultado com resposta de sucesso ou erro de validação.</returns>
    CalcularInvestimentoResultado CalcularInvestimento(CalcularInvestimentoRequest request);
}
