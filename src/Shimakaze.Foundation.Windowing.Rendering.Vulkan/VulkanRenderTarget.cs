using Shimakaze.Foundation.Rendering;

using Silk.NET.Maths;
using Silk.NET.Windowing;

using SkiaSharp;

namespace Shimakaze.Foundation.Windowing.Rendering.Vulkan;

internal sealed partial class VulkanRenderTarget : IRenderTarget
{
    private static VulkanApplication? s_vulkanApplication;
    private readonly IWindow _window;
    private readonly VulkanWindow _vulkanWindow;
    private ulong _frames;
    private Vector2D<int> _size;
    private bool _vsync;

    private bool _disposedValue;

    public VulkanRenderTarget(IWindow window)
    {
        if (window.VkSurface is null)
            throw new NotSupportedException("window.VkSurface is null");

        _window = window;

        s_vulkanApplication ??= new(window.VkSurface);
        _vulkanWindow = new(_window, s_vulkanApplication);

        RecordWindowState();
        _vulkanWindow.CreateSwapChain();
    }

    public SKSurface Begin()
    {
        if (WindowStateChanged())
        {
            _vulkanWindow.RecreateSwapChain();
            RecordWindowState();
        }

        return _vulkanWindow.GetCurrent(_frames++);
    }

    public void End()
    {
        _vulkanWindow.End();
    }

    private void RecordWindowState()
    {
        _size = _window.FramebufferSize;
        _vsync = _window.VSync;
    }

    private bool WindowStateChanged()
    {
        if (_size != _window.FramebufferSize)
            return true;

        if (_vsync != _window.VSync)
            return true;

        return false;
    }

    private void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            _vulkanWindow.Dispose();
        }

        _disposedValue = true;
    }

    // TODO: 仅当“Dispose(bool disposing)”拥有用于释放未托管资源的代码时才替代终结器
    ~VulkanRenderTarget()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: false);
    }

    public void Dispose()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
