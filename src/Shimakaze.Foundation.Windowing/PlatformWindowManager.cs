using Shimakaze.Foundation.Runtime;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public class PlatformWindowManager() : IApplicationLifecycle, IDisposable
{
    private readonly LinkedList<PlatformWindow> _windows = [];
    private readonly Lock _lock = new();

    private bool _initialized = false;
    private bool _disposedValue;

    internal void Register(PlatformWindow window, IWindow native)
    {
        if (_windows.Contains(window))
            return;

        window.SetNative(native);
        var node = _windows.AddLast(window);
        window.Closed += (_, _) => _windows.Remove(node);

        lock (_lock)
        {
            if (_initialized)
                window.DangerousGetNative().Initialize();
        }
    }

    void IApplicationLifecycle.OnBeforeLoop()
    {
        lock (_lock)
        {
            if (_initialized)
                throw new InvalidOperationException("WindowManager is already initialized.");

            var node = _windows.First;
            while (node != null)
            {
                node.Value.DangerousGetNative().Initialize();
                node = node.Next;
            }

            _initialized = true;
        }
    }

    void IApplicationLifecycle.OnAfterLoop() => Dispose();

    void IApplicationLifecycle.OnLoop()
    {
        var node = _windows.First;
        while (node != null)
        {
            var window = node.Value;
            window.OnLoop();
            node = node.Next;
        }
    }



    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            var node = _windows.First;
            while (node != null)
            {
                _windows.Remove(node);
                var window = node.Value;
                window.Dispose();
                node = node.Next;
            }
        }

        _disposedValue = true;
    }

    // ~PlatformWindowManager()
    // {
    //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
