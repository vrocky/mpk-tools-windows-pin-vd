# WindowPin v1 Features

## Core Features

### 1. Window Pinning to All Virtual Desktops
- **Description:** Toggle windows to appear on all virtual desktops simultaneously
- **Behavior:** When a window is pinned, it becomes visible across all Windows virtual desktops
- **Status:** Persistent across desktop switches
- **Implementation:** Windows Virtual Desktop COM interface (IVirtualDesktopPinnedApps)

### 2. Global Hotkey Support
- **Default Hotkey:** `Ctrl + backtick` (`)
- **Scope:** System-wide, works even when application window is not in focus
- **Behavior:** Toggles the pinned state of the foreground window
- **Prevention:** Prevents auto-repeat while key is held (MOD_NOREPEAT flag)

### 3. System Tray Integration
- **Tray Icon:** Visual indicator showing pin state
  - Blue filled pin: Window is pinned
  - Grey hollow pin: Window is unpinned
- **Tooltip:** Dynamic text showing current status or pinned window title
- **Right-Click Menu:** Context menu with actions:
  - Pin / Unpin active window (Ctrl+`)
  - Open Log File
  - Exit application
- **Double-Click:** Triggers pin/unpin of foreground window

### 4. Single-Instance Guard
- **Behavior:** Only one instance can run at a time
- **Implementation:** Named mutex (`WindowPin_SingleInstance`)
- **User Feedback:** Dialog if attempting to run duplicate instance

### 5. File Logging
- **Location:** `%LOCALAPPDATA%\WindowPin\windowpin.log`
- **Format:** Timestamp [LEVEL] message
- **Log Levels:** INFO, WARN, ERROR
- **Auto-Rotation:** Rotates when log exceeds 1 MB
- **Archived Logs:** Old logs renamed to `.old.log`
- **Features:**
  - Thread-safe logging
  - Automatic flush with WriteThrough option
  - User can view log from tray menu

### 6. Balloon Notifications
- **Trigger:** After toggling pin state
- **Content:** Shows window title and new pin state
- **Duration:** 2 seconds
- **Types:** Info notifications

### 7. Error Handling
- **UI Thread Exceptions:** Caught globally and logged
- **User Feedback:** Error dialogs for critical failures
- **Hotkey Failures:** Graceful fallback if hotkey registration fails
- **Log Access:** Users can view detailed logs for troubleshooting

### 8. Application Manifest
- **Admin Privileges:** Not required for base functionality
- **High DPI Support:** PerMonitorV2 for proper scaling
- **Windows Version:** Compatible with Windows 10 (1809+) and Windows 11

## Technical Features

### COM Interface Wrappers
- **IServiceProvider:** Generic service provider interface
- **IApplicationViewCollection:** Get application view for window handle
- **IVirtualDesktopPinnedApps:** Pin/unpin windows to virtual desktops

### Window Title Detection
- **Win32 API:** GetWindowText for window title retrieval
- **Display:** Truncated to 40 characters in tray tooltip
- **Logging:** Full title logged for debugging

### Icon Generation
- **Runtime Creation:** Icons generated at startup (no embedded resources)
- **Size:** 16×16 pixels
- **States:** Pinned and unpinned variations
- **Quality:** AntiAliased rendering

## Non-Features (v1)

- ❌ Multiple pinning profiles
- ❌ Custom hotkey configuration UI
- ❌ Pinning by application name/class
- ❌ Automatic window pinning rules
- ❌ Settings persistence beyond log files
- ❌ Uninstall mechanism (portable executable)

## Platform Requirements

- **OS:** Windows 10 (1809+) or Windows 11
- **.NET Runtime:** .NET 8.0 (Windows Forms)
- **Architecture:** x64 preferred (compiled as AnyCPU)
- **Privileges:** User-level (no admin required for most features)

## Performance Characteristics

- **Startup Time:** < 100ms
- **Memory Footprint:** ~50 MB (with .NET runtime)
- **Hotkey Response:** < 50ms (system-dependent)
- **Log File Growth:** ~1 MB per ~10,000 operations
