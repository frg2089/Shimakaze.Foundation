using SkiaSharp;

namespace Shimakaze.Foundation.Rendering;

public interface IRenderTarget
{
    SKSurface Begin();

    void End();
}