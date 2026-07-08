using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using vivestone.bff.Application.Interfaces;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Carrega e cacheia o catálogo MedHub <c>/specialty-registration</c> para resolução de especialidades.
/// </summary>
public sealed class SpecialtyCatalogProvider(IMedHubService medHubService, IMemoryCache memoryCache)
    : ISpecialtyCatalogProvider
{
    private const string CacheKey = "medhub:specialty-catalog:v2";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

    private readonly IMedHubService _medHubService = medHubService;
    private readonly IMemoryCache _memoryCache = memoryCache;

    /// <inheritdoc />
    public async Task<IReadOnlyList<SpecialtyCatalogEntry>> GetCatalogAsync(
        CancellationToken cancellationToken = default
    )
    {
        if (
            _memoryCache.TryGetValue(CacheKey, out IReadOnlyList<SpecialtyCatalogEntry>? cached)
            && cached is not null
        )
        {
            return cached;
        }

        var upstream = await _medHubService
            .GetSpecialtyRegistrationsAsync(cancellationToken)
            .ConfigureAwait(false);

        var catalog = SpecialtyCatalogJsonReader.Read(upstream);
        _memoryCache.Set(CacheKey, catalog, CacheDuration);
        return catalog;
    }
}
