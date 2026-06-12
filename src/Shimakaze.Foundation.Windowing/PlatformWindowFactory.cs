using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Shimakaze.Foundation.Runtime;

using Silk.NET.Input;
using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing;

public abstract class PlatformWindowFactory(PlatformWindowManager windowManager, IServiceProvider serviceProvider) : IApplicationLifecycle
{
    bool IApplicationLifecycle.RequestShutdown => false;

    public virtual TPlatformWindow Create<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPlatformWindow>()
        where TPlatformWindow : PlatformWindow
    {
        var platformWindow = ActivatorUtilities.CreateInstance<TPlatformWindow>(serviceProvider);
        Patch(platformWindow);
        return platformWindow;
    }

    void IApplicationLifecycle.OnBeforeLoop()
    {
        foreach (var window in serviceProvider.GetServices<PlatformWindow>())
            Patch(window);
    }

    void IApplicationLifecycle.OnAfterLoop()
    {
    }

    void IApplicationLifecycle.OnLoop()
    {
    }

    protected virtual void Patch(PlatformWindow window)
    {
        var native = CreateWindow();
        if (OperatingSystem.IsWindows())
            Windows.Register(native);

        window.SetNative(native, CreateInputContext);
        windowManager.Register(window);
    }

    protected abstract IWindow CreateWindow();

    protected abstract IInputContext CreateInputContext(IWindow window);
}
