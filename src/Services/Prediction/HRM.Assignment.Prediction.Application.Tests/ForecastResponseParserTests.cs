using HRM.Assignment.Prediction.Application.Common.Ai;
using Xunit;

namespace HRM.Assignment.Prediction.Application.Tests;

public sealed class ForecastResponseParserTests
{
    private static readonly string A = Guid.NewGuid().ToString();
    private static readonly string B = Guid.NewGuid().ToString();

    [Fact]
    public void Parses_clean_json()
    {
        var json = $"{{\"horses\":[{{\"horseId\":\"{A}\",\"winProbability\":0.6,\"reasoning\":\"strong\"}}," +
                   $"{{\"horseId\":\"{B}\",\"winProbability\":0.4,\"reasoning\":\"ok\"}}]}}";

        Assert.True(ForecastResponseParser.TryParse(json, out var results));
        Assert.Equal(2, results.Count);
        Assert.Equal(0.6m, results[0].WinProbability);
        Assert.Equal("strong", results[0].Reasoning);
    }

    [Fact]
    public void Extracts_json_wrapped_in_prose_and_code_fence()
    {
        var content = "Sure, here is my analysis:\n```json\n" +
                      $"{{\"horses\":[{{\"horseId\":\"{A}\",\"winProbability\":1.0}}]}}\n```\nHope that helps!";

        Assert.True(ForecastResponseParser.TryParse(content, out var results));
        Assert.Single(results);
        Assert.Equal(Guid.Parse(A), results[0].HorseId);
    }

    [Fact]
    public void Accepts_probability_as_string()
    {
        var json = $"{{\"horses\":[{{\"horseId\":\"{A}\",\"winProbability\":\"0.25\"}}]}}";
        Assert.True(ForecastResponseParser.TryParse(json, out var results));
        Assert.Equal(0.25m, results[0].WinProbability);
    }

    [Fact]
    public void Skips_rows_with_bad_id_or_missing_probability()
    {
        var json = $"{{\"horses\":[{{\"horseId\":\"not-a-guid\",\"winProbability\":0.5}}," +
                   $"{{\"horseId\":\"{A}\"}}," +
                   $"{{\"horseId\":\"{B}\",\"winProbability\":0.5}}]}}";

        Assert.True(ForecastResponseParser.TryParse(json, out var results));
        Assert.Single(results);
        Assert.Equal(Guid.Parse(B), results[0].HorseId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("the model refused to answer")]
    [InlineData("{\"unexpected\":true}")]
    [InlineData("{ broken json ")]
    public void Returns_false_for_unusable_content(string content)
    {
        Assert.False(ForecastResponseParser.TryParse(content, out var results));
        Assert.Empty(results);
    }
}
