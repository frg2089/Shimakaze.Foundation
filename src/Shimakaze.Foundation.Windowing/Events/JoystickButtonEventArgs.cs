using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class JoystickButtonEventArgs(IJoystick joystick, Button button) : JoystickEventArgs(joystick)
{
    public Button Button { get; } = button;
}