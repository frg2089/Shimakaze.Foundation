using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

using Microsoft.Win32;

using Silk.NET.Windowing;

using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Dwm;

namespace Shimakaze.Foundation.Windowing;

[SupportedOSPlatform("windows")]
internal static class Windows
{
    public static void Register(IWindow window)
    {
        if (!window.IsInitialized)
        {
            window.Load += () => Register(window);
            return;
        }

        if (window is not { Native.Win32.Hwnd: { } hWnd })
            return;

        var hwnd = (HWND)hWnd;

        if (OperatingSystem.IsWindowsVersionAtLeast(5, 1, 2600))
        {
            unsafe
            {
                Win32.SetWindowSubclass(
                    hwnd,
                    &WndProc,
                    1,
                    0);
            }
        }

        SetWindowTitlebar(hwnd, AppThemeIsDark());
    }

    private static bool AppThemeIsDark()
    {
        using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
        if (key is null)
            return false;

        if (key.GetValueKind("AppsUseLightTheme") is not RegistryValueKind.DWord)
            return false;

        var value = key.GetValue("AppsUseLightTheme");

        return value is 0;
    }

    private static void SetWindowTitlebar(HWND hwnd, bool isDark)
    {

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621))
        {
            var v = DWM_SYSTEMBACKDROP_TYPE.DWMSBT_AUTO;
            Win32.DwmSetWindowAttribute(
                hwnd,
                DWMWINDOWATTRIBUTE.DWMWA_SYSTEMBACKDROP_TYPE,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref v, 1)));
        }

        if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000))
        {
            int v = isDark ? 1 : 0;
            Win32.DwmSetWindowAttribute(
                hwnd,
                DWMWINDOWATTRIBUTE.DWMWA_USE_IMMERSIVE_DARK_MODE,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref v, 1)));
        }
        else if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18362))
        {
            int v = isDark ? 1 : 0;
            Win32.DwmSetWindowAttribute(
                hwnd,
                (DWMWINDOWATTRIBUTE)19,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref v, 1)));
        }
        else if (OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
        {
            int v = isDark ? 2 : 0;
            Win32.DwmSetWindowAttribute(
                hwnd,
                (DWMWINDOWATTRIBUTE)19,
                MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(ref v, 1)));
        }
    }

    [SupportedOSPlatform("windows5.1.2600")]
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static LRESULT WndProc(HWND hWnd, uint uMsg, WPARAM wParam, LPARAM lParam, nuint uIdSubclass, nuint dwRefData)
    {
        if (uMsg == Win32.WM_SETTINGCHANGE)
            SetWindowTitlebar(hWnd, AppThemeIsDark());

        return Win32.DefSubclassProc(hWnd, uMsg, wParam, lParam);
    }
}