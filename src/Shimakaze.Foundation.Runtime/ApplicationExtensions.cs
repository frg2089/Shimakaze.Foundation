using Microsoft.Extensions.DependencyInjection;

using Shimakaze.Foundation.Runtime.Threading;

namespace Shimakaze.Foundation.Runtime;

public static class ApplicationExtensions
{
    extension<TApplication>(TApplication application)
        where TApplication : Application
    {
        public static TApplication Create(Action<IServiceCollection> action)
        {
            ServiceCollection services = new();
            services.AddSingleton<TApplication>();
            services.AddSingleton<Dispatcher>();
            action(services);
            var provider = services.BuildServiceProvider();
            return provider.GetRequiredService<TApplication>();
        }
    }
}
