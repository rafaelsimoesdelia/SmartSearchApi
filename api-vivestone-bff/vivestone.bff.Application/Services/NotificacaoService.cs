using System.Data;
using System.Text;
using System.Text.Json;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;
using vivestone.bff.Core.Dtos.Responses.NotificacaoVivest;
using vivestone.bff.Core.Interfaces;
using static vivestone.bff.Core.Constants.IntegrationApiPaths;

namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Implementação de <see cref="INotificacaoService"/> que expõe, na camada de
/// <strong>aplicação</strong>, as operações de <strong>NotificacaoVivest — Usuário</strong> (notificações
/// in-app do participante) delegando integralmente para a integração HTTP.
/// </summary>
/// <param name="integration">
/// Cliente de integração com a API de Notificação; responsável por montar requisições, headers
/// (incluindo autenticação do participante quando aplicável) e interpretar o envelope de resposta.
/// </param>
/// <remarks>
/// <para>
/// Esta classe é um <strong>adaptador fino</strong>: não contém regras de negócio adicionais além do
/// roteamento para <see cref="INotificacaoIntegration"/>. Qualquer política de resiliência,
/// logging ou mapeamento de erros permanece na cadeia de handlers do <c>HttpClient</c> e na própria integração.
/// </para>
/// <para>
/// Para a semântica de cada operação, parâmetros e tipos de retorno, consulte os membros documentados em
/// <see cref="INotificacaoService"/>.
/// </para>
/// </remarks>
public sealed class NotificacaoService(
    INotificacaoIntegration integration
) : INotificacaoService
{
    private readonly INotificacaoIntegration _integration = integration;

    /// <inheritdoc cref="INotificacaoService.ListarAsync(string, NotificacaoVivestListarQuery, CancellationToken)" />
    public Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestListaPaginadaDto>> ListarAsync(
        string modulo,
        NotificacaoVivestListarQuery query,
        CancellationToken cancellationToken
    ) => _integration.ListarAsync(modulo, query, cancellationToken);

    /// <inheritdoc cref="INotificacaoService.ContarNaoLidasAsync(string, CancellationToken)" />
    public Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestNaoLidasCountDto>
    > ContarNaoLidasAsync(string modulo, CancellationToken cancellationToken) =>
        _integration.ContarNaoLidasAsync(modulo, cancellationToken);

    /// <inheritdoc cref="INotificacaoService.CriarAsync(string, CriarNotificacaoVivestRequest, CancellationToken)" />
    public Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestCriadaDto>> CriarAsync(
        string modulo,
        CriarNotificacaoVivestRequest request,
        CancellationToken cancellationToken
    ) => _integration.CriarAsync(modulo, request, cancellationToken);

    /// <inheritdoc cref="INotificacaoService.MarcarLidaAsync(long, CancellationToken)" />
    public Task<NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>> MarcarLidaAsync(
        long idNotificacaoUsuario,
        CancellationToken cancellationToken
    ) => _integration.MarcarLidaAsync(idNotificacaoUsuario, cancellationToken);

    /// <inheritdoc cref="INotificacaoService.MarcarTodasLidasAsync(string, CancellationToken)" />
    public Task<
        NotificacaoVivestApiEnvelopeDto<NotificacaoVivestOperacaoVaziaDto>
    > MarcarTodasLidasAsync(string modulo, CancellationToken cancellationToken) =>
        _integration.MarcarTodasLidasAsync(modulo, cancellationToken);


    public async Task ConfirmacaoSms(NotificacaoConfirmacaoSmsRequest request, CancellationToken cancellationToken)
    {
        await _integration.ConfirmacaoSms(request, cancellationToken);
    }

    public async Task ConfirmacaoEmail(NotificacaoConfirmacaoEmailRequest request, CancellationToken cancellationToken)
    {
        await _integration.ConfirmacaoEmail(request, cancellationToken);
    }

    public async Task Validar(NotificacaoValidarRequest request, CancellationToken cancellationToken)
    {
        await _integration.Validar(request, cancellationToken);
    }

}
