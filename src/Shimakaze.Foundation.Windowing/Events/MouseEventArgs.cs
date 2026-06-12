using Silk.NET.Input;
using Silk.NET.Input.Extensions;

namespace Shimakaze.Foundation.Windowing.Events;

public abstract class MouseEventArgs(IMouse mouse) : InputDeviceEventArgs(mouse)
{
    public IMouse Mouse { get; } = mouse;
    public MouseState State { get; } = mouse.CaptureState();
}