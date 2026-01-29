using System;
using System.Runtime.InteropServices;
using System.Windows.Input;
using System.Windows.Interop;

namespace StandardNotesAI.WPF.Services;

public class GlobalHotkeyService : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private const int HOTKEY_ID = 9000;

    // Modifiers: Alt = 0x0001, Ctrl = 0x0002, Shift = 0x0004, Win = 0x0008
    private const uint MOD_ALT = 0x0001;
    private const uint VK_N = 0x4E; 

    private IntPtr _windowHandle;
    private HwndSource? _source;
    private Action? _onHotkeyPressed;

    public void Register(IntPtr windowHandle, Action onHotkeyPressed)
    {
        _windowHandle = windowHandle;
        _onHotkeyPressed = onHotkeyPressed;
        _source = HwndSource.FromHwnd(_windowHandle);
        _source?.AddHook(HwndHook);

        // Register Alt+N
        RegisterHotKey(_windowHandle, HOTKEY_ID, MOD_ALT, VK_N);
    }

    private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        const int WM_HOTKEY = 0x0312;
        if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
        {
            _onHotkeyPressed?.Invoke();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        UnregisterHotKey(_windowHandle, HOTKEY_ID);
        _source?.RemoveHook(HwndHook);
    }
}
