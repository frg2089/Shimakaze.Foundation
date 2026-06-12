using Shimakaze.Foundation.Rendering;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing.Rendering.Vulkan;

public sealed class VulkanPlatformWindowRendererProvider : PlatformWindowRendererProvider
{
    protected override IRenderTarget Create(IWindow window) => new VulkanRenderTarget(window);

    public override WindowOptions CreateOptions() => WindowOptions.DefaultVulkan with
    {
        VSync = false
    };
}