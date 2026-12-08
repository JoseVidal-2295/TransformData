namespace TransformData.Core.Tests;

public class ExtractionPresetTests
{
    public static TheoryData<ExtractionPreset> Presets()
    {
        var data = new TheoryData<ExtractionPreset>();

        foreach (var preset in ExtractionPreset.All)
        {
            data.Add(preset);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Presets))]
    public void Every_preset_is_a_valid_pattern(ExtractionPreset preset)
    {
        var exception = Record.Exception(() => TextExtractor.Extract("<root name=\"x\" ElementName=\"y\"></root>", preset.Pattern));

        Assert.Null(exception);
    }

    [Fact]
    public void ElementName_preset_extracts_element_names()
    {
        var preset = ExtractionPreset.All.Single(item => item.Pattern.StartsWith("ElementName", StringComparison.Ordinal));

        var result = TextExtractor.Extract("<a ElementName = \"Total\" />", preset.Pattern);

        Assert.Equal("Total", Assert.Single(result.Values));
    }
}
