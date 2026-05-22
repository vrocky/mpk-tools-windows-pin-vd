# WindowPin v1 Architecture

## Project Structure

```
src/
├── Program.cs                      Entry point & initialization
├── UI/
│   └── TrayApp.cs                 System tray UI & message pump
├── Services/
│   ├── AppLogger.cs               Logging service
│   ├── GlobalHotkey.cs            Hotkey registration service
│   └── VirtualDesktopPinHelper.cs Virtual desktop pinning service
└── Interop/
    └── ComInterfaces.cs           Windows COM interface definitions
```

## Namespace Organization

| Namespace | Purpose | Classes |
|-----------|---------|---------|
| `WindowPin` | Root namespace | Program |
| `WindowPin.UI` | User interface layer | TrayApp |
| `WindowPin.Services` | Business logic & OS services | AppLogger, GlobalHotkey, VirtualDesktopPinHelper |
| `WindowPin.Interop` | Windows interop & COM | Ole32, IServiceProvider, IApplicationViewCollection, IVirtualDesktopPinnedApps |

## Component Responsibilities

### Program (Entry Point)
- **Responsibility:** Application initialization and lifecycle
- **Duties:**
  - Single-instance guard via mutex
  - Unhandled exception handler setup
  - Logger initialization
  - Main form launch
- **Dependencies:** AppLogger, TrayApp

### TrayApp (UI Layer)
- **Responsibility:** System tray presence and user interaction
- **Duties:**
  - Invisible message-pump form
  - Tray icon management (pinned/unpinned states)
  - Hotkey message processing (WndProc)
  - Context menu handling
  - Pin/unpin toggle orchestration
  - Balloon notifications
  - Icon generation (pinned & unpinned)
- **Dependencies:** AppLogger, GlobalHotkey, VirtualDesktopPinHelper
- **Win32 APIs Used:**
  - GetForegroundWindow() - Get active window
  - GetWindowText() - Window title retrieval
  - RegisterHotKey/UnregisterHotKey - (via GlobalHotkey)
  - NotifyIcon - System tray

### AppLogger (Service)
- **Responsibility:** Application-wide logging
- **Duties:**
  - Thread-safe file logging
  - Log rotation when size limit exceeded
  - Public API: Info(), Warn(), Error()
  - Log file viewer integration
- **Storage:** `%LOCALAPPDATA%\WindowPin\windowpin.log`
- **Thread Safety:** Lock-based synchronization
- **Lifecycle:** IDisposable pattern with graceful shutdown logging

### GlobalHotkey (Service)
- **Responsibility:** System-wide hotkey registration
- **Duties:**
  - RegisterHotKey/UnregisterHotKey calls
  - WM_HOTKEY message processing
  - Event firing (HotkeyPressed)
- **Supported Modifiers:**
  - MOD_ALT (0x0001)
  - MOD_CONTROL (0x0002)
  - MOD_SHIFT (0x0004)
  - MOD_WIN (0x0008)
  - MOD_NOREPEAT (0x4000)
- **Virtual Key Codes:** 0xC0 for backtick (VK_OEM_3)

### VirtualDesktopPinHelper (Service)
- **Responsibility:** Virtual desktop pinning via COM
- **Duties:**
  - COM object acquisition (ImmersiveShell)
  - Window to IApplicationView conversion
  - Pin/unpin state queries and operations
  - Error handling with HRESULT codes
- **Public API:**
  - IsWindowPinned(IntPtr hwnd) → bool
  - PinWindow(IntPtr hwnd) → void
  - UnpinWindow(IntPtr hwnd) → void
  - TogglePinWindow(IntPtr hwnd) → bool (returns new state)
- **Dependencies:** Windows COM (undocumented API)

### ComInterfaces (Interop Layer)
- **Responsibility:** COM interface definitions
- **Interfaces:**
  - `IServiceProvider` - GUID: 6D5140C1-7436-11CE-8034-00AA006009FA
  - `IApplicationViewCollection` - GUID: 1841C6D7-4F9D-42C0-AF41-8747538F10E5
  - `IVirtualDesktopPinnedApps` - GUID: 4CE81583-1E4C-4632-A621-07A53543148F
- **Support Classes:**
  - `Ole32` - CoCreateInstance wrapper

## Data Flow

### Pin/Unpin Action
```
User Action (Hotkey/Click)
    ↓
TrayApp.TogglePinForeground()
    ↓
GetForegroundWindow() [Win32]
    ↓
VirtualDesktopPinHelper.TogglePinWindow(hwnd)
    ├→ GetViewForHwnd()
    ├→ IsViewPinned()
    ├→ PinView() OR UnpinView()
    └→ IsViewPinned() [verify]
    ↓
Update Tray Icon & Tooltip
    ↓
Show Balloon Notification
    ↓
Log Operation (AppLogger)
```

### Application Startup
```
Program.Main()
    ↓
Single Instance Check (Mutex)
    ↓
Logger Initialization
    ├→ Create log directory
    ├→ Check/rotate log file
    └→ Open FileStream
    ↓
Exception Handler Registration
    ↓
TrayApp Creation
    ├→ VirtualDesktopPinHelper init (COM)
    ├→ Tray icon creation
    └→ GlobalHotkey registration
    ↓
Application.Run() [Message Loop]
```

### Application Shutdown
```
User clicks Exit OR Exception occurs
    ↓
TrayApp.OnFormClosing()
    ├→ GlobalHotkey.Dispose()
    ├→ NotifyIcon.Dispose()
    ├→ Icons.Dispose()
    └→ AppLogger.Dispose()
    ↓
Application terminates
```

## Design Patterns

### Singleton Pattern
- **AppLogger:** Single instance per application lifetime
- **VirtualDesktopPinHelper:** Single instance per TrayApp
- **GlobalHotkey:** Single instance per TrayApp

### IDisposable Pattern
- **AppLogger:** Manual resource cleanup (lock-based)
- **GlobalHotkey:** Unregisters hotkey on disposal
- **TrayApp:** Disposes all child resources

### Service Locator (Implicit)
- Services passed via constructor injection
- TrayApp coordinates dependencies

## Error Handling Strategy

| Scenario | Handler | User Feedback |
|----------|---------|---------------|
| Duplicate instance | Mutex guard | Dialog notification |
| Unhandled UI exception | Application.ThreadException | Error dialog + log |
| Hotkey registration fail | Try/catch | Warning dialog (degrades gracefully) |
| Virtual Desktop COM fail | Constructor exception | Logged and re-thrown |
| Window title retrieval fail | Try/catch | Logged, continues with empty title |
| Toggle pin fail | Try/catch | Error dialog + log |

## Thread Safety

- **AppLogger:** Lock-based synchronization (_lock object)
- **GlobalHotkey:** UI thread only (via WM_HOTKEY message)
- **VirtualDesktopPinHelper:** COM object - UI thread recommended
- **TrayApp:** UI thread only (Windows Forms form)

## Dependencies

### External
- **.NET 8.0 Windows Forms** - UI framework
- **System.Runtime.InteropServices** - Win32 P/Invoke
- **Windows 10 1809+ / Windows 11** - Virtual Desktop APIs

### Internal
- Zero NuGet dependencies (pure .NET)

## Limitations & Constraints

1. **Virtual Desktop Support:** Windows 10 (1809+) and Windows 11 only
2. **Undocumented APIs:** Uses internal Windows COM interfaces (subject to change)
3. **Hotkey Uniqueness:** Only one global hotkey per application
4. **Single Instance:** Mutex prevents multiple instances
5. **Admin Privileges:** Not required for normal operation
6. **Window Filtering:** Works with all window types (no special cases)
