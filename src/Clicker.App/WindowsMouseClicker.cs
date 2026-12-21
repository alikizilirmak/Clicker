using System.Runtime.InteropServices;
using Clicker.Core;

namespace Clicker.App;

internal sealed class WindowsMouseClicker : IClickSink
{
    public void LeftClickAtCurrentCursor()
    {
        var inputs = new NativeMethods.INPUT[2];
        inputs[0] = CreateMouseInput(NativeMethods.MouseeventfLeftdown);
        inputs[1] = CreateMouseInput(NativeMethods.MouseeventfLeftup);

        var sent = NativeMethods.SendInput(
            (uint)inputs.Length,
            inputs,
            Marshal.SizeOf<NativeMethods.INPUT>());

        if (sent != inputs.Length)
        {
            throw new InvalidOperationException("Sol tıklama gönderilemedi.");
        }
    }

    private static NativeMethods.INPUT CreateMouseInput(uint flags) => new()
    {
        type = NativeMethods.InputMouse,
        U = new NativeMethods.InputUnion
        {
            mi = new NativeMethods.MOUSEINPUT
            {
                dx = 0,
                dy = 0,
                mouseData = 0,
                dwFlags = flags,
                time = 0,
                dwExtraInfo = UIntPtr.Zero
            }
        }
    };
}
