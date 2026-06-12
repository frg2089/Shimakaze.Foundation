using Silk.NET.Input;
using Silk.NET.Input.Glfw;
using Silk.NET.Windowing;
using Silk.NET.Windowing.Glfw;

namespace Shimakaze.Foundation.Windowing.GLFW;

public sealed class GlfwPlatformWindowFactory(
    PlatformWindowManager windowManager,
    IWindowOptionsProvider windowOptionsProvider,
    IServiceProvider serviceProvider)
    : PlatformWindowFactory(windowManager, serviceProvider)
{
    protected override IInputContext CreateInputContext(IWindow window)
    {
        GlfwInput.RegisterPlatform();

        return window.CreateInput();
    }

    protected override IWindow CreateWindow()
    {
        GlfwWindowing.RegisterPlatform();

        IWindow window = Window.Create(windowOptionsProvider.CreateOptions());

        return window;
    }
}
