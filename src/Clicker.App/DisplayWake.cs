namespace Clicker.App;

/// <summary>
/// Asks Windows to keep the display and system awake while the clicker is running.
/// Periodic clicks remain the user-facing activity; this covers idle timers that ignore injected input.
/// </summary>
internal static class DisplayWake
{
    public static void KeepAwake()
    {
        NativeMethods.SetThreadExecutionState(
            NativeMethods.EsContinuous | NativeMethods.EsSystemRequired | NativeMethods.EsDisplayRequired);
    }

    public static void AllowSleep()
    {
        NativeMethods.SetThreadExecutionState(NativeMethods.EsContinuous);
    }
}
