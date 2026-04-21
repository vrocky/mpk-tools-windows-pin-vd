using System.Runtime.InteropServices;

namespace WindowPin;

/// <summary>
/// Registers and manages a single system-wide hotkey via Win32
/// RegisterHotKey / UnregisterHotKey.
/// </summary>
internal sealed class GlobalHotkey : IDisposable
{
    // ── Win32 ─────────────────────────────────────────────────────────────────
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    // ── Modifier flags ────────────────────────────────────────────────────────
    public const uint MOD_ALT     = 0x0001;
    public const uint MOD_CONTROL = 0x0002;
    public const uint MOD_SHIFT   = 0x0004;
    public const uint MOD_WIN     = 0x0008;
    /// <summary>Prevents auto-repeat while the key is held.</summary>
    public const uint MOD_NOREPEAT = 0x4000;

    // ── WM_HOTKEY message ─────────────────────────────────────────────────────
    private const int WM_HOTKEY = 0x0312;

    private readonly IntPtr _hwnd;
    private readonly int    _id;
    private bool            _disposed;

    /// <summary>Raised on the UI thread when the hotkey is pressed.</summary>
    public event EventHandler? HotkeyPressed;

    /// <param name="hwnd">Window handle that will receive WM_HOTKEY.</param>
    /// <param name="id">Application-unique hotkey identifier (1–0xBFFF).</param>
    /// <param name="modifiers">Combination of MOD_* constants.</param>
    /// <param name="vk">Virtual-key code (e.g. 0xC0 for backtick on US layout).</param>
    public GlobalHotkey(IntPtr hwnd, int id, uint modifiers, uint vk)
    {
        _hwnd = hwnd;
        _id   = id;

        if (!RegisterHotKey(hwnd, id, modifiers | MOD_NOREPEAT, vk))
            throw new InvalidOperationException(
                $"RegisterHotKey failed (id={id}, error={Marshal.GetLastWin32Error()}).");
    }

    /// <summary>
    /// Call this from the owning form's WndProc with every message so the
    /// hotkey can fire its event.
    /// </summary>
    public void ProcessMessage(ref Message m)
    {
        if (!_disposed && m.Msg == WM_HOTKEY && m.WParam.ToInt32() == _id)
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        UnregisterHotKey(_hwnd, _id);
    }
}
