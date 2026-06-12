using Silk.NET.Input;
using Silk.NET.Input.Extensions;

namespace Shimakaze.Foundation.Windowing.Events;

public abstract class KeyboardEventArgs(IKeyboard keyboard) : InputDeviceEventArgs(keyboard)
{
    public IKeyboard Keyboard { get; } = keyboard;
    public KeyboardState State { get; } = keyboard.CaptureState();
}