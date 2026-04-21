# WindowPin - Virtual Desktop Window Pinning

.NET 8 Windows Forms application that pins/unpins windows to all virtual desktops on Windows 10/11.

## Features

- 📌 Pin/unpin active window to all virtual desktops via **Ctrl+`** hotkey or tray icon
- 🎯 System tray app with context menu
- 📝 Comprehensive logging to `%LOCALAPPDATA%\WindowPin\windowpin.log`
- 🔔 Balloon tip notifications showing window title when pinning/unpinning
- 🎨 Dynamic tray icon (blue when pinned, grey when unpinned)
- 🛡️ Single-instance guard (prevents multiple copies running)

## Requirements

- Windows 10 (build 17763+) or Windows 11
- .NET 8 Runtime

## Building

```powershell
dotnet build -c Release
```

Output: `bin\Release\net8.0-windows\WindowPin.exe`

## Usage

### Running
```powershell
.\bin\Release\net8.0-windows\WindowPin.exe
```

Or double-click the EXE. The app runs in the system tray (no window).

### Pinning Windows

1. **Ctrl+`** (backtick) - Toggle pin on active window
2. **Double-click tray icon** - Toggle pin on active window
3. **Right-click tray icon** → "Pin / Unpin active window"
4. **Right-click tray icon** → "Open Log File" - View detailed logs
5. **Right-click tray icon** → "Exit" - Close the app

### What "Pinning" Does

When a window is pinned, it appears on **ALL virtual desktops**. When unpinned, it only appears on its original desktop.

## Logging

All events are logged to:
```
C:\Users\<YourName>\AppData\Local\WindowPin\windowpin.log
```

Logs include:
- Startup/shutdown events
- OS and .NET version
- COM interface initialization status
- Hotkey registration success/failure
- Every pin/unpin operation with window title + HWND
- All errors with full exception details

Log rotation: 1 MB max, old log saved as `windowpin.old.log`

## Files

| File | Purpose |
|------|---------|
| `WindowPin.csproj` | .NET 8 WinForms project |
| `Program.cs` | Entry point, single-instance guard, exception handler |
| `TrayApp.cs` | System tray UI, hotkey handling, menu |
| `VirtualDesktopPinHelper.cs` | Windows COM interface wrapper for Virtual Desktop APIs |
| `GlobalHotkey.cs` | Win32 hotkey registration wrapper |
| `AppLogger.cs` | Thread-safe file logger |
| `app.manifest` | Windows app manifest (UAC, DPI, compatibility) |

## Known Issues

- **Hotkey conflict**: If another app (like the AHK script) already registered **Ctrl+`**, the hotkey won't work but the tray icon/menu still function perfectly.
- **Windows Insider builds**: Very new Insider/Canary builds may have different COM GUIDs. Tested on stable Windows 10/11 builds.

## Replacing the AHK Script

To replace your existing `C:\Users\ws-user\Documents\VD.ahk\cnt.ahk`:

1. Stop the AHK script
2. Run `WindowPin.exe`
3. (Optional) Add WindowPin to Windows Startup:
   - Press **Win+R** → `shell:startup` → Create shortcut to WindowPin.exe

## License

This project uses undocumented Windows COM interfaces for Virtual Desktop management. These interfaces are reverse-engineered and may change in future Windows updates.

Based on research from:
- [VirtualDesktop (MScholtes)](https://github.com/MScholtes/VirtualDesktop)
- [VD.ahk library](https://github.com/FuPeiJiang/VD.ahk)
