namespace vivestone.bff.Application.Interfaces;

/// <summary>
/// Orquestra chamadas ao catch-all Squidex no gateway, repassando status e corpo ao cliente.
/// </summary>
public interface ISquidexService
{
    Task<HttpResponseMessage> GetDocumentosAsync(CancellationToken cancellationToken);

    Task<HttpResponseMessage> GetModalAsync(Guid modalId, CancellationToken cancellationToken);

    Task<HttpResponseMessage> GetPesquisaAsync(CancellationToken cancellationToken);

    Task<HttpResponseMessage> PostPesquisaAsync(Stream requestBody, string? contentType,CancellationToken cancellationToken);

    Task<HttpResponseMessage> GetNoticiasAsync(CancellationToken cancellationToken);

    Task<HttpResponseMessage> GetNoticiaPorIdAsync(string noticiaId, CancellationToken cancellationToken);

    Task<HttpResponseMessage> GetAssetAsync(string idImagem, CancellationToken cancellationToken);
}
