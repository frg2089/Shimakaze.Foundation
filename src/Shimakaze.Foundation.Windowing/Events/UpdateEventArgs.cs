namespace Shimakaze.Foundation.Windowing.Events;

public sealed class UpdateEventArgs(double deltaTime) : EventArgs
{
    public double DeltaTime { get; } = deltaTime;
}