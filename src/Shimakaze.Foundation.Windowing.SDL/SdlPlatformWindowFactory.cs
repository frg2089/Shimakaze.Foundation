using Silk.NET.Input;
using Silk.NET.Input.Sdl;
using Silk.NET.Windowing;
using Silk.NET.Windowing.Sdl;

namespace Shimakaze.Foundation.Windowing.SDL;

public sealed class SdlPlatformWindowFactory(
    PlatformWindowManager windowManager,
    IWindowOptionsProvider windowOptionsProvider,
    IServiceProvider serviceProvider)
    : PlatformWindowFactory(windowManager, serviceProvider)
{
    protected override IInputContext CreateInputContext(IWindow window)
    {
        SdlInput.RegisterPlatform();

        return window.CreateInput();
    }

    protected override IWindow CreateWindow()
    {
        SdlWindowing.RegisterPlatform();

        IWindow window = Window.Create(windowOptionsProvider.CreateOptions());

        return window;
    }
}
