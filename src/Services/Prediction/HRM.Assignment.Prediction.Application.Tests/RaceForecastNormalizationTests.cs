using HRM.Assignment.Prediction.Domain.Forecasts;
using HRM.Assignment.Prediction.Domain.Forecasts.Enums;
using Xunit;

namespace HRM.Assignment.Prediction.Application.Tests;

public sealed class RaceForecastNormalizationTests
{
    private static RaceForecast NewForecast() =>
        RaceForecast.Create(Guid.NewGuid(), "qwen3.5:latest", "v1", TimeSpan.FromMinutes(15));

    [Fact]
    public void Publish_normalizes_probabilities_to_sum_1()
    {
        var f = NewForecast();
        var h1 = Guid.NewGuid();
        var h2 = Guid.NewGuid();

        // Raw values sum to 2.0 -> should be halved.
        f.Publish(new[]
        {
            new ForecastHorseResult(h1, 1.5m, "a"),
            new ForecastHorseResult(h2, 0.5m, "b")
        }, oddsMargin: 0.10m, rawResponse: "{}");

        Assert.Equal(ForecastStatus.Published, f.Status);
        var sum = f.Horses.Sum(x => x.WinProbability);
        Assert.InRange(sum, 0.999m, 1.001m);

        var top = f.Horses.Single(x => x.HorseId == h1);
        Assert.Equal(0.75m, top.WinProbability);
    }

    [Fact]
    public void Publish_derives_odds_with_house_margin()
    {
        var f = NewForecast();
        var h1 = Guid.NewGuid();

        f.Publish(new[] { new ForecastHorseResult(h1, 1m, null) }, oddsMargin: 0.10m, rawResponse: "{}");

        // Single horse -> p=1 -> odds = (1 - 0.10) / 1 = 0.90.
        var row = f.Horses.Single();
        Assert.Equal(1m, row.WinProbability);
        Assert.Equal(0.90m, row.SuggestedOdds);
    }

    [Fact]
    public void Publish_treats_all_zero_as_uniform_prior()
    {
        var f = NewForecast();
        var ids = new[] { Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid() };

        f.Publish(ids.Select(id => new ForecastHorseResult(id, 0m, null)).ToList(),
            oddsMargin: 0m, rawResponse: "{}");

        foreach (var row in f.Horses)
            Assert.Equal(0.25m, row.WinProbability);
    }

    [Fact]
    public void Publish_clamps_negative_probabilities_to_zero()
    {
        var f = NewForecast();
        var h1 = Guid.NewGuid();
        var h2 = Guid.NewGuid();

        f.Publish(new[]
        {
            new ForecastHorseResult(h1, -5m, null),
            new ForecastHorseResult(h2, 3m, null)
        }, oddsMargin: 0m, rawResponse: "{}");

        Assert.Equal(0m, f.Horses.Single(x => x.HorseId == h1).WinProbability);
        Assert.Equal(1m, f.Horses.Single(x => x.HorseId == h2).WinProbability);
    }

    [Fact]
    public void MarkFailed_sets_status_and_keeps_raw()
    {
        var f = NewForecast();
        f.MarkFailed("garbage");

        Assert.Equal(ForecastStatus.Failed, f.Status);
        Assert.Equal("garbage", f.RawResponse);
        Assert.Empty(f.Horses);
    }
}
