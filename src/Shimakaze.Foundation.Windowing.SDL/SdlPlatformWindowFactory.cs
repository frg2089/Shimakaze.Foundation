using Silk.NET.Windowing;
using Silk.NET.Windowing.Sdl;

namespace Shimakaze.Foundation.Windowing.SDL;

public sealed class SdlPlatformWindowFactory(
    PlatformWindowManager windowManager,
    IWindowOptionsProvider windowOptionsProvider,
    IServiceProvider serviceProvider)
    : PlatformWindowFactory(windowManager, serviceProvider)
{
    protected override IWindow CreateWindow()
    {
        SdlWindowing.RegisterPlatform();

        IWindow window = Window.Create(windowOptionsProvider.CreateOptions());

        return window;
    }
}
