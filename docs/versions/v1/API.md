# WindowPin v1 Public API Reference

## Services Namespace

### AppLogger

Thread-safe file logger with automatic rotation.

```csharp
namespace WindowPin.Services;

public sealed class AppLogger : IDisposable
{
    public AppLogger();
    
    public static string LogPath { get; }
    
    public void Info(string message);
    public void Warn(string message);
    public void Error(string message);
    public void Error(string message, Exception ex);
    
    public static void OpenLogFile();
    public void Dispose();
}
```

#### Properties
- **LogPath:** `%LOCALAPPDATA%\WindowPin\windowpin.log`

#### Methods

##### Info(string message)
Logs an informational message.
```csharp
log.Info("Application started");
```

##### Warn(string message)
Logs a warning message.
```csharp
log.Warn("Could not register hotkey");
```

##### Error(string message)
Logs an error message.
```csharp
log.Error("Failed to toggle pin");
```

##### Error(string message, Exception ex)
Logs an error with exception details.
```csharp
try { /* ... */ }
catch (Exception ex)
{
    log.Error("Operation failed", ex);
}
```

##### OpenLogFile()
Opens the current log file in the default text editor.
```csharp
AppLogger.OpenLogFile();
```

---

### GlobalHotkey

Registers and manages system-wide hotkeys.

```csharp
namespace WindowPin.Services;

public sealed class GlobalHotkey : IDisposable
{
    public GlobalHotkey(IntPtr hwnd, int id, uint modifiers, uint vk);
    
    public const uint MOD_ALT;        // 0x0001
    public const uint MOD_CONTROL;    // 0x0002
    public const uint MOD_SHIFT;      // 0x0004
    public const uint MOD_WIN;        // 0x0008
    public const uint MOD_NOREPEAT;   // 0x4000
    
    public event EventHandler? HotkeyPressed;
    
    public void ProcessMessage(ref Message m);
    public void Dispose();
}
```

#### Constructor Parameters
- **hwnd:** Window handle that receives WM_HOTKEY messages
- **id:** Unique hotkey identifier (1–0xBFFF)
- **modifiers:** Combination of MOD_* constants
- **vk:** Virtual key code (e.g., 0xC0 for backtick)

#### Events
- **HotkeyPressed:** Raised on UI thread when hotkey is pressed

#### Methods

##### ProcessMessage(ref Message m)
Call from Form.WndProc() to process hotkey messages.
```csharp
protected override void WndProc(ref Message m)
{
    _hotkey?.ProcessMessage(ref m);
    base.WndProc(ref m);
}
```

#### Example Usage
```csharp
// Register Ctrl+` hotkey
var hotkey = new GlobalHotkey(
    hwnd: this.Handle,
    id: 1,
    modifiers: GlobalHotkey.MOD_CONTROL,
    vk: 0xC0);

hotkey.HotkeyPressed += (_, _) => Console.WriteLine("Hotkey pressed!");
```

---

### VirtualDesktopPinHelper

Pins/unpins windows to all virtual desktops via Windows COM interfaces.

```csharp
namespace WindowPin.Services;

public sealed class VirtualDesktopPinHelper
{
    public VirtualDesktopPinHelper(AppLogger? log = null);
    
    public bool IsWindowPinned(IntPtr hwnd);
    public void PinWindow(IntPtr hwnd);
    public void UnpinWindow(IntPtr hwnd);
    public bool TogglePinWindow(IntPtr hwnd);
}
```

#### Constructor Parameters
- **log:** Optional AppLogger instance for diagnostic logging

#### Methods

##### IsWindowPinned(IntPtr hwnd) → bool
Checks if a window is pinned to all virtual desktops.

```csharp
bool isPinned = helper.IsWindowPinned(foregroundWindow);
if (isPinned)
{
    Console.WriteLine("Window is pinned");
}
```

**Returns:** `true` if window is pinned; `false` otherwise

**Exceptions:** None (fails silently, returns false)

##### PinWindow(IntPtr hwnd)
Pins a window to all virtual desktops.

```csharp
helper.PinWindow(foregroundWindow);
```

**Exceptions:** None

##### UnpinWindow(IntPtr hwnd)
Unpins a window from all virtual desktops.

```csharp
helper.UnpinWindow(foregroundWindow);
```

**Exceptions:** None

##### TogglePinWindow(IntPtr hwnd) → bool
Toggles the pin state of a window.

```csharp
bool nowPinned = helper.TogglePinWindow(foregroundWindow);
if (nowPinned)
{
    Console.WriteLine("Window is now pinned");
}
else
{
    Console.WriteLine("Window is now unpinned");
}
```

**Returns:** New pin state (`true` = pinned, `false` = unpinned)

**Exceptions:** 
- `InvalidOperationException` - COM object creation failed (unsupported OS version)

#### Example Usage
```csharp
try
{
    var helper = new VirtualDesktopPinHelper(logger);
    bool isPinned = helper.TogglePinWindow(hwnd);
}
catch (InvalidOperationException ex)
{
    logger.Error("Virtual Desktop support unavailable", ex);
}
```

---

## Interop Namespace

### COM Interfaces

These interfaces are used internally by `VirtualDesktopPinHelper`. They are part of Windows' undocumented Virtual Desktop API.

```csharp
namespace WindowPin.Interop;

[ComImport]
[Guid("6D5140C1-7436-11CE-8034-00AA006009FA")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IServiceProvider
{
    [return: MarshalAs(UnmanagedType.Interface)]
    object QueryService(ref Guid guidService, ref Guid riid);
}

[ComImport]
[Guid("1841C6D7-4F9D-42C0-AF41-8747538F10E5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IApplicationViewCollection
{
    [PreserveSig] int GetViews([MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewsByZOrder([MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewsByAppUserModelId(
        [MarshalAs(UnmanagedType.LPWStr)] string id,
        [MarshalAs(UnmanagedType.IUnknown)] out object views);
    [PreserveSig] int GetViewForHwnd(
        IntPtr hwnd,
        [MarshalAs(UnmanagedType.IUnknown)] out object view);
}

[ComImport]
[Guid("4CE81583-1E4C-4632-A621-07A53543148F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IVirtualDesktopPinnedApps
{
    [PreserveSig] int IsAppIdPinned(
        [MarshalAs(UnmanagedType.LPWStr)] string appId,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    [PreserveSig] int PinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    [PreserveSig] int UnpinAppID([MarshalAs(UnmanagedType.LPWStr)] string appId);
    [PreserveSig] int IsViewPinned(
        [MarshalAs(UnmanagedType.IUnknown)] object view,
        [MarshalAs(UnmanagedType.Bool)] out bool isPinned);
    [PreserveSig] int PinView([MarshalAs(UnmanagedType.IUnknown)] object view);
    [PreserveSig] int UnpinView([MarshalAs(UnmanagedType.IUnknown)] object view);
}
```

**Note:** These are internal interfaces and subject to change in future Windows versions.

---

## Usage Examples

### Complete Initialization Example

```csharp
// Create logger
using var log = new AppLogger();
log.Info("Application starting");

try
{
    // Create virtual desktop helper
    var helper = new VirtualDesktopPinHelper(log);
    
    // Register hotkey
    var hotkey = new GlobalHotkey(
        hwnd: this.Handle,
        id: 1,
        modifiers: GlobalHotkey.MOD_CONTROL,
        vk: 0xC0);
    
    hotkey.HotkeyPressed += (_, _) =>
    {
        IntPtr foreground = GetForegroundWindow();
        bool nowPinned = helper.TogglePinWindow(foreground);
        log.Info($"Window toggle: {(nowPinned ? "pinned" : "unpinned")}");
    };
}
catch (Exception ex)
{
    log.Error("Initialization failed", ex);
}
```

### Error Handling Example

```csharp
public void SafeTogglePin(IntPtr hwnd)
{
    try
    {
        bool nowPinned = _helper.TogglePinWindow(hwnd);
        _log.Info($"Successfully toggled pin state to {nowPinned}");
    }
    catch (InvalidOperationException ex)
    {
        _log.Error("Virtual Desktop support unavailable", ex);
        MessageBox.Show(
            "Your Windows version doesn't support virtual desktop pinning.",
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
```

### Logging Example

```csharp
using var logger = new AppLogger();

// Log different severity levels
logger.Info("Application started successfully");
logger.Warn("Hotkey registration failed, continuing with menu only");

try
{
    // Some operation
}
catch (Exception ex)
{
    logger.Error("Critical operation failed", ex);
    // Log will show: ERROR → <ExceptionType>: <Message>
}

// Users can access logs
AppLogger.OpenLogFile(); // Opens in default text editor
```

---

## Return Codes & Error Handling

### VirtualDesktopPinHelper HRESULT Values

The helper returns success/failure through:
- **Return bool:** `true` = operation succeeded, `false` = operation failed
- **Exceptions:** `InvalidOperationException` on COM initialization failure

Internal HRESULT codes (logged for debugging):
- **0x00000000:** Success (S_OK)
- **0x80004001:** Not implemented (E_NOTIMPL)
- **0x80070006:** Invalid handle (E_INVALIDARG)

---

## Thread Safety

| Component | Thread Safe | Notes |
|-----------|------------|-------|
| AppLogger | Yes | Lock-based synchronization |
| GlobalHotkey | No | UI thread only |
| VirtualDesktopPinHelper | No | COM objects require UI thread |

Always call these services from the UI thread or synchronize appropriately.

---

## Constants & Configuration

```csharp
// AppLogger
const long MaxFileSizeBytes = 1 * 1024 * 1024; // 1 MB before rotation

// GlobalHotkey modifier keys
const uint MOD_ALT     = 0x0001;
const uint MOD_CONTROL = 0x0002;
const uint MOD_SHIFT   = 0x0004;
const uint MOD_WIN     = 0x0008;
const uint MOD_NOREPEAT= 0x4000; // Prevents auto-repeat
```

---

## Version Information

- **API Version:** 1.0
- **.NET Target:** net8.0-windows
- **Windows Minimum:** Windows 10 1809+
- **Last Updated:** v1 Release
