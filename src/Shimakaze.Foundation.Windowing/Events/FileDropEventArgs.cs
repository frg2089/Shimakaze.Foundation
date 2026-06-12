
using System.Collections.Immutable;

namespace Shimakaze.Foundation.Windowing.Events;

public sealed class FileDropEventArgs(string[] filePaths) : EventArgs
{
    public ImmutableArray<string> FilePaths { get; } = [.. filePaths];
}