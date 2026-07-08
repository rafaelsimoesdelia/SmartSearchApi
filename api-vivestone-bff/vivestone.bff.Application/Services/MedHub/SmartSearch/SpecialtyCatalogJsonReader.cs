using System.Text.Json;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Lê entradas de especialidade a partir do JSON retornado pelo MedHub <c>/specialty-registration</c>.
/// </summary>
internal static class SpecialtyCatalogJsonReader
{
    /// <summary>
    /// Extrai especialidades tolerando array na raiz ou propriedades wrapper comuns.
    /// </summary>
    public static IReadOnlyList<SpecialtyCatalogEntry> Read(JsonElement upstream)
    {
        var items = ExtractItems(upstream);
        var entries = new List<SpecialtyCatalogEntry>(items.Count);

        foreach (var item in items)
        {
            var entry = TryReadEntry(item);
            if (entry is not null)
            {
                entries.Add(entry);
            }
        }

        return entries;
    }

    /// <summary>
    /// Obtém array de itens independentemente do envelope JSON retornado pela origem.
    /// </summary>
    private static IReadOnlyList<JsonElement> ExtractItems(JsonElement upstream)
    {
        if (upstream.ValueKind == JsonValueKind.Array)
        {
            return upstream.EnumerateArray().Select(static item => item.Clone()).ToArray();
        }

        if (upstream.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        foreach (var propertyName in new[] { "data", "items", "results", "specialties" })
        {
            if (
                TryGetProperty(upstream, propertyName, out var property)
                && property.ValueKind == JsonValueKind.Array
            )
            {
                return property.EnumerateArray().Select(static item => item.Clone()).ToArray();
            }
        }

        return [];
    }

    /// <summary>
    /// Tenta mapear um item JSON em <see cref="SpecialtyCatalogEntry"/>.
    /// </summary>
    private static SpecialtyCatalogEntry? TryReadEntry(JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var name = ReadSpecialtyName(item);
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var trimmedName = name.Trim();
        var id = ReadStringProperty(item, "id");
        if (string.IsNullOrWhiteSpace(id))
        {
            // MedHub filtra /address por nome da especialidade quando não há UUID no catálogo.
            id = trimmedName;
        }

        var externalId = ReadStringProperty(item, "externalId");
        return new SpecialtyCatalogEntry(id.Trim(), trimmedName, NullIfWhiteSpace(externalId));
    }

    /// <summary>
    /// Obtém o nome da especialidade priorizando <c>specialty</c> e fallback em <c>name</c>.
    /// </summary>
    private static string ReadSpecialtyName(JsonElement item)
    {
        var specialty = ReadStringProperty(item, "specialty");
        if (!string.IsNullOrWhiteSpace(specialty))
        {
            return specialty;
        }

        return ReadStringProperty(item, "name");
    }

    /// <summary>
    /// Lê propriedade string com comparação case-insensitive de nomes JSON.
    /// </summary>
    private static string ReadStringProperty(JsonElement item, string propertyName)
    {
        if (!TryGetProperty(item, propertyName, out var property))
        {
            return string.Empty;
        }

        return property.ValueKind == JsonValueKind.String ? property.GetString() ?? string.Empty
            : property.ValueKind == JsonValueKind.Number ? property.GetRawText()
            : string.Empty;
    }

    /// <summary>
    /// Busca propriedade JSON ignorando diferença de maiúsculas/minúsculas.
    /// </summary>
    private static bool TryGetProperty(
        JsonElement item,
        string propertyName,
        out JsonElement property
    )
    {
        if (item.TryGetProperty(propertyName, out property))
        {
            return true;
        }

        foreach (var candidate in item.EnumerateObject())
        {
            if (!candidate.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            property = candidate.Value;
            return true;
        }

        property = default;
        return false;
    }

    /// <summary>
    /// Converte string vazia em null para campos opcionais.
    /// </summary>
    private static string? NullIfWhiteSpace(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
