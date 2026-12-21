namespace Clicker.Core;

/// <summary>
/// Toggle state and interval for the clicker. Independent of Windows APIs.
/// </summary>
public sealed class ClickSession
{
    public const string DefaultHotkeyName = "F6";

    public ClickInterval Interval { get; private set; } = ClickInterval.Default;

    public bool IsRunning { get; private set; }

    public string StateLabel => IsRunning ? "Çalışıyor" : "Durdu";

    public bool TrySetInterval(string? text, out IntervalParseError error)
    {
        if (!ClickInterval.TryParseSeconds(text, out var interval, out error))
        {
            return false;
        }

        Interval = interval;
        error = IntervalParseError.None;
        return true;
    }

    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    /// <summary>
    /// Starts when stopped, stops when running. Returns the new running state.
    /// </summary>
    public bool Toggle()
    {
        if (IsRunning)
        {
            Stop();
        }
        else
        {
            Start();
        }

        return IsRunning;
    }
}
