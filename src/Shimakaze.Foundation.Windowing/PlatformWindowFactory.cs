using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public abstract class PlatformWindowFactory(PlatformWindowManager windowManager, IWindowOptionsProvider windowOptionsProvider, IServiceProvider serviceProvider)
{
    public virtual TPlatformWindow Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPlatformWindow>()
        where TPlatformWindow : PlatformWindow
    {
        var platformWindow = ActivatorUtilities.CreateInstance<TPlatformWindow>(serviceProvider);
        windowManager.Register(platformWindow, CreateWindow(windowOptionsProvider.CreateOptions()));
        return platformWindow;
    }

    protected abstract IWindow CreateWindow(WindowOptions options);
}
