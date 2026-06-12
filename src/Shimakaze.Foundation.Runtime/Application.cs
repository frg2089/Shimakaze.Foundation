using Shimakaze.Foundation.Runtime.Threading;

namespace Shimakaze.Foundation.Runtime;

public class Application(Dispatcher dispatcher, IEnumerable<IApplicationLifecycle> lifecycles)
{
    private readonly CancellationTokenSource _cancellationTokenSource = new();

    public Task StartAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.Register(_cancellationTokenSource.Cancel);
        dispatcher.Start(MainLoop);
        return Task.CompletedTask;
    }

    public Task<bool> WaitAsync(CancellationToken cancellationToken = default) => Task.Run(() =>
    {
        while (dispatcher.Wait(TimeSpan.Zero))
        {
            if (cancellationToken.IsCancellationRequested)
                return false;
        }

        return true;
    }, cancellationToken);

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        await StartAsync(cancellationToken);
        await WaitAsync(cancellationToken);
    }

    private void MainLoop()
    {
        foreach (var lifecycle in lifecycles)
            lifecycle.OnBeforeLoop();

        while (!_cancellationTokenSource.IsCancellationRequested)
        {
            if (dispatcher.Dequeue(out var task))
            {
                if (!task.CancellationToken.IsCancellationRequested)
                    task.Invoke();
            }

            foreach (var lifecycle in lifecycles)
            {
                lifecycle.OnLoop();
                if (lifecycle.RequestShutdown)
                    goto End;
            }

            Thread.Yield();
        }

    End:
        foreach (var lifecycle in lifecycles.Reverse())
            lifecycle.OnAfterLoop();
    }

    public void Shutdown() => _cancellationTokenSource.Cancel();
}
