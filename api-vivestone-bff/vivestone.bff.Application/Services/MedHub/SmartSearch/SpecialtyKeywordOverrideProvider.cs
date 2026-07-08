using System.Text.Json;
using Microsoft.Extensions.Logging;
using vivestone.bff.Application.Interfaces.MedHub;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Carrega overrides de palavras-chave a partir de JSON externo ao código (editável pelo produto).
/// </summary>
public sealed class SpecialtyKeywordOverrideProvider(
    ILogger<SpecialtyKeywordOverrideProvider> logger
) : ISpecialtyKeywordOverrideProvider
{
    private const string OverridesFileName = "specialty-keyword-overrides.json";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };

    private readonly ILogger<SpecialtyKeywordOverrideProvider> _logger = logger;
    private IReadOnlyList<SpecialtyKeywordOverrideGroup>? _cachedOverrides;

    /// <inheritdoc />
    public IReadOnlyList<SpecialtyKeywordOverrideGroup> GetOverrides()
    {
        if (_cachedOverrides is not null)
        {
            return _cachedOverrides;
        }

        _cachedOverrides = LoadOverrides();
        return _cachedOverrides;
    }

    /// <summary>
    /// Lê overrides priorizando arquivo externo editável; usa recurso embarcado como fallback.
    /// </summary>
    private IReadOnlyList<SpecialtyKeywordOverrideGroup> LoadOverrides()
    {
        var filePath = ResolveOverridesFilePath();
        if (File.Exists(filePath))
        {
            return ParseOverridesFile(filePath);
        }

        return LoadEmbeddedOverrides();
    }

    /// <summary>
    /// Desserializa overrides a partir de caminho no filesystem.
    /// </summary>
    private IReadOnlyList<SpecialtyKeywordOverrideGroup> ParseOverridesFile(string filePath)
    {
        try
        {
            var json = File.ReadAllText(filePath);
            var document = JsonSerializer.Deserialize<SpecialtyKeywordOverrideDocument>(
                json,
                JsonOptions
            );
            return document?.Overrides ?? [];
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Falha ao ler overrides de especialidades em {FilePath}. Usando fallback embarcado.",
                filePath
            );
            return LoadEmbeddedOverrides();
        }
    }

    /// <summary>
    /// Carrega overrides embarcados no assembly Application quando arquivo externo não existe.
    /// </summary>
    private IReadOnlyList<SpecialtyKeywordOverrideGroup> LoadEmbeddedOverrides()
    {
        const string resourceName =
            "vivestone.bff.Application.Data.MedHub.specialty-keyword-overrides.json";

        var assembly = typeof(SpecialtyKeywordOverrideProvider).Assembly;
        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream is null)
        {
            _logger.LogWarning(
                "Recurso embarcado {ResourceName} não encontrado. Usando lista vazia.",
                resourceName
            );
            return [];
        }

        try
        {
            var document = JsonSerializer.Deserialize<SpecialtyKeywordOverrideDocument>(
                stream,
                JsonOptions
            );
            return document?.Overrides ?? [];
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Falha ao ler overrides embarcados de especialidades.");
            return [];
        }
    }

    /// <summary>
    /// Resolve caminho do JSON em Data/MedHub relativo ao diretório base da aplicação.
    /// </summary>
    private static string ResolveOverridesFilePath() =>
        Path.Combine(AppContext.BaseDirectory, "Data", "MedHub", OverridesFileName);

    /// <summary>
    /// Formato raiz do arquivo JSON de overrides.
    /// </summary>
    private sealed class SpecialtyKeywordOverrideDocument
    {
        public List<SpecialtyKeywordOverrideGroup> Overrides { get; set; } = [];
    }
}
