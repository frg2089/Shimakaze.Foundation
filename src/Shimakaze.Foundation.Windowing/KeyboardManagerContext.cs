using Shimakaze.Foundation.Windowing.Events;

using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing;

public sealed class KeyboardManagerContext(IKeyboard keyboard, Key key, int scancode)
{
    public TimeSpan PressingTime { get; set; }
    public int RepeatCount { get; set; }
    public IKeyboard Keyboard { get; } = keyboard;
    public Key Key { get; } = key;
    public int Scancode { get; } = scancode;

    public KeyboardKeyPressedEventArgs Build()
        => new(Keyboard, Key, Scancode, RepeatCount > 0, RepeatCount);
}