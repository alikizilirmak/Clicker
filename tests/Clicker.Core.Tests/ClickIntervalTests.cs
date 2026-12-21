using Clicker.Core;

namespace Clicker.Core.Tests;

public class ClickIntervalTests
{
    [Fact]
    public void Default_is_five_seconds()
    {
        Assert.Equal(5.0, ClickInterval.DefaultSeconds);
        Assert.Equal(TimeSpan.FromSeconds(5), ClickInterval.Default.Value);
    }

    [Theory]
    [InlineData("5")]
    [InlineData("5.5")]
    [InlineData("5,5")]
    [InlineData("  2  ")]
    [InlineData("0.1")]
    public void Accepts_positive_intervals(string text)
    {
        Assert.True(ClickInterval.TryParseSeconds(text, out var interval, out var error));
        Assert.Equal(IntervalParseError.None, error);
        Assert.True(interval.TotalSeconds > 0);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0.0")]
    [InlineData("-1")]
    [InlineData("-0.5")]
    [InlineData("-5")]
    public void Rejects_zero_and_negative(string text)
    {
        Assert.False(ClickInterval.TryParseSeconds(text, out _, out var error));
        Assert.Equal(IntervalParseError.NotPositive, error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_empty(string? text)
    {
        Assert.False(ClickInterval.TryParseSeconds(text, out _, out var error));
        Assert.Equal(IntervalParseError.Empty, error);
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("beş")]
    [InlineData("5s")]
    public void Rejects_non_numeric(string text)
    {
        Assert.False(ClickInterval.TryParseSeconds(text, out _, out var error));
        Assert.Equal(IntervalParseError.NotANumber, error);
    }

    [Fact]
    public void Session_keeps_previous_interval_when_value_is_rejected()
    {
        var session = new ClickSession();
        Assert.True(session.TrySetInterval("8", out _));
        Assert.False(session.TrySetInterval("0", out var error));
        Assert.Equal(IntervalParseError.NotPositive, error);
        Assert.Equal(8, session.Interval.TotalSeconds);
        Assert.False(session.TrySetInterval("-3", out _));
        Assert.Equal(8, session.Interval.TotalSeconds);
    }
}
