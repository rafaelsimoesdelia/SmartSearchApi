using System.Globalization;
using System.Text;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Utilitários de normalização textual para busca inteligente (invariant globalization).
/// </summary>
internal static class SmartSearchTextNormalizer
{
    /// <summary>
    /// Remove acentos, converte para minúsculas e colapsa espaços.
    /// </summary>
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var trimmed = value.Trim();
        var decomposed = trimmed.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToLowerInvariant(character));
            }
        }

        return CollapseSpaces(builder.ToString());
    }

    /// <summary>
    /// Remove o trecho localizado do texto original preservando coerência para o parser de especialidade.
    /// </summary>
    public static string RemoveSegment(string query, string segment)
    {
        if (string.IsNullOrWhiteSpace(segment))
        {
            return query;
        }

        var index = query.IndexOf(segment, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return query;
        }

        var updated = query.Remove(index, segment.Length);
        return CollapseSpaces(updated);
    }

    /// <summary>
    /// Colapsa múltiplos espaços em um único espaço.
    /// </summary>
    private static string CollapseSpaces(string value) =>
        string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
