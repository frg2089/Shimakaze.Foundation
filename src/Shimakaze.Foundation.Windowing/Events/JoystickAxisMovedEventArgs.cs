using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class JoystickAxisMovedEventArgs(IJoystick joystick, Axis axis) : JoystickEventArgs(joystick)
{
    public Axis Axis { get; } = axis;
}