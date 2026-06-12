using System.Collections.Concurrent;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace Shimakaze.Foundation.Runtime.Threading;

public sealed class Dispatcher
{
    private readonly ConcurrentQueue<IDispatcherTask> _high = new();
    private readonly ConcurrentQueue<IDispatcherTask> _normal = new();
    private readonly ConcurrentQueue<IDispatcherTask> _low = new();
    private readonly ConcurrentQueue<IDispatcherTask> _idle = new();

    private readonly Thread _thread;

    /// <summary>
    /// 初始化调度器，创建并配置UI线程
    /// </summary>
    public Dispatcher()
    {
        _thread = new(UIThreadRun)
        {
            Name = "UI Thread",
            IsBackground = false,
        };

        if (OperatingSystem.IsWindows())
            _thread.SetApartmentState(ApartmentState.STA);
    }

    private void UIThreadRun(object? state)
    {
        ArgumentNullException.ThrowIfNull(state);
        DispatcherSynchronizationContext context = new(this);
        SynchronizationContext.SetSynchronizationContext(context);
        ((Action)state)();
    }

    public void Start(Action action) => _thread.Start(action);

    public bool Wait(TimeSpan timeout) => _thread.Join(timeout);

    /// <summary>
    /// 检查当前线程是否为UI线程
    /// </summary>
    /// <returns>如果当前线程是UI线程返回true，否则返回false</returns>
    public bool CheckAccess() => _thread == Thread.CurrentThread;

    /// <summary>
    /// 将操作加入调度队列
    /// </summary>
    /// <param name="priority">调度优先级</param>
    /// <param name="handler">要执行的操作</param>
    private void Enqueue(IDispatcherTask task)
    {
        var queue = task.Priority switch
        {
            DispatcherPriority.Idle => _idle,
            DispatcherPriority.Low => _low,
            DispatcherPriority.Normal => _normal,
            DispatcherPriority.High => _high,
            _ => _normal,
        };
        queue.Enqueue(task);
    }

    public bool Dequeue([NotNullWhen(true)] out IDispatcherTask? task)
    {
        if (_high.TryDequeue(out task))
            return true;

        if (_normal.TryDequeue(out task))
            return true;

        if (_low.TryDequeue(out task))
            return true;

        if (_idle.TryDequeue(out task))
            return true;

        task = null;
        return false;
    }

    /// <summary>
    /// 在 UI 线程上执行操作
    /// </summary>
    /// <param name="priority">调度优先级</param>
    /// <param name="action">要执行的操作</param>
    /// <param name="cancellationToken">取消令牌</param>
    public IDispatcherTask InvokeAsync(DispatcherPriority priority, Action action, CancellationToken cancellationToken = default)
        => InvokeAsync(priority, _ => action(), cancellationToken);

    /// <summary>
    /// 在 UI 线程上执行操作
    /// </summary>
    /// <param name="priority">调度优先级</param>
    /// <param name="action">要执行的操作</param>
    /// <param name="cancellationToken">取消令牌</param>
    public IDispatcherTask InvokeAsync(DispatcherPriority priority, Action<CancellationToken> action, CancellationToken cancellationToken = default)
    {
        DispatcherTask task = new(priority, action, cancellationToken);
        Enqueue(task);
        return task;
    }

    /// <summary>
    /// 在 UI 线程上执行操作
    /// </summary>
    /// <param name="priority">调度优先级</param>
    /// <param name="action">要执行的操作</param>
    /// <param name="cancellationToken">取消令牌</param>
    public IDispatcherTask<TResult> InvokeAsync<TResult>(DispatcherPriority priority, Func<TResult> action, CancellationToken cancellationToken = default)
        => InvokeAsync(priority, _ => action(), cancellationToken);

    /// <summary>
    /// 在 UI 线程上执行操作
    /// </summary>
    /// <param name="priority">调度优先级</param>
    /// <param name="action">要执行的操作</param>
    /// <param name="cancellationToken">取消令牌</param>
    public IDispatcherTask<TResult> InvokeAsync<TResult>(DispatcherPriority priority, Func<CancellationToken, TResult> action, CancellationToken cancellationToken = default)
    {
        DispatcherTask<TResult> task = new(priority, action, cancellationToken);
        Enqueue(task);
        return task;
    }
}