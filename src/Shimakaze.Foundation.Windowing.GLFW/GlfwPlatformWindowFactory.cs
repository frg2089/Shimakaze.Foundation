using Silk.NET.Windowing;
using Silk.NET.Windowing.Glfw;

namespace Shimakaze.Foundation.Windowing.GLFW;

public sealed class GlfwPlatformWindowFactory(
    PlatformWindowManager windowManager,
    IWindowOptionsProvider windowOptionsProvider,
    IServiceProvider serviceProvider)
    : PlatformWindowFactory(windowManager, serviceProvider)
{
    protected override IWindow CreateWindow()
    {
        GlfwWindowing.RegisterPlatform();

        IWindow window = Window.Create(windowOptionsProvider.CreateOptions());

        if (OperatingSystem.IsWindows())
            Windows.Register(window);

        return window;
    }
}
