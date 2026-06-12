using Silk.NET.Input;
using Silk.NET.Input.Extensions;

namespace Shimakaze.Foundation.Windowing.Events;

public abstract class GamepadEventArgs(IGamepad gamepad) : InputDeviceEventArgs(gamepad)
{
    public IGamepad Gamepad { get; } = gamepad;
    public GamepadState State { get; } = gamepad.CaptureState();
}