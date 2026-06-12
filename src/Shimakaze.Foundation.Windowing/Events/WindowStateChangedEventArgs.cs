using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class WindowStateChangedEventArgs(WindowState newState) : EventArgs
{
    public WindowState State { get; } = newState;
}