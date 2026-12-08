namespace TransformData.Core.Tests;

public class TextExtractorTests
{
    private const string Xml = """
        <Field name="CustomerId" ElementName="Id" />
        <Field name="CustomerName" ElementName="Name" />
        <Field name="CustomerId" ElementName="Id" />
        """;

    [Fact]
    public void Returns_the_first_capture_group_of_every_match()
    {
        var result = TextExtractor.Extract(Xml, "name=\"(.*?)\"");

        Assert.Equal(new[] { "CustomerId", "CustomerName", "CustomerId" }, result.Values);
        Assert.Equal(3, result.MatchCount);
    }

    [Fact]
    public void Can_remove_duplicate_values()
    {
        var result = TextExtractor.Extract(Xml, "name=\"(.*?)\"", new ExtractionOptions { RemoveDuplicates = true });

        Assert.Equal(new[] { "CustomerId", "CustomerName" }, result.Values);
        Assert.Equal(3, result.MatchCount);
    }

    [Fact]
    public void Uses_the_whole_match_when_the_pattern_has_no_group()
    {
        var result = TextExtractor.Extract("a1 b2 c3", @"\d");

        Assert.Equal(new[] { "1", "2", "3" }, result.Values);
    }

    [Fact]
    public void Removes_line_breaks_and_surrounding_spaces_from_values()
    {
        var result = TextExtractor.Extract("<tag>\r\n  value \n</tag>", @"<tag>([\s\S]*?)</tag>");

        Assert.Equal("value", Assert.Single(result.Values));
    }

    [Fact]
    public void Can_ignore_case()
    {
        var result = TextExtractor.Extract("NAME=\"A\"", "name=\"(.*?)\"", new ExtractionOptions { IgnoreCase = true });

        Assert.Equal("A", Assert.Single(result.Values));
    }

    [Fact]
    public void Returns_no_values_when_nothing_matches()
    {
        var result = TextExtractor.Extract("plain text", "<([^>]*)>");

        Assert.Empty(result.Values);
        Assert.Equal(0, result.MatchCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("name=\"(.*?\"")]   // unbalanced parenthesis
    public void Rejects_empty_or_invalid_patterns(string pattern)
    {
        Assert.Throws<InvalidPatternException>(() => TextExtractor.Extract(Xml, pattern));
    }

    [Fact]
    public void Stops_patterns_that_take_too_long()
    {
        var input = new string('a', 30) + "!";
        var options = new ExtractionOptions { Timeout = TimeSpan.FromMilliseconds(50) };

        Assert.Throws<InvalidPatternException>(() => TextExtractor.Extract(input, "^(a+)+$", options));
    }

    [Fact]
    public void Joins_values_with_the_requested_separator()
    {
        var result = new ExtractionResult(new[] { "a", "b" }, 2);

        Assert.Equal("a|b", result.ToText("|"));
    }
}
