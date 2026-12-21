using Clicker.Core;

namespace Clicker.Core.Tests;

public class ClickSessionTests
{
    [Fact]
    public void Starts_stopped_with_default_interval_and_hotkey()
    {
        var session = new ClickSession();
        Assert.False(session.IsRunning);
        Assert.Equal("Durdu", session.StateLabel);
        Assert.Equal(TimeSpan.FromSeconds(5), session.Interval.Value);
        Assert.Equal("F6", ClickSession.DefaultHotkeyName);
    }

    [Fact]
    public void Toggle_starts_then_stops()
    {
        var session = new ClickSession();

        Assert.True(session.Toggle());
        Assert.True(session.IsRunning);
        Assert.Equal("Çalışıyor", session.StateLabel);

        Assert.False(session.Toggle());
        Assert.False(session.IsRunning);
        Assert.Equal("Durdu", session.StateLabel);
    }

    [Fact]
    public void Start_and_stop_are_idempotent()
    {
        var session = new ClickSession();
        session.Start();
        session.Start();
        Assert.True(session.IsRunning);

        session.Stop();
        session.Stop();
        Assert.False(session.IsRunning);
    }
}
