using Shimakaze.Foundation.Rendering;

using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Windowing.Rendering.OpenGL;

public sealed class OpenGLPlatformWindowRendererProvider : PlatformWindowRendererProvider
{
    protected override IRenderTarget Create(IWindow window) => new OpenGLRenderTarget(window);

    public override WindowOptions CreateOptions() => WindowOptions.Default with
    {
        VSync = false
    };
}