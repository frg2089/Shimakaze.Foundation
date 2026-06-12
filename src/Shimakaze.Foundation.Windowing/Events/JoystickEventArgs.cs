using Silk.NET.Input;
using Silk.NET.Input.Extensions;

namespace Shimakaze.Foundation.Windowing.Events;

public abstract class JoystickEventArgs(IJoystick joystick) : InputDeviceEventArgs(joystick)
{
    public IJoystick Joystick { get; } = joystick;
    public JoystickState State { get; } = joystick.CaptureState();
}