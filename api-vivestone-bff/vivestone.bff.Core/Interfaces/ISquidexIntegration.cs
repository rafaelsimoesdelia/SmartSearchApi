namespace vivestone.bff.Core.Interfaces;

/// <summary>
/// Cliente HTTP para o produto <c>apis/squidex</c> no API Gateway (APIM), com subscription key e token de backend resolvido no APIM.
/// </summary>
public interface ISquidexIntegration
{
    /// <summary>Lista de documentos do app (CMS).</summary>
    Task<HttpResponseMessage> GetDocumentosAsync(CancellationToken cancellationToken);

    /// <summary>Conteúdo de modal por identificador Squidex (GUID).</summary>
    Task<HttpResponseMessage> GetModalAsync(Guid modalId, CancellationToken cancellationToken);

    /// <summary>Configuração de pesquisa (site settings), query <c>publish=true</c>.</summary>
    Task<HttpResponseMessage> GetPesquisaAsync(CancellationToken cancellationToken);

    /// <summary>Envia resposta ou interação de pesquisa para site settings.</summary>
    Task<HttpResponseMessage> PostPesquisaAsync(
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    );

    /// <summary>Listagem de notícias.</summary>
    Task<HttpResponseMessage> GetNoticiasAsync(CancellationToken cancellationToken);

    /// <summary>Detalhe de notícia por id.</summary>
    Task<HttpResponseMessage> GetNoticiaPorIdAsync(string noticiaId, CancellationToken cancellationToken);

    /// <summary>Asset binário (imagem) por id.</summary>
    Task<HttpResponseMessage> GetAssetAsync(string idImagem, CancellationToken cancellationToken);
}
