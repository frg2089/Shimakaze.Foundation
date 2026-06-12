using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

using Shimakaze.Foundation.Runtime;

namespace Shimakaze.Foundation.Windowing;

public static class PlatformWindowFactoryExtensions
{
    extension(IServiceCollection services)
    {
        public void AddPlatformWindowFactory<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPlatformWindowFactory>()
            where TPlatformWindowFactory : PlatformWindowFactory
        {
            services.AddApplicationLifecycle<PlatformWindowManager>();
            services.AddApplicationLifecycle<TPlatformWindowFactory>();

            services.AddSingleton<PlatformWindowFactory>(provider => provider.GetRequiredService<TPlatformWindowFactory>());
        }
    }
}