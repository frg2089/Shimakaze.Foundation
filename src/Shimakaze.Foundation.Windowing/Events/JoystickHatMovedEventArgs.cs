using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class JoystickHatMovedEventArgs(IJoystick joystick, Hat hat) : JoystickEventArgs(joystick)
{
    public Hat Hat { get; } = hat;
}