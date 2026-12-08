namespace TransformData.Core;

public sealed record ExtractionResult(IReadOnlyList<string> Values, int MatchCount)
{
    public string ToText(string separator) => string.Join(separator, Values);
}
