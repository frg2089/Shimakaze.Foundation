namespace Shimakaze.Foundation.Runtime.Threading;

public interface IDispatcherTask
{
    DispatcherPriority Priority { get; }
    CancellationToken CancellationToken { get; }
    void Invoke();
    IDispatcherTaskAwaiter GetAwaiter();
}

public interface IDispatcherTask<out TResult> : IDispatcherTask
{
    new IDispatcherTaskAwaiter<TResult> GetAwaiter();
    IDispatcherTaskAwaiter IDispatcherTask.GetAwaiter() => GetAwaiter();
}