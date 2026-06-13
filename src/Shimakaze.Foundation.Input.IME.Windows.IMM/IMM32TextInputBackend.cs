using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

using Silk.NET.Windowing;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.Input.Ime;

namespace Shimakaze.Foundation.Input.IME.Windows.IMM;

[SupportedOSPlatform("windows5.1.2600")]
public unsafe class IMM32TextInputBackend : TextInputBackend
{
    private HWND _hWND;
    private GCHandle _hGC;
    private bool _disposedValue;

    public override bool IsEnabled
    {
        get
        {
            var himc = Win32.ImmGetContext(_hWND);
            try
            {
                return Win32.ImmGetOpenStatus(himc);
            }
            finally
            {
                Win32.ImmReleaseContext(_hWND, himc);
            }
        }

        set
        {
            var himc = Win32.ImmGetContext(_hWND);
            try
            {
                Win32.ImmSetOpenStatus(himc, value);
            }
            finally
            {
                Win32.ImmReleaseContext(_hWND, himc);
            }
        }
    }

    public override bool CanSetCandidateWindow => true;

    public override void Initialize(IWindow window)
    {
        if (window is not { Native.Win32: not null })
            throw new NotSupportedException("It's not Win32 Window!");

        _hWND = new(window.Native.Win32.Value.Hwnd);
        _hGC = GCHandle.Alloc(this);

        Win32.SetWindowSubclass(_hWND, &WndProc, 1, (nuint)GCHandle.ToIntPtr(_hGC));
    }

    public override void SetCandidateWindow(Point point)
    {
        HIMC himc = Win32.ImmGetContext(_hWND);
        try
        {
            CANDIDATEFORM cf = new()
            {
                dwStyle = Win32.CFS_CANDIDATEPOS,
                ptCurrentPos = point,
            };

            Win32.ImmSetCandidateWindow(himc, &cf);
        }
        finally
        {
            Win32.ImmReleaseContext(_hWND, himc);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static unsafe LRESULT WndProc(HWND hWnd, uint uMsg, WPARAM wParam, LPARAM lParam, nuint uIdSubclass, nuint dwRefData)
    {
        if (dwRefData is not 0)
        {
            var @this = GCHandle<IMM32TextInputBackend>.FromIntPtr((nint)dwRefData).Target;

            switch (uMsg)
            {
                case IMM32.WM_IME_STARTCOMPOSITION:
                    @this.OnHandleStartComposition();
                    break;

                case IMM32.WM_IME_COMPOSITION:
                    @this.OnHandleComposition(hWnd, lParam);
                    break;

                case IMM32.WM_IME_ENDCOMPOSITION:
                    @this.OnHandleEndComposition(hWnd);
                    break;
            }
        }

        return Win32.DefSubclassProc(hWnd, uMsg, wParam, lParam);
    }

    private void OnHandleStartComposition()
    {
        OnStartComposition();
    }

    private void OnHandleComposition(HWND hWnd, LPARAM lParam)
    {
        HIMC himc = Win32.ImmGetContext(hWnd);

        if (himc.IsNull)
            return;

        try
        {
            if (!((IME_COMPOSITION_STRING)lParam.Value).HasFlag(IME_COMPOSITION_STRING.GCS_COMPSTR))
                return;

            int len = Win32.ImmGetCompositionString(
                himc,
                IME_COMPOSITION_STRING.GCS_COMPSTR,
                null,
                0);

            if (len <= 0)
                return;

            var cursor = Win32.ImmGetCompositionString(
                himc,
                IME_COMPOSITION_STRING.GCS_CURSORPOS,
                null,
                0);

            byte* buffer = stackalloc byte[len];

            _ = Win32.ImmGetCompositionString(
                himc,
                IME_COMPOSITION_STRING.GCS_COMPSTR,
                buffer,
                (uint)len);

            OnComposition(Encoding.Unicode.GetString(buffer, len), cursor);
        }
        finally
        {
            Win32.ImmReleaseContext(hWnd, himc);
        }
    }

    private void OnHandleEndComposition(HWND hWnd)
    {
        HIMC himc = Win32.ImmGetContext(hWnd);
        if (himc.IsNull)
            return;

        try
        {
            int len = Win32.ImmGetCompositionString(
                himc,
                IME_COMPOSITION_STRING.GCS_RESULTSTR,
                null,
                0);

            if (len <= 0)
                return;

            byte* buffer = stackalloc byte[len];

            _ = Win32.ImmGetCompositionString(
                  himc,
                  IME_COMPOSITION_STRING.GCS_RESULTSTR,
                  buffer,
                  (uint)len);

            string text = Encoding.Unicode.GetString(buffer, len);

            OnEndComposition(text);
        }
        finally
        {
            Win32.ImmReleaseContext(hWnd, himc);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (_disposedValue)
            return;

        if (disposing)
            _hGC.Free();

        _disposedValue = true;
        base.Dispose(disposing);
    }
}