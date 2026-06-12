using System.ComponentModel;
using System.Drawing;

using Shimakaze.Foundation.Windowing.Events;

using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public partial class PlatformWindow : IDisposable
{
    private IWindow _native = default!;

    private bool _disposedValue;

    public virtual SizeF Size
    {
        get => new(_native.Size.X, _native.Size.Y);
        set => _native.Size = new((int)value.Width, (int)value.Height);
    }

    public bool IsInitialized => _native.IsInitialized;

    /// <summary>
    /// Gets or sets whether vertical synchronization (VSync) is enabled,
    /// synchronizing the frame rate with the display's refresh rate.
    /// </summary>
    public bool VSync
    {
        get => _native.VSync;
        set => _native.VSync = value;
    }

    internal bool IsClosing => _native.IsClosing;

    public event UIEventHandler<PlatformWindow, WindowMoveEventArgs>? Move;
    public event UIEventHandler<PlatformWindow, WindowStateChangedEventArgs>? StateChanged;
    public event UIEventHandler<PlatformWindow, WindowFocusChangedEventArgs>? FocusChanged;

    public event UIEventHandler<PlatformWindow, WindowResizeEventArgs>? Resize;
    public event UIEventHandler<PlatformWindow, WindowResizeEventArgs>? FramebufferResize;

    public event UIEventHandler<PlatformWindow>? Initialize;
    public event UIEventHandler<PlatformWindow, UpdateEventArgs>? Update;
    public event UIEventHandler<PlatformWindow, UpdateEventArgs>? Render;
    public event UIEventHandler<PlatformWindow, CancelEventArgs>? Closing;
    public event UIEventHandler<PlatformWindow>? Closed;

    public event UIEventHandler<PlatformWindow, FileDropEventArgs>? FileDrop;


    internal void SetNative(IWindow native)
    {
        native.Move += OnMove;
        native.StateChanged += OnStateChanged;
        native.FileDrop += OnFileDrop;
        native.Resize += OnResize;
        native.FramebufferResize += OnFramebufferResize;
        native.Closing += () => OnClosing(false);
        native.FocusChanged += OnFocusChanged;
        native.Load += OnInitialize;
        native.Update += OnUpdate;
        native.Render += OnRender;
        _native = native;
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public IWindow DangerousGetNative() => _native;

    internal void OnLoop()
    {
        _native.DoEvents();
        _native.DoUpdate();
        _native.DoRender();
        if (IsClosing)
        {
            _native.DoEvents();
            _native.Reset();
        }
    }

    protected virtual void OnMove(Vector2D<int> position)
        => Move?.Invoke(this, new(position));

    protected virtual void OnStateChanged(WindowState windowState)
        => StateChanged?.Invoke(this, new(windowState));

    protected virtual void OnFocusChanged(bool focused)
        => FocusChanged?.Invoke(this, new(focused));

    protected virtual void OnResize(Vector2D<int> newSize)
        => Resize?.Invoke(this, new(newSize));

    protected virtual void OnFramebufferResize(Vector2D<int> newSize)
        => FramebufferResize?.Invoke(this, new(newSize));

    protected virtual void OnInitialize()
        => Initialize?.Invoke(this, EventArgs.Empty);

    protected virtual void OnUpdate(double deltaTime)
        => Update?.Invoke(this, new(deltaTime));

    protected virtual void OnRender(double deltaTime)
        => Render?.Invoke(this, new(deltaTime));

    protected virtual void OnClosing(bool cancel)
    {
        CancelEventArgs cancelEventArgs = new(cancel);
        Closing?.Invoke(this, cancelEventArgs);
        if (cancelEventArgs.Cancel)
            _native.IsClosing = false;

        if (_native.IsClosing)
            Closed?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnFileDrop(string[] paths)
        => FileDrop?.Invoke(this, new(paths));

    public void Close() => _native.Close();

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            _native.Dispose();
        }

        _disposedValue = true;
    }

    // ~Window()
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