using vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;
using vivestone.bff.Core.Dtos.Responses.NotificacaoVivest;

namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Contrato da camada de <strong>integração</strong> (HTTP) para os endpoints
/// <strong>NotificacaoVivest — Usuários</strong> na <strong>Notificacao.Api</strong>, através do
/// <strong>API Gateway</strong> (<c>Integrations:ApiGateWay</c> + rotas em <c>IntegrationApiPaths.ApiNotificacao</c>).
/// </summary>
/// <remarks>
/// <para>
/// A implementação típica usa <see cref="System.Net.Http.HttpClient"/> com base no gateway,
/// resolve paths pelas constantes em <c>IntegrationApiPaths.ApiNotificacao</c>, substitui
/// placeholders de rota (ex.: <c>{modulo}</c>) e envia cabeçalhos de chamada:
/// </para>
/// <list type="bullet">
/// <item>
/// <description>
/// <strong>Authorization:</strong> se <c>ParticipantJwt</c> estiver configurado em
/// <c>Integrations:Services:ApiNotificacao</c>, pode ser emitido um Bearer compatível com o
/// <c>JwtSettings</c> da API de notificação; caso contrário repassa o Bearer recebido no request HTTP atual.
/// </description>
/// </item>
/// <item>
/// <description>
/// <strong>Ocp-Apim-Subscription-Key:</strong> quando <c>SubscriptionKey</c> está preenchido (ou injetado via
/// <c>NotificacaoSettings:SubscriptionKey</c> no host), o mesmo padrão da Adesão para consumo da API de notificação.
/// </description>
/// </item>
/// </list>
/// <para>
/// Códigos de erro HTTP e corpos de problema da origem são tratados pelos handlers do pipeline do
/// <c>HttpClient</c> (ex.: mapeamento para exceções de aplicação), fora deste contrato.
/// </para>
/// </remarks>
public interface INotificacaoIntegration
{
    /// <summary>
    /// Executa <c>GET …/notificacao-usuarios/{modulo}?page=…&amp;size=…</c> na origem e desserializa o JSON para o envelope de listagem paginada.
    /// </summary>
    /// <param name="modulo">Valor do segmento de rota <c>{modulo}</c> (codificado na URL).</param>
    /// <param name="query">Parâmetros de paginação repassados como query string.</param>
    /// <param name="cancellationToken">Cancelamento cooperativo da operação HTTP.</param>
    /// <returns>Envelope <see cref="NotificacaoVivestApiEnvelopeDto{TData}"/> com <see cref="NotificacaoVivestListaPaginadaDto"/>.</returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestListaPaginadaDto>> ListarAsync(
        string modulo,
        NotificacaoVivestListarQuery query,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Executa <c>GET …/notificacao-usuarios/{modulo}/nao-lidas/count</c> na origem e desserializa o envelope da contagem de não lidas.
    /// </summary>
    /// <param name="modulo">Valor do segmento de rota <c>{modulo}</c> (codificado na URL).</param>
    /// <param name="cancellationToken">Cancelamento cooperativo da operação HTTP.</param>
    /// <returns>Envelope com <see cref="NotificacaoVivestNaoLidasCountDto"/>.</returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestNaoLidasCountDto>> ContarNaoLidasAsync(
        string modulo,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Executa <c>POST …/notificacao-usuarios/{modulo}</c> com corpo JSON e desserializa o envelope da notificação criada.
    /// </summary>
    /// <param name="modulo">Valor do segmento de rota <c>{modulo}</c> (codificado na URL).</param>
    /// <param name="request">Corpo serializado como JSON (campos alinhados ao contrato da Notificacao.Api).</param>
    /// <param name="cancellationToken">Cancelamento cooperativo da operação HTTP.</param>
    /// <returns>Envelope com <see cref="NotificacaoVivestCriadaDto"/>.</returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestCriadaDto>> CriarAsync(
        string modulo,
        CriarNotificacaoVivestRequest request,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Executa <c>PUT …/notificacao-usuarios/{idNotificacaoUsuario}</c> (marcar uma como lida) e desserializa o envelope de operação vazia.
    /// </summary>
    /// <param name="idNotificacaoUsuario">Identificador na rota da origem (substitui <c>{idNotificacaoUsuario}</c>).</param>
    /// <param name="cancellationToken">Cancelamento cooperativo da operação HTTP.</param>
    /// <returns>Envelope com <see cref="NotificacaoVivestOperacaoVaziaDto"/>.</returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>> MarcarLidaAsync(
        long idNotificacaoUsuario,
        CancellationToken cancellationToken
    );

    /// <summary>
    /// Executa <c>PUT …/notificacao-usuarios/marcar-todas-lidas/{modulo}</c> e desserializa o envelope de operação vazia.
    /// </summary>
    /// <param name="modulo">Valor do segmento de rota <c>{modulo}</c> (codificado na URL).</param>
    /// <param name="cancellationToken">Cancelamento cooperativo da operação HTTP.</param>
    /// <returns>Envelope com <see cref="NotificacaoVivestOperacaoVaziaDto"/>.</returns>
    Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>> MarcarTodasLidasAsync(
        string modulo,
        CancellationToken cancellationToken
    );
    Task ConfirmacaoSms(NotificacaoConfirmacaoSmsRequest request, CancellationToken cancellationToken);
    Task ConfirmacaoEmail(NotificacaoConfirmacaoEmailRequest request, CancellationToken cancellationToken);
    Task Validar(NotificacaoValidarRequest request, CancellationToken cancellationToken);
}
