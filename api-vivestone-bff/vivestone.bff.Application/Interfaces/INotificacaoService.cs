using vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;
using vivestone.bff.Core.Dtos.Responses.NotificacaoVivest;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Contrato da camada de <strong>aplicação</strong> para as operações de
/// <strong>NotificacaoVivest — Usuário</strong>: notificações in-app do participante
/// expostas pelo BFF e encaminhadas à API de Notificação (<c>/api/v1.0/notificacao-usuarios</c>).
/// </summary>
/// <remarks>
/// <para>
/// A implementação delega para <see cref="vivestone.bff.Core.Interfaces.INotificacaoIntegration"/>,
/// que realiza chamadas HTTP ao gateway. A autenticação do participante (JWT de sessão no BFF e,
/// quando configurado, emissão de <c>ParticipantJwt</c> para a API de notificação) é tratada na
/// infraestrutura da integração, não nesta interface.
/// </para>
/// <para>
/// Os retornos seguem o envelope <see cref="NotificacaoVivestApiEnvelopeDto{TData}"/> retornado pela
/// API de Notificação; erros HTTP da origem são propagados conforme a política do BFF (ex.: delegating handlers).
/// </para>
/// </remarks>
public interface INotificacaoService
{
    /// <summary>
    /// Obtém a lista paginada de notificações in-app do <strong>participante autenticado</strong>
    /// para o módulo informado.
    /// </summary>
    /// <param name="modulo">
    /// Identificador do módulo de negócio (ex.: <c>PREVIDÊNCIA</c>), roteado na URL da API de notificação.
    /// O valor é repassado com codificação adequada à origem.
    /// </param>
    /// <param name="query">
    /// Parâmetros de paginação (<see cref="NotificacaoVivestListarQuery.Page"/> base zero e
    /// <see cref="NotificacaoVivestListarQuery.Size"/>).
    /// </param>
    /// <param name="cancellationToken">
    /// Token de cancelamento cooperativo; repassado à chamada HTTP.
    /// </param>
    /// <returns>
    /// Envelope com <see cref="NotificacaoVivestListaPaginadaDto"/> contendo itens da página,
    /// totais e metadados de paginação.
    /// </returns>
    /// <seealso cref="NotificacaoVivestListaPaginadaDto"/>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestListaPaginadaDto>> ListarAsync(
        string modulo,
        NotificacaoVivestListarQuery query,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Retorna a quantidade de notificações <strong>não lidas</strong> (badge) do participante
    /// autenticado para o módulo informado.
    /// </summary>
    /// <param name="modulo">
    /// Identificador do módulo (ex.: <c>PREVIDÊNCIA</c>), roteado na URL da API de notificação.
    /// </param>
    /// <param name="cancellationToken">Token de cancelamento cooperativo.</param>
    /// <returns>
    /// Envelope com <see cref="NotificacaoVivestNaoLidasCountDto"/> contendo a contagem de não lidas.
    /// </returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestNaoLidasCountDto>> ContarNaoLidasAsync(
        string modulo,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Cria uma nova notificação in-app para o <strong>participante autenticado</strong> no módulo informado.
    /// O destinatário é definido na API de notificação a partir do CPF do token (não enviar CPF no corpo).
    /// </summary>
    /// <param name="modulo">
    /// Identificador do módulo onde a notificação será registrada.
    /// </param>
    /// <param name="request">
    /// Corpo da criação: texto da notificação, texto customizado opcional, indicador/link opcionais e
    /// data de expiração opcional (<see cref="CriarNotificacaoVivestRequest"/>).
    /// </param>
    /// <param name="cancellationToken">Token de cancelamento cooperativo.</param>
    /// <returns>
    /// Envelope com <see cref="NotificacaoVivestCriadaDto"/> (identificador e demais dados retornados pela origem).
    /// </returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestCriadaDto>> CriarAsync(
        string modulo,
        CriarNotificacaoVivestRequest request,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Marca como <strong>lida</strong> uma notificação específica do usuário, identificada pelo id
    /// da associação usuário-notificação na origem.
    /// </summary>
    /// <param name="idNotificacaoUsuario">
    /// Identificador numérico (<c>long</c>) da linha de notificação do usuário na API de notificação.
    /// A API valida posse (IDOR): apenas notificações do participante autenticado podem ser alteradas.
    /// </param>
    /// <param name="cancellationToken">Token de cancelamento cooperativo.</param>
    /// <returns>
    /// Envelope com <see cref="NotificacaoVivestOperacaoVaziaDto"/> em caso de sucesso na operação idempotente.
    /// </returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>> MarcarLidaAsync(
        long idNotificacaoUsuario,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Marca como <strong>lidas</strong> todas as notificações não lidas do participante autenticado
    /// para o módulo informado.
    /// </summary>
    /// <param name="modulo">
    /// Identificador do módulo cujas notificações pendentes serão atualizadas em lote.
    /// </param>
    /// <param name="cancellationToken">Token de cancelamento cooperativo.</param>
    /// <returns>
    /// Envelope com <see cref="NotificacaoVivestOperacaoVaziaDto"/> quando a operação é concluída com sucesso.
    /// </returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>> MarcarTodasLidasAsync(
        string modulo,
        CancellationToken cancellationToken
    );
    Task ConfirmacaoEmail(NotificacaoConfirmacaoEmailRequest request, CancellationToken cancellationToken);
    Task ConfirmacaoSms(NotificacaoConfirmacaoSmsRequest request, CancellationToken cancellationToken);
    Task Validar(NotificacaoValidarRequest request, CancellationToken cancellationToken);
}
