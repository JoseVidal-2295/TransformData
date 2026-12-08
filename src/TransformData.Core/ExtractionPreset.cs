namespace TransformData.Core;

/// <summary>
/// Frequently used patterns for pulling names and tags out of XML-like text.
/// </summary>
public sealed record ExtractionPreset(string Name, string Pattern)
{
    public static IReadOnlyList<ExtractionPreset> All { get; } =
    [
        new("Values of name=\"...\" attributes", @"name=""(.*?)"""),
        new("Values of ElementName=\"...\" attributes", @"ElementName\s*=\s*""(\w+)"""),
        new("Opening tags", "<([^/<>]+)>"),
        new("All tags", "<([^>]*)>"),
    ];

    public override string ToString() => Name;
}
