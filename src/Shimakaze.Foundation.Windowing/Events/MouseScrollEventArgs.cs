using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class MouseScrollEventArgs(IMouse mouse, ScrollWheel wheel) : MouseEventArgs(mouse)
{
    public ScrollWheel Wheel { get; } = wheel;
}