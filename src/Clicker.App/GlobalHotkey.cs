namespace Clicker.App;

internal sealed class GlobalHotkey : NativeWindow, IDisposable
{
    public const int HotkeyId = 1;

    public event EventHandler? Pressed;

    public GlobalHotkey()
    {
        CreateHandle(new CreateParams());
    }

    public bool RegisterF6()
    {
        Unregister();
        return NativeMethods.RegisterHotKey(
            Handle,
            HotkeyId,
            NativeMethods.ModNoRepeat,
            NativeMethods.VkF6);
    }

    public void Unregister()
    {
        if (Handle != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
        }
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == NativeMethods.WmHotkey && m.WParam.ToInt32() == HotkeyId)
        {
            Pressed?.Invoke(this, EventArgs.Empty);
        }

        base.WndProc(ref m);
    }

    public void Dispose()
    {
        Unregister();
        DestroyHandle();
    }
}
