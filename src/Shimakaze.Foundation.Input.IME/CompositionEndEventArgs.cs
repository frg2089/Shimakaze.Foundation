namespace Shimakaze.Foundation.Input.IME;

public class CompositionEndEventArgs(string text) : EventArgs
{
    public string Text { get; } = text;
}