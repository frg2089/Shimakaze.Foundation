using System.Drawing;
using System.Numerics;

namespace Shimakaze.Foundation.Rendering.Extensions;

public static class SizeFExtensions
{
    public static SizeF ToDrawingSize(this Vector2 vector)
        => new(vector.X, vector.Y);
    public static Vector2 ToVector2(this SizeF point)
        => new(point.Width, point.Height);
}