using System.Collections.Concurrent;
using System.ComponentModel;
using System.Drawing;
using System.Numerics;

using Shimakaze.Foundation.Windowing.Events;

using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public partial class PlatformWindow : IDisposable
{
    private IWindow _native = default!;
    private IInputContext? _inputContext;
    private Func<IWindow, IInputContext>? _inputContextFactory;
    private readonly ConcurrentDictionary<Key, KeyboardManagerContext> _states = new();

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

    internal bool IsClosing { get; private set; }

    /// <summary>
    /// 首次按键重复延迟（秒），默认 0.5 秒
    /// </summary>
    public TimeSpan InitialRepeatDelay { get; set; } = TimeSpan.FromSeconds(0.5);

    /// <summary>
    /// 后续按键重复间隔（秒），默认 0.05 秒
    /// </summary>
    public TimeSpan RepeatInterval { get; set; } = TimeSpan.FromSeconds(0.05);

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

    public event UIEventHandler<PlatformWindow, InputDeviceConnectionChangedEventArgs>? InputDeviceConnectionChanged;

    public event UIEventHandler<PlatformWindow, JoystickAxisMovedEventArgs>? JoystickAxisMoved;
    public event UIEventHandler<PlatformWindow, JoystickHatMovedEventArgs>? JoystickHatMoved;
    public event UIEventHandler<PlatformWindow, JoystickButtonEventArgs>? JoystickButtonUp;
    public event UIEventHandler<PlatformWindow, JoystickButtonEventArgs>? JoystickButtonDown;

    public event UIEventHandler<PlatformWindow, GamepadTriggerMovedEventArgs>? GamepadTriggerMoved;
    public event UIEventHandler<PlatformWindow, GamepadThumbstickMovedEventArgs>? GamepadThumbstickMoved;
    public event UIEventHandler<PlatformWindow, GamepadButtonEventArgs>? GamepadButtonUp;
    public event UIEventHandler<PlatformWindow, GamepadButtonEventArgs>? GamepadButtonDown;

    public event UIEventHandler<PlatformWindow, MouseScrollEventArgs>? MouseScroll;
    public event UIEventHandler<PlatformWindow, MouseMoveEventArgs>? MouseMove;
    public event UIEventHandler<PlatformWindow, MouseClickEventArgs>? MouseDoubleClick;
    public event UIEventHandler<PlatformWindow, MouseClickEventArgs>? MouseClick;
    public event UIEventHandler<PlatformWindow, MouseButtonEventArgs>? MouseUp;
    public event UIEventHandler<PlatformWindow, MouseButtonEventArgs>? MouseDown;

    public event UIEventHandler<PlatformWindow, KeyboardKeyEventArgs>? KeyboardKeyDown;
    public event UIEventHandler<PlatformWindow, KeyboardKeyEventArgs>? KeyboardKeyUp;
    public event UIEventHandler<PlatformWindow, KeyboardKeyPressedEventArgs>? KeyboardKeyPressed;

    internal void SetNative(IWindow native, Func<IWindow, IInputContext> inputContextFactory)
    {
        native.Move += OnMove;
        native.StateChanged += OnStateChanged;
        native.FileDrop += OnFileDrop;
        native.Resize += OnResize;
        native.FramebufferResize += OnFramebufferResize;
        native.Closing += OnClosing;
        native.FocusChanged += OnFocusChanged;
        native.Load += OnInitialize;
        native.Update += OnUpdate;
        native.Render += OnRender;
        _native = native;
        _inputContextFactory = inputContextFactory;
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
    {
        if (_inputContextFactory is not null)
        {
            _inputContext = _inputContextFactory(_native);
            _inputContext.ConnectionChanged += OnInputDeviceConnectionChanged;
            foreach (var device in _inputContext.Devices)
                InitializeInputDevice(device, device.IsConnected);
        }
        Initialize?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnUpdate(double deltaTime)
    {
        foreach (var state in _states.Values)
        {
            var prevTime = state.PressingTime;
            state.PressingTime += TimeSpan.FromSeconds(deltaTime);
            var curTime = state.PressingTime;

            // 检查是否已经超过初始延迟，未超过则不触发重复
            if (curTime < InitialRepeatDelay)
                continue;

            var prevOver = prevTime - InitialRepeatDelay;
            var curOver = curTime - InitialRepeatDelay;

            var curRep = (int)(curOver / RepeatInterval);
            var prevRep = (int)(prevOver / RepeatInterval);

            if (curRep > prevRep)
                OnKeyboardKeyPressed(state);
        }

        Update?.Invoke(this, new(deltaTime));
    }

    protected virtual void OnRender(double deltaTime)
        => Render?.Invoke(this, new(deltaTime));

    protected virtual void OnClosing(CancelEventArgs cancelEventArgs)
    {
        Closing?.Invoke(this, cancelEventArgs);
        if (cancelEventArgs.Cancel)
            _native.IsClosing = false;
    }

    protected virtual void OnClosed()
    {
        IsClosing = true;
        Closed?.Invoke(this, EventArgs.Empty);
    }

    private void OnClosing()
    {
        CancelEventArgs cancelEventArgs = new();
        OnClosing(cancelEventArgs);

        if (_native.IsClosing)
            OnClosed();
    }

    protected virtual void OnFileDrop(string[] paths)
        => FileDrop?.Invoke(this, new(paths));


    protected virtual void OnGamepadButtonDown(IGamepad gamepad, Button button)
    {
        GamepadButtonDown?.Invoke(this, new(gamepad, button));
    }

    protected virtual void OnGamepadButtonUp(IGamepad gamepad, Button button)
    {
        GamepadButtonUp?.Invoke(this, new(gamepad, button));
    }

    protected virtual void OnGamepadThumbstickMoved(IGamepad gamepad, Thumbstick thumbstick)
    {
        GamepadThumbstickMoved?.Invoke(this, new(gamepad, thumbstick));
    }

    protected virtual void OnGamepadTriggerMoved(IGamepad gamepad, Trigger trigger)
    {
        GamepadTriggerMoved?.Invoke(this, new(gamepad, trigger));
    }

    protected virtual void OnJoystickButtonDown(IJoystick joystick, Button button)
    {
        JoystickButtonDown?.Invoke(this, new(joystick, button));
    }

    protected virtual void OnJoystickButtonUp(IJoystick joystick, Button button)
    {
        JoystickButtonUp?.Invoke(this, new(joystick, button));
    }

    protected virtual void OnJoystickAxisMoved(IJoystick joystick, Axis axis)
    {
        JoystickAxisMoved?.Invoke(this, new(joystick, axis));
    }

    protected virtual void OnJoystickHatMoved(IJoystick joystick, Hat hat)
    {
        JoystickHatMoved?.Invoke(this, new(joystick, hat));
    }

    protected virtual void OnKeyboardKeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        KeyboardManagerContext context = new(keyboard, key, scancode);
        _states.TryAdd(key, context);
        KeyboardKeyDown?.Invoke(this, new(keyboard, key, scancode));
        OnKeyboardKeyPressed(context);
    }

    protected virtual void OnKeyboardKeyUp(IKeyboard keyboard, Key key, int scancode)
    {
        _states.Remove(key, out _);
        KeyboardKeyUp?.Invoke(this, new(keyboard, key, scancode));
    }

    protected virtual void OnKeyboardKeyPressed(KeyboardManagerContext context)
    {
        KeyboardKeyPressed?.Invoke(this, context.Build());
        context.RepeatCount++;
    }

    protected virtual void OnMouseDown(IMouse mouse, MouseButton button)
    {
        MouseDown?.Invoke(this, new(mouse, button));
    }

    protected virtual void OnMouseUp(IMouse mouse, MouseButton button)
    {
        MouseUp?.Invoke(this, new(mouse, button));
    }

    protected virtual void OnMouseClick(IMouse mouse, MouseButton button, Vector2 position)
    {
        MouseClick?.Invoke(this, new(mouse, button, position));
    }

    protected virtual void OnMouseDoubleClick(IMouse mouse, MouseButton button, Vector2 position)
    {
        MouseDoubleClick?.Invoke(this, new(mouse, button, position));
    }

    protected virtual void OnMouseMove(IMouse mouse, Vector2 position)
    {
        MouseMove?.Invoke(this, new(mouse, position));
    }

    protected virtual void OnMouseScroll(IMouse mouse, ScrollWheel wheel)
    {
        MouseScroll?.Invoke(this, new(mouse, wheel));
    }

    protected virtual void OnInputDeviceConnectionChanged(IInputDevice device, bool connected)
    {
        InitializeInputDevice(device, connected);
        InputDeviceConnectionChanged?.Invoke(this, new(device, connected));
    }

    public void Close() => _native.Close();

    private void InitializeInputDevice(IInputDevice device, bool connected)
    {
        switch (device)
        {
            case IGamepad gamepad when connected:
                gamepad.ButtonDown += OnGamepadButtonDown;
                gamepad.ButtonUp += OnGamepadButtonUp;
                gamepad.ThumbstickMoved += OnGamepadThumbstickMoved;
                gamepad.TriggerMoved += OnGamepadTriggerMoved;
                break;
            case IGamepad gamepad when !connected:
                gamepad.ButtonDown -= OnGamepadButtonDown;
                gamepad.ButtonUp -= OnGamepadButtonUp;
                gamepad.ThumbstickMoved -= OnGamepadThumbstickMoved;
                gamepad.TriggerMoved -= OnGamepadTriggerMoved;
                break;
            case IJoystick joystick when connected:
                joystick.ButtonDown += OnJoystickButtonDown;
                joystick.ButtonUp += OnJoystickButtonUp;
                joystick.AxisMoved += OnJoystickAxisMoved;
                joystick.HatMoved += OnJoystickHatMoved;
                break;
            case IJoystick joystick when !connected:
                joystick.ButtonDown -= OnJoystickButtonDown;
                joystick.ButtonUp -= OnJoystickButtonUp;
                joystick.AxisMoved -= OnJoystickAxisMoved;
                joystick.HatMoved -= OnJoystickHatMoved;
                break;
            case IKeyboard keyboard when connected:
                keyboard.KeyDown += OnKeyboardKeyDown;
                keyboard.KeyUp += OnKeyboardKeyUp;
                break;
            case IKeyboard keyboard when !connected:
                keyboard.KeyDown -= OnKeyboardKeyDown;
                keyboard.KeyUp -= OnKeyboardKeyUp;
                break;
            case IMouse mouse when connected:
                mouse.MouseDown += OnMouseDown;
                mouse.MouseUp += OnMouseUp;
                mouse.Click += OnMouseClick;
                mouse.DoubleClick += OnMouseDoubleClick;
                mouse.MouseMove += OnMouseMove;
                mouse.Scroll += OnMouseScroll;
                break;
            case IMouse mouse when !connected:
                mouse.MouseDown -= OnMouseDown;
                mouse.MouseUp -= OnMouseUp;
                mouse.Click -= OnMouseClick;
                mouse.DoubleClick -= OnMouseDoubleClick;
                mouse.MouseMove -= OnMouseMove;
                mouse.Scroll -= OnMouseScroll;
                break;
        }
    }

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