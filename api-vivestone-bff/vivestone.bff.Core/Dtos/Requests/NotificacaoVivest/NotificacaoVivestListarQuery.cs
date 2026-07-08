namespace vivestone.bff.Core.Dtos.Requests.NotificacaoVivest;

/// <summary>Parâmetros de paginação para listagem de notificações (repasse à Notificacao.Api).</summary>
public sealed class NotificacaoVivestListarQuery
{
    /// <summary>Página baseada em zero.</summary>
    public int Page { get; set; }

    /// <summary>Tamanho da página.</summary>
    public int Size { get; set; } = 10;
}
