using Silk.NET.Input;

namespace Shimakaze.Foundation.Input.Cursors;

internal sealed class StandardCursor(Silk.NET.Input.StandardCursor? standardCursor) : Cursor()
{
    internal override Task Apply(ICursor cursor, CancellationToken cancellationToken)
    {
        if (standardCursor.HasValue)
        {
            if (cursor.IsSupported(CursorMode.Normal))
            {
                cursor.CursorMode = CursorMode.Normal;
                cursor.Type = CursorType.Standard;
                if (cursor.IsSupported(standardCursor.Value))
                    cursor.StandardCursor = standardCursor.Value;
            }
        }
        else
        {
            if (cursor.IsSupported(CursorMode.Hidden))
                cursor.CursorMode = CursorMode.Hidden;
        }
        return Task.CompletedTask;
    }
}