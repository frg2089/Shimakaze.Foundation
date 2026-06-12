using Silk.NET.Vulkan;

namespace Shimakaze.Foundation.Windowing.Rendering.Vulkan;

internal sealed class SwapChainSupportDetails
{
    public SurfaceCapabilitiesKHR Capabilities { get; set; }
    public IReadOnlyList<SurfaceFormatKHR> Formats { get; set; } = [];
    public IReadOnlyList<PresentModeKHR> PresentModes { get; set; } = [];
}
