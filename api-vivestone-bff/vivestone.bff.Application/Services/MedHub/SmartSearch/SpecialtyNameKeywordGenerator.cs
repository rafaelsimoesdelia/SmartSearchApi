using vivestone.bff.Application.Models.MedHub.SmartSearch;

namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Gera palavras-chave automaticamente a partir do nome oficial de especialidades MedHub.
/// </summary>
internal static class SpecialtyNameKeywordGenerator
{
    private static readonly HashSet<string> NameStopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "de",
        "da",
        "do",
        "dos",
        "das",
        "e",
        "em",
        "com",
        "por",
        "a",
        "o",
        "especializado",
        "especializada",
        "hospital",
        "pronto",
        "socorro",
        "geral",
        "domiciliar",
        "atendimento",
        "equipe",
        "metodo",
        "aba",
        "especialista",
    };

    /// <summary>
    /// Gera todas as palavras-chave derivadas de um nome de especialidade.
    /// </summary>
    public static IEnumerable<string> Generate(string specialtyName)
    {
        var normalizedName = SmartSearchTextNormalizer.Normalize(specialtyName);
        if (string.IsNullOrWhiteSpace(normalizedName))
        {
            yield break;
        }

        yield return normalizedName;

        foreach (var segment in SplitSegments(normalizedName))
        {
            yield return segment;

            foreach (var phrase in BuildWordPhrases(segment))
            {
                yield return phrase;
            }

            foreach (var professionalForm in ExpandProfessionalForms(segment))
            {
                yield return professionalForm;
            }
        }
    }

    /// <summary>
    /// Divide o nome em segmentos significativos (barra, hífen, parênteses).
    /// </summary>
    private static IEnumerable<string> SplitSegments(string normalizedName)
    {
        var separators = new[] { '/', '(', ')', '-', '–' };
        var parts = normalizedName.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        foreach (var part in parts)
        {
            var segment = SmartSearchTextNormalizer.Normalize(part);
            if (!string.IsNullOrWhiteSpace(segment))
            {
                yield return segment;
            }
        }
    }

    /// <summary>
    /// Monta frases consecutivas e tokens relevantes dentro de um segmento.
    /// </summary>
    private static IEnumerable<string> BuildWordPhrases(string segment)
    {
        var words = segment
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(static word => !NameStopWords.Contains(word))
            .Where(static word => word.Length >= 3)
            .ToArray();

        if (words.Length == 0)
        {
            yield break;
        }

        foreach (var word in words)
        {
            yield return word;
        }

        for (var size = 2; size <= words.Length; size++)
        {
            for (var start = 0; start <= words.Length - size; start++)
            {
                yield return string.Join(' ', words.Skip(start).Take(size));
            }
        }
    }

    /// <summary>
    /// Expande formas profissionais comuns (ex.: cardiologia → cardiologista).
    /// </summary>
    private static IEnumerable<string> ExpandProfessionalForms(string segment)
    {
        if (segment.EndsWith("logia", StringComparison.Ordinal))
        {
            yield return string.Concat(segment.AsSpan(0, segment.Length - 5), "logista");
        }

        if (segment.EndsWith("iatria", StringComparison.Ordinal))
        {
            yield return string.Concat(segment.AsSpan(0, segment.Length - 5), "iatra");
        }

        if (segment.EndsWith("tricia", StringComparison.Ordinal))
        {
            yield return string.Concat(segment.AsSpan(0, segment.Length - 6), "triciatra");
        }
    }
}
