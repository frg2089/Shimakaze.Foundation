using System.Diagnostics.CodeAnalysis;

using Microsoft.Extensions.DependencyInjection;

namespace Shimakaze.Foundation.Windowing.Rendering;

public static class PlatformWindowRendererProviderExtensions
{
    extension(IServiceCollection services)
    {
        public void AddPlatformWindowRendererProvider<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPlatformWindowRendererProvider>()
            where TPlatformWindowRendererProvider : PlatformWindowRendererProvider
        {
            services.AddSingleton<TPlatformWindowRendererProvider>();
            services.AddSingleton<PlatformWindowRendererProvider>(provider => provider.GetRequiredService<TPlatformWindowRendererProvider>());
            services.AddSingleton<IWindowOptionsProvider>(provider => provider.GetRequiredService<PlatformWindowRendererProvider>());
        }
    }
}