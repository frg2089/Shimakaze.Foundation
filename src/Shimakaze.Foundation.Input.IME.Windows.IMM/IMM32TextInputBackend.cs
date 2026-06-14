using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Text;

using Shimakaze.Foundation.Windowing;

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
                return !himc.IsNull;
            }
            finally
            {
                Win32.ImmReleaseContext(_hWND, himc);
            }
        }
        set
        {
            if (!value)
            {
                var himc = Win32.ImmGetContext(_hWND);
                Win32.ImmAssociateContext(_hWND, HIMC.Null);
                Win32.ImmDestroyContext(himc);
            }
            else
            {
                var himc = Win32.ImmCreateContext();
                Win32.ImmAssociateContext(_hWND, himc);
                Win32.ImmReleaseContext(_hWND, himc);
            }
        }
    }

    public override bool CanSetCandidateWindow => true;

    public override void Initialize(PlatformWindow window)
    {
        var native = window.DangerousGetNative();
        if (native is not { Native.Win32: not null })
            throw new NotSupportedException("It's not Win32 Window!");

        _hWND = new(native.Native.Win32.Value.Hwnd);
        _hGC = GCHandle.Alloc(this);

        if (!Win32.SetWindowSubclass(_hWND, &WndProc, 1, (nuint)GCHandle.ToIntPtr(_hGC)))
            throw new Win32Exception();
        IsEnabled = false;
    }

    public override void SetCandidateWindow(Point point)
    {
        var himc = Win32.ImmGetContext(_hWND);
        try
        {
            COMPOSITIONFORM composition = new()
            {
                dwStyle = Win32.CFS_POINT,
                ptCurrentPos = point
            };
            Win32.ImmSetCompositionWindow(himc, &composition);
        }
        finally
        {
            Win32.ImmReleaseContext(_hWND, himc);
        }
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static LRESULT WndProc(HWND hWnd, uint uMsg, WPARAM wParam, LPARAM lParam, nuint uIdSubclass, nuint dwRefData)
    {
        if (dwRefData is not 0)
        {
            var @this = GCHandle<IMM32TextInputBackend>.FromIntPtr((nint)dwRefData).Target;

            switch (uMsg)
            {
                case IMM32.WM_IME_SETCONTEXT:
                    if (wParam.Value is not 0 && @this.IsEnabled)
                    {
                        uint lParam64 = (uint)lParam.Value;
                        lParam64 &= ~Win32.ISC_SHOWUICOMPOSITIONWINDOW;
                        lParam = (int)lParam64;
                    }
                    break;

                case IMM32.WM_IME_NOTIFY when wParam.Value is IMM32.IMN_CLOSECANDIDATE:
                    @this.OnCancelComposition();
                    break;

                case IMM32.WM_IME_STARTCOMPOSITION:
                    @this.OnStartComposition();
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

            if (len is 0)
            {
                OnHandleEndComposition(hWnd);
                return;
            }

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

        IsEnabled = false;

        if (disposing)
            _hGC.Free();

        _disposedValue = true;
        base.Dispose(disposing);
    }
}