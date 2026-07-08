using vivestone.bff.Application.Interfaces;
using vivestone.bff.Core.Interfaces;

namespace vivestone.bff.Application.Services;

/// <summary>
/// Encaminha operações Squidex à integração HTTP (sem regra de negócio adicional nesta versão).
/// </summary>
public sealed class SquidexService(ISquidexIntegration integration) : ISquidexService
{
    private readonly ISquidexIntegration _integration = integration;

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetDocumentosAsync(CancellationToken cancellationToken) =>
        _integration.GetDocumentosAsync(cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetModalAsync(Guid modalId, CancellationToken cancellationToken) =>
        _integration.GetModalAsync(modalId, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetPesquisaAsync(CancellationToken cancellationToken) =>
        _integration.GetPesquisaAsync(cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> PostPesquisaAsync(
        Stream requestBody,
        string? contentType,
        CancellationToken cancellationToken
    ) => _integration.PostPesquisaAsync(requestBody, contentType, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetNoticiasAsync(CancellationToken cancellationToken) =>
        _integration.GetNoticiasAsync(cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetNoticiaPorIdAsync(string noticiaId, CancellationToken cancellationToken) =>
        _integration.GetNoticiaPorIdAsync(noticiaId, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> GetAssetAsync(string idImagem, CancellationToken cancellationToken) =>
        _integration.GetAssetAsync(idImagem, cancellationToken);
}
