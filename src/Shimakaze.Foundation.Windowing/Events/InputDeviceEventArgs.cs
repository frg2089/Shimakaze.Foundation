using Silk.NET.Input;

namespace Shimakaze.Foundation.Windowing.Events;

public abstract class InputDeviceEventArgs(IInputDevice device) : EventArgs
{
    public IInputDevice Device { get; } = device;
}