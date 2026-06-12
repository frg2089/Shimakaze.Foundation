using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class InputDeviceConnectionChangedEventArgs(IInputDevice device, bool connected) : InputDeviceEventArgs(device)
{
    public bool Connected { get; } = connected;
}