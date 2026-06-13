namespace Shimakaze.Foundation.Input.IME;

public class CompositionEventArgs(string text, int cursor) : EventArgs
{
    public int Cursor { get; } = cursor;
    public string Text { get; } = text;
}