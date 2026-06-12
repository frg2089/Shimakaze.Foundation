namespace Shimakaze.Foundation.Rendering;

public sealed class BaseRenderer(IRenderTarget surfaceProvider) : Renderer(surfaceProvider.Begin())
{
    public override void Dispose()
    {
        Canvas.Flush();
        Surface.Flush();
        surfaceProvider.End();
    }
}