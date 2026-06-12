using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

namespace Shimakaze.Foundation.Runtime;

public static class ApplicationLifecycleExtensions
{
    extension(IServiceCollection services)
    {
        public void AddApplicationLifecycle<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TApplicationLifecycle>()
            where TApplicationLifecycle : class, IApplicationLifecycle
        {
            services.AddSingleton<TApplicationLifecycle>();
            services.AddSingleton<IApplicationLifecycle>(provider => provider.GetRequiredService<TApplicationLifecycle>());
        }
    }
}