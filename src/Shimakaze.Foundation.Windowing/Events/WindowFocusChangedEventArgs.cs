namespace Shimakaze.Foundation.Windowing.Events;

public sealed class WindowFocusChangedEventArgs(bool focused) : EventArgs
{
    public bool Focused { get; } = focused;
}