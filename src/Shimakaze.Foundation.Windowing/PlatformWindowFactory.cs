using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Shimakaze.Foundation.Runtime;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public abstract class PlatformWindowFactory(PlatformWindowManager windowManager, IServiceProvider serviceProvider) : IApplicationLifecycle
{
    bool IApplicationLifecycle.RequestShutdown => false;

    public virtual TPlatformWindow Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPlatformWindow>()
        where TPlatformWindow : PlatformWindow
    {
        var platformWindow = ActivatorUtilities.CreateInstance<TPlatformWindow>(serviceProvider);
        windowManager.Register(platformWindow, CreateWindow());
        return platformWindow;
    }

    void IApplicationLifecycle.OnBeforeLoop()
    {
        foreach (var window in serviceProvider.GetServices<PlatformWindow>())
            windowManager.Register(window, CreateWindow());
    }

    void IApplicationLifecycle.OnAfterLoop()
    {
    }

    void IApplicationLifecycle.OnLoop()
    {
    }

    protected abstract IWindow CreateWindow();
}
