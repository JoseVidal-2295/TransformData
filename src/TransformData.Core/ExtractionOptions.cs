namespace TransformData.Core;

public sealed record ExtractionOptions
{
    public static ExtractionOptions Default { get; } = new();

    /// <summary>
    /// Removes repeated values while keeping the order in which they first appear.
    /// </summary>
    public bool RemoveDuplicates { get; init; }

    /// <summary>
    /// Matches letters regardless of case.
    /// </summary>
    public bool IgnoreCase { get; init; }

    /// <summary>
    /// Maximum time a single pattern may run, protecting the UI from catastrophic backtracking.
    /// </summary>
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(2);
}
