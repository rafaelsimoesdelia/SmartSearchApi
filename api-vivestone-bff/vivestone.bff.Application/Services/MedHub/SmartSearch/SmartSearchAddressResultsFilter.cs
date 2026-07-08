using System.Text.Json;
using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Filtra endereços MedHub pelas especialidades inferidas da palavra-chave.
/// </summary>
internal static class SmartSearchAddressResultsFilter
{
    /// <summary>
    /// Retorna os endereços que atendem à intenção interpretada. Quando há múltiplas especialidades
    /// sugeridas, mantém apenas endereços cuja <c>specialtyRegistrations</c> intersecta com alguma delas.
    /// </summary>
    public static IReadOnlyList<JsonElement> Filter(
        JsonElement results,
        IReadOnlyList<SpecialtyMatch> interpretedSpecialties
    )
    {
        if (results.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        if (interpretedSpecialties.Count <= 1)
        {
            return results.EnumerateArray().Select(static address => address.Clone()).ToArray();
        }

        var allowedSpecialties = interpretedSpecialties
            .Select(static specialty => SmartSearchTextNormalizer.Normalize(specialty.Name))
            .Where(static name => name.Length > 0)
            .ToHashSet(StringComparer.Ordinal);

        if (allowedSpecialties.Count == 0)
        {
            return [];
        }

        return results
            .EnumerateArray()
            .Where(address => HasMatchingSpecialty(address, allowedSpecialties))
            .Select(static address => address.Clone())
            .ToArray();
    }

    /// <summary>
    /// Serializa uma sequência de endereços em um array JSON.
    /// </summary>
    public static JsonElement ToJsonArray(IEnumerable<JsonElement> items)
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

        using var document = JsonDocument.Parse(stream.ToArray());
        return document.RootElement.Clone();
    }

    private static bool HasMatchingSpecialty(JsonElement address, HashSet<string> allowedSpecialties)
    {
        if (
            !address.TryGetProperty("specialtyRegistrations", out var registrations)
            || registrations.ValueKind != JsonValueKind.Array
        )
        {
            return false;
        }

        foreach (var registration in registrations.EnumerateArray())
        {
            if (!registration.TryGetProperty("specialty", out var specialtyProperty))
            {
                continue;
            }

            var normalizedSpecialty = SmartSearchTextNormalizer.Normalize(
                specialtyProperty.GetString()
            );

            if (allowedSpecialties.Contains(normalizedSpecialty))
            {
                return true;
            }
        }

        return false;
    }
}
