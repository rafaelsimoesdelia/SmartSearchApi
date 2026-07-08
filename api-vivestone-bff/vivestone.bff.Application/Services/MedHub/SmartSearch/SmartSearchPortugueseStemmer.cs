namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Raiz lexical portuguesa para relacionar palavras da mesma família (ex.: emagrecimento ↔ emagrecer).
/// </summary>
internal static class SmartSearchPortugueseStemmer
{
    public const int MinimumRootLength = 5;

    private static readonly string[] SuffixesByLengthDesc =
    [
        "amento",
        "imento",
        "mente",
        "icao",
        "acao",
        "sao",
        "avel",
        "ivel",
        "dora",
        "dor",
        "ando",
        "endo",
        "ados",
        "adas",
        "ido",
        "ada",
        "ado",
        "ivo",
        "iva",
        "cao",
        "ar",
        "er",
        "ir",
        "or",
    ];

    /// <summary>
    /// Remove sufixos comuns para aproximar substantivos, verbos e adjetivos relacionados.
    /// </summary>
    public static string Stem(string normalizedWord)
    {
        var word = normalizedWord.Trim();
        if (word.Length < 4)
        {
            return word;
        }

        foreach (var suffix in SuffixesByLengthDesc)
        {
            if (word.Length <= suffix.Length + 3)
            {
                continue;
            }

            if (word.EndsWith(suffix, StringComparison.Ordinal))
            {
                return word[..^suffix.Length];
            }
        }

        return word;
    }

    /// <summary>
    /// Indica se duas palavras compartilham a mesma raiz lexical relevante.
    /// </summary>
    public static bool ShareRoot(string left, string right)
    {
        if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
        {
            return false;
        }

        if (left.Equals(right, StringComparison.Ordinal))
        {
            return true;
        }

        var rawPrefix = CommonPrefixLength(left, right);
        if (rawPrefix >= MinimumRootLength)
        {
            return true;
        }

        var leftStem = Stem(left);
        var rightStem = Stem(right);

        if (
            leftStem.Length >= MinimumRootLength
            && leftStem.Equals(rightStem, StringComparison.Ordinal)
        )
        {
            return true;
        }

        var stemPrefix = CommonPrefixLength(leftStem, rightStem);
        return stemPrefix >= MinimumRootLength;
    }

    /// <summary>
    /// Comprimento do prefixo comum entre duas strings.
    /// </summary>
    private static int CommonPrefixLength(string left, string right)
    {
        var limit = Math.Min(left.Length, right.Length);
        var index = 0;

        while (index < limit && left[index] == right[index])
        {
            index++;
        }

        return index;
    }
}
