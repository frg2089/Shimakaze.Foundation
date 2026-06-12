using System.Drawing;

using Microsoft.Extensions.DependencyInjection;

using Shimakaze.Foundation.Rendering;
using Shimakaze.Foundation.Rendering.Extensions;
using Shimakaze.Foundation.Runtime;
using Shimakaze.Foundation.Windowing;
using Shimakaze.Foundation.Windowing.GLFW;
using Shimakaze.Foundation.Windowing.Rendering;
using Shimakaze.Foundation.Windowing.Rendering.OpenGL;
using Shimakaze.Foundation.Windowing.Rendering.Vulkan;
using Shimakaze.Foundation.Windowing.SDL;

using Silk.NET.Input;
using Silk.NET.Windowing;

using SkiaSharp;

Console.WriteLine("Hello, World!");

var builder = ApplicationBuilder.Create();

//builder.Services.AddPlatformWindowFactory<GlfwPlatformWindowFactory>();
builder.Services.AddPlatformWindowFactory<SdlPlatformWindowFactory>();

//builder.Services.AddPlatformWindowRendererProvider<OpenGLPlatformWindowRendererProvider>();
builder.Services.AddPlatformWindowRendererProvider<VulkanPlatformWindowRendererProvider>();

builder.Services.AddSingleton<PlatformWindow, MainWindow>();

Application app = builder.Build();

await app.RunAsync();

internal sealed class MainWindow(PlatformWindowRendererProvider rendererProvider) : PlatformWindow
{
    private readonly SKPaint _paint = new()
    {
        Color = SKColors.Black,
    };

    private readonly SKFont _font = new(SKTypeface.Default)
    {
    };

    private double _time;

    private int _frameCount = 0;
    private double _timeAccumulator = 0f;
    private double _currentFps = 0f;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        IWindow native = DangerousGetNative();
        Console.WriteLine(native.Native?.Kind);
    }

    protected override void OnMouseDown(IMouse mouse, MouseButton button)
    {
        base.OnMouseDown(mouse, button);
        Console.WriteLine($"Mouse {button} clicked at {mouse.Position}");
    }

    protected override void OnKeyboardKeyDown(IKeyboard keyboard, Key key, int scancode)
    {
        base.OnKeyboardKeyDown(keyboard, key, scancode);
        Console.WriteLine($"Keyboard {key} down");
    }

    protected override void OnRender(double deltaTime)
    {
        _frameCount++;
        _timeAccumulator += deltaTime;

        // 当累计时间达到 1s (1秒) 时，计算一次 FPS
        if (_timeAccumulator >= 1.0f)
        {
            _currentFps = _frameCount * 1.0f / _timeAccumulator;

            // 重置计数器和时间累加器
            _frameCount = 0;
            _timeAccumulator = 0f;
        }

        using BaseRenderer renderer = rendererProvider.GetRenderer(this);

        renderer.Clear(Color.FromHsv((int)double.Floor(_time / 6 * 360), 100, 100));
        _time += deltaTime;
        if (_time > 6)
            _time -= 6;

        renderer.Canvas.DrawText($"FPS: {_currentFps}", new(0, 12), SKTextAlign.Left, _font, _paint);
        renderer.Canvas.DrawText($"Δ: {deltaTime}", new(0, 24), SKTextAlign.Left, _font, _paint);

        base.OnRender(deltaTime);
    }
}