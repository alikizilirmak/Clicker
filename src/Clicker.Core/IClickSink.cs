namespace Clicker.Core;

public interface IClickSink
{
    /// <summary>
    /// Left-click at the cursor's current position without moving the mouse.
    /// </summary>
    void LeftClickAtCurrentCursor();
}
