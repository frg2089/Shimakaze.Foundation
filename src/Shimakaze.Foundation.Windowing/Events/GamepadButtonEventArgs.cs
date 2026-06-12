using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class GamepadButtonEventArgs(IGamepad gamepad, Button button) : GamepadEventArgs(gamepad)
{
    public Button Button { get; } = button;
}