using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class GamepadThumbstickMovedEventArgs(IGamepad gamepad, Thumbstick thumbstick) : GamepadEventArgs(gamepad)
{
    public Thumbstick Thumbstick { get; } = thumbstick;
}