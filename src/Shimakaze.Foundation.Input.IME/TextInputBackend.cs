using System.Drawing;

using Shimakaze.Foundation.Windowing;

using Silk.NET.Input;
using Silk.NET.Windowing;

namespace Shimakaze.Foundation.Input.IME;

public abstract class TextInputBackend : IDisposable
{
    private bool _disposedValue;

    /// <summary>
    /// 输入法启用状态
    /// </summary>
    public virtual bool IsEnabled { get; set; }
    public virtual bool IsComposition { get; protected set; }

    public int CompositionTextCursor { get; protected set; }

    public virtual string CompositionText
    {
        get => field ?? string.Empty;
        protected set;
    }

    public virtual bool CanSetCandidateWindow => false;

    public event UIEventHandler<TextInputBackend>? StartComposition;
    public event UIEventHandler<TextInputBackend, CompositionEventArgs>? Composition;
    public event UIEventHandler<TextInputBackend, CompositionEndEventArgs>? EndComposition;
    public event UIEventHandler<TextInputBackend>? CancelComposition;

    /// <summary>
    /// 初始化
    /// </summary>
    /// <param name="window"></param>
    public abstract void Initialize(PlatformWindow window);

    /// <summary>
    /// 输入框位置（候选框显示在其下方）
    /// </summary>
    /// <param name="point"></param>
    public virtual void SetCandidateWindow(Point point) => throw new NotSupportedException();

    protected virtual void OnStartComposition()
    {
        IsComposition = true;
        CompositionText = string.Empty;
        CompositionTextCursor = 0;
        StartComposition?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void OnComposition(string text, int cursor)
    {
        IsComposition = true;
        CompositionText = text;
        CompositionTextCursor = cursor;
        Composition?.Invoke(this, new(text, cursor));
    }

    protected virtual void OnEndComposition(string text)
    {
        IsComposition = false;
        CompositionText = string.Empty;
        CompositionTextCursor = 0;
        EndComposition?.Invoke(this, new(text));
    }

    protected virtual void OnCancelComposition()
    {
        IsComposition = false;
        CompositionText = string.Empty;
        CompositionTextCursor = 0;
        CancelComposition?.Invoke(this, EventArgs.Empty);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
        {
            // TODO: 释放托管状态(托管对象)
        }

        _disposedValue = true;
    }

    // ~TextInputBackend()
    // {
    //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}