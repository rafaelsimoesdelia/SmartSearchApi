namespace vivestone.bff.Application.Services.MedHub.SmartSearch;

/// <summary>
/// Similaridade textual para busca aproximada de palavras-chave clínicas.
/// </summary>
internal static class SmartSearchTextSimilarity
{
  private const double MinimumKeywordLengthForFuzzy = 4d;

  /// <summary>
  /// Calcula similaridade normalizada (0 a 1) entre duas strings.
  /// </summary>
  public static double Calculate(string left, string right)
  {
    if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
    {
      return 0d;
    }

    if (left.Equals(right, StringComparison.Ordinal))
    {
      return 1d;
    }

    var distance = LevenshteinDistance(left, right);
    var maxLength = Math.Max(left.Length, right.Length);
    return maxLength == 0 ? 0d : 1d - distance / (double)maxLength;
  }

  /// <summary>
  /// Indica se a keyword é longa o suficiente para comparação fuzzy.
  /// </summary>
  public static bool IsEligibleKeyword(string keyword) =>
    !string.IsNullOrWhiteSpace(keyword)
    && keyword.Length >= MinimumKeywordLengthForFuzzy;

  /// <summary>
  /// Distância de Levenshtein entre duas strings.
  /// </summary>
  private static int LevenshteinDistance(string left, string right)
  {
    var leftLength = left.Length;
    var rightLength = right.Length;

    if (leftLength == 0)
    {
      return rightLength;
    }

    if (rightLength == 0)
    {
      return leftLength;
    }

    var costs = new int[leftLength + 1];
    for (var i = 0; i <= leftLength; i++)
    {
      costs[i] = i;
    }

    for (var j = 1; j <= rightLength; j++)
    {
      costs[0] = j;
      var previousDiagonal = j - 1;

      for (var i = 1; i <= leftLength; i++)
      {
        var temp = costs[i];
        var substitutionCost = left[i - 1] == right[j - 1] ? 0 : 1;
        costs[i] = Math.Min(
          Math.Min(costs[i] + 1, costs[i - 1] + 1),
          previousDiagonal + substitutionCost
        );
        previousDiagonal = temp;
      }
    }

    return costs[leftLength];
  }
}
