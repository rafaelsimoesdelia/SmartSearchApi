using System.Globalization;
using System.Text;
using System.Text.Json;
using vivestone.bff.Application.Interfaces.MedHub;

namespace vivestone.bff.Application.Services.MedHub;

/// <summary>
/// Ordena o catálogo MedHub (<c>/health-plan</c>) pelo campo <c>name</c> em ordem alfabética.
/// </summary>
/// <remarks>
/// Compatível com <c>InvariantGlobalization</c>: não usa <see cref="CultureInfo"/> específica;
/// a comparação ignora maiúsculas/minúsculas e diacríticos (ex.: <c>ESSÊNCIA</c> ≈ <c>ESSENCIA</c>).
/// </remarks>
public sealed class MedHubHealthPlanCatalogOrderer : IMedHubHealthPlanCatalogOrderer
{
    private static readonly StringComparer NameComparer = StringComparer.OrdinalIgnoreCase;

    /// <inheritdoc />
    public JsonElement OrderByNameAscending(JsonElement catalog)
    {
        if (catalog.ValueKind != JsonValueKind.Array)
        {
            return catalog.Clone();
        }

        var items = catalog.EnumerateArray().Select(static element => element.Clone()).ToList();

        if (items.Count <= 1)
        {
            return catalog.Clone();
        }

        var ordered = items
            .OrderBy(static item => HasSortableName(item) ? 0 : 1)
            .ThenBy(static item => NormalizeNameForSort(ExtractName(item)), NameComparer)
            .ThenBy(static item => item.GetRawText(), StringComparer.Ordinal)
            .ToList();

        return WriteJsonArray(ordered);
    }

    /// <summary>
    /// Indica se o objeto possui propriedade <c>name</c> textual utilizável na ordenação.
    /// </summary>
    private static bool HasSortableName(JsonElement item) =>
        item.ValueKind == JsonValueKind.Object
        && item.TryGetProperty("name", out var nameProperty)
        && nameProperty.ValueKind == JsonValueKind.String
        && !string.IsNullOrWhiteSpace(nameProperty.GetString());

    /// <summary>
    /// Extrai o valor de <c>name</c> normalizado (trim) para comparação alfabética.
    /// </summary>
    private static string ExtractName(JsonElement item)
    {
        if (
            item.ValueKind == JsonValueKind.Object
            && item.TryGetProperty("name", out var nameProperty)
            && nameProperty.ValueKind == JsonValueKind.String
        )
        {
            return nameProperty.GetString()?.Trim() ?? string.Empty;
        }

        return string.Empty;
    }

    /// <summary>
    /// Normaliza o nome para comparação alfabética sem depender de cultura ICU (modo invariant).
    /// </summary>
    /// <param name="name">Texto bruto do campo <c>name</c>.</param>
    /// <returns>Chave de ordenação em minúsculas, sem acentos combinantes.</returns>
    private static string NormalizeNameForSort(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var decomposed = name.Trim().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToLowerInvariant(character));
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC);
    }

    /// <summary>
    /// Serializa a lista ordenada de <see cref="JsonElement"/> como array JSON.
    /// </summary>
    private static JsonElement WriteJsonArray(IReadOnlyList<JsonElement> items)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartArray();
            foreach (var item in items)
            {
                item.WriteTo(writer);
            }

            writer.WriteEndArray();
        }

        stream.Position = 0;
        using var document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }
}
