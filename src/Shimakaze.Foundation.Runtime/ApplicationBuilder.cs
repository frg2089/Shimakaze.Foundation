using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Shimakaze.Foundation.Runtime.Threading;

namespace Shimakaze.Foundation.Runtime;

public class ApplicationBuilder
{
    public IServiceCollection Services { get; }

    internal ApplicationBuilder()
    {
        Services = new ServiceCollection();
        Services.AddSingleton<Dispatcher>();
        AddApplication();
    }

    protected virtual void AddApplication()
    {
        Services.AddSingleton<Application>();
    }

    public static ApplicationBuilder Create()
        => new();

    public static ApplicationBuilder<T> Create<T>()
        where T : Application
        => new();

    public virtual Application Build()
    {
        var provider = Services.BuildServiceProvider();
        return provider.GetRequiredService<Application>();
    }
}

public sealed class ApplicationBuilder<TApplication> : ApplicationBuilder
    where TApplication : Application
{
    protected override void AddApplication()
    {
        Services.AddSingleton<TApplication>();
        Services.TryAddSingleton<Application>(provider => provider.GetRequiredService<TApplication>());
    }

    public override TApplication Build()
    {
        var provider = Services.BuildServiceProvider();
        return provider.GetRequiredService<TApplication>();
    }
}