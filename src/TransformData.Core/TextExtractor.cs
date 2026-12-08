using System.Text.RegularExpressions;

namespace TransformData.Core;

/// <summary>
/// Extracts values from text using a regular expression.
/// </summary>
/// <remarks>
/// When the pattern defines a capture group, the first group is returned for every match;
/// otherwise the whole match is returned. Line breaks inside a value are removed and the
/// value is trimmed, so each result fits on a single output line.
/// </remarks>
public static class TextExtractor
{
    public static ExtractionResult Extract(string input, string pattern, ExtractionOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(input);
        options ??= ExtractionOptions.Default;

        var regex = CreateRegex(pattern, options);
        var values = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var matchCount = 0;

        try
        {
            foreach (Match match in regex.Matches(input))
            {
                matchCount++;

                var value = Clean(match.Groups.Count > 1 ? match.Groups[1].Value : match.Value);

                if (!options.RemoveDuplicates || seen.Add(value))
                {
                    values.Add(value);
                }
            }
        }
        catch (RegexMatchTimeoutException exception)
        {
            throw new InvalidPatternException(
                "The pattern took too long to evaluate. Try a more specific expression.", exception);
        }

        return new ExtractionResult(values, matchCount);
    }

    private static Regex CreateRegex(string pattern, ExtractionOptions options)
    {
        if (string.IsNullOrWhiteSpace(pattern))
        {
            throw new InvalidPatternException("A pattern is required.");
        }

        var regexOptions = RegexOptions.CultureInvariant;

        if (options.IgnoreCase)
        {
            regexOptions |= RegexOptions.IgnoreCase;
        }

        try
        {
            return new Regex(pattern, regexOptions, options.Timeout);
        }
        catch (ArgumentException exception)
        {
            throw new InvalidPatternException($"The pattern is not a valid regular expression: {exception.Message}", exception);
        }
    }

    private static string Clean(string value) =>
        value.Replace("\r", string.Empty, StringComparison.Ordinal)
            .Replace("\n", string.Empty, StringComparison.Ordinal)
            .Trim();
}
