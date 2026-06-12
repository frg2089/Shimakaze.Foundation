using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class GamepadTriggerMovedEventArgs(IGamepad gamepad, Trigger trigger) : GamepadEventArgs(gamepad)
{
    public Trigger Trigger { get; } = trigger;
}