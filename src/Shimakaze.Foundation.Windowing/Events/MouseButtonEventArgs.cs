using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public class MouseButtonEventArgs(IMouse mouse, MouseButton button) : MouseEventArgs(mouse)
{
    public MouseButton Button { get; } = button;
}