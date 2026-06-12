using System.Collections.Concurrent;

using Shimakaze.Foundation.Rendering;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing.Rendering;

public abstract class PlatformWindowRendererProvider : IWindowOptionsProvider
{
    private readonly ConcurrentDictionary<PlatformWindow, IRenderTarget> _cache = [];
    public BaseRenderer GetRenderer(PlatformWindow window) => new(_cache.GetOrAdd(
        window,
        window =>
        {
            window.Closed += Window_Closed;
            return Create(window.DangerousGetNative());
        }));

    private async void Window_Closed(PlatformWindow sender, EventArgs eventArgs)
    {
        if (_cache.TryRemove(sender, out var provider))
        {
            if (provider is IDisposable disposable)
                disposable.Dispose();
            return;
        }

        await Task.Delay(500);
        Window_Closed(sender, eventArgs);
    }

    protected abstract IRenderTarget Create(IWindow window);
    public abstract WindowOptions CreateOptions();
}
