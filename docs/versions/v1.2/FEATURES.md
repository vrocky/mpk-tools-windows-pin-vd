# WindowPin v1.2 Features

## New in v1.2

### ✨ Customizable Hotkey (NEW)
- **Description:** Users can configure their own hotkey combination
- **UI:** Settings dialog accessible from tray context menu
- **Scope:** Select any modifier combination (Ctrl, Alt, Shift, Win) + any valid key
- **Persistence:** Custom hotkey saved to JSON config file
- **Default:** Ctrl+Backtick (same as v1.0)
- **Fallback:** Menu still works if hotkey registration fails
- **Restart Required:** App must be restarted for hotkey changes to take effect

### 🚀 Auto-Start on Windows Login (NEW)
- **Description:** Launch app automatically when user logs in
- **Configuration:** Toggle in Settings → Startup tab
- **Launch Hidden:** Optionally start minimized to system tray (no window)
- **Persistence:** Setting saved to JSON config and Windows Registry
- **Registry Location:** `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run`
- **First Run:** Disabled by default (user must enable manually)

### 🔽 Minimize to Tray on Close (NEW)
- **Description:** Clicking window close button (X) minimizes to tray instead of exiting
- **Behavior:** App continues running in background, accessible from system tray
- **Menu Exit:** "Exit" option in right-click menu still closes app completely
- **Configuration:** Toggle in Settings → Behavior tab
- **Default:** Enabled (true background operation)
- **Notification:** Shows balloon tip when minimized (if notifications enabled)

### ⚙️ Enhanced Settings UI (NEW)
- **Description:** Expanded settings dialog with three configuration tabs
- **Tab 1 - Hotkey:**
  - Modifier checkboxes (Ctrl, Alt, Shift, Win)
  - Main key dropdown with all supported keys
  - Current hotkey display
  - Reset hotkey to default button

- **Tab 2 - Startup:**
  - Auto-start on Windows login checkbox
  - Launch hidden to tray checkbox
  - Information about auto-start behavior

- **Tab 3 - Behavior:**
  - Minimize to tray on close checkbox
  - Show notifications checkbox
  - Always on top checkbox
  - Information about each option

- **Buttons:**
  - Apply: Save all settings
  - Cancel: Close without saving
  - Reset to Defaults: Restore all settings to factory defaults
  - View Log: Open application log file

### 📌 Improved Tray Integration (NEW)
- **Dynamic Tooltip:** Shows current hotkey instead of hardcoded Ctrl+`
- **Better Status Display:** Shows auto-start and minimize-to-tray status
- **Settings Menu:** Direct access to Settings dialog from right-click menu
- **Consistent Icons:** Pin/unpin icons updated in real-time
- **Clear Notifications:** Balloons when app minimizes to tray

---

## Inherited Features from v1.0

### Window Pinning to All Virtual Desktops
- Toggle windows to appear on all virtual desktops simultaneously
- Persistent across desktop switches
- Windows 10 (1809+) and Windows 11 support

### Global Hotkey Support
- System-wide hotkey with configurable combination
- Prevents auto-repeat while key is held
- Works even when application window not in focus

### System Tray Integration
- Visual indicator showing pin state (blue pinned, grey unpinned)
- Dynamic tooltip showing status or pinned window title
- Right-click context menu with actions:
  - **Pin / Unpin active window** (hotkey displayed in menu)
  - **Settings...** (NEW in v1.2)
  - **Open Log File**
  - **Exit**
- Double-click toggles pin of foreground window

### Single-Instance Guard
- Only one instance can run at a time
- Friendly dialog if duplicate launch attempted

### File Logging
- Thread-safe logging to `%LOCALAPPDATA%\WindowPin\windowpin.log`
- Auto-rotation at 1 MB with archival
- Levels: INFO, WARN, ERROR
- User can access logs from tray menu

### Balloon Notifications
- After toggling pin state
- Shows window title and new pin state
- 2-second display

### Error Handling
- Global UI thread exception capture
- User-friendly error dialogs
- Graceful degradation on failures
- Detailed logging for troubleshooting

### Application Manifest
- High DPI support (PerMonitorV2)
- Windows 10/11 compatible
- No admin privileges required for base functionality

---

## Configuration (NEW in v1.2)

### Config File Location
`%LOCALAPPDATA%\WindowPin\config.json`

### Config File Format
```json
{
  "hotkey": {
    "modifiers": ["ctrl"],
    "mainKey": "backtick",
    "description": "Ctrl+Backtick",
    "enabled": true
  },
  "startup": {
    "autoStartEnabled": false,
    "launchHidden": false
  },
  "behavior": {
    "closeToTray": true,
    "showNotifications": true,
    "alwaysOnTop": false
  },
  "version": "1.2"
}
```

### Supported Modifiers
- `ctrl` - Control key
- `alt` - Alt key
- `shift` - Shift key
- `win` - Windows key
- Multiple modifiers can be combined: `["ctrl", "shift"]`

### Supported Main Keys
**Letters:** A-Z (case-insensitive)  
**Numbers:** 0-9  
**Function Keys:** F1-F12  
**Symbols:** Backtick, Semicolon, Comma, Period, Slash, Apostrophe, LeftBracket, RightBracket, Backslash, Equals, Minus  
**Special Keys:** Enter, Escape, Tab, Space, Backspace, Delete, Home, End, PageUp, PageDown, Arrows  

### Configuration Methods

#### Method 1: Settings Dialog (Recommended)
1. Right-click tray icon
2. Select "Settings..."
3. Choose modifiers with checkboxes
4. Select main key from dropdown
5. Click "Apply"
6. Restart application

#### Method 2: Manual JSON Editing (Advanced)
1. Open `%LOCALAPPDATA%\WindowPin\config.json`
2. Edit modifiers and mainKey fields
3. Save file
4. Restart application

---

## Platform Requirements

- **OS:** Windows 10 (1809+) or Windows 11
- **.NET Runtime:** .NET 8.0 Windows Forms
- **Architecture:** x64 preferred (compiled AnyCPU)
- **Privileges:** User-level (no admin required)

---

## Performance Characteristics

- Startup time: < 200ms
- Memory footprint: ~50 MB (with .NET runtime)
- Hotkey response: < 50ms
- Log file growth: ~1 MB per ~10,000 operations

---

## Version Comparison

| Feature | v1.0 | v1.2 |
|---------|------|------|
| Window pinning | ✅ | ✅ |
| Global hotkey | ✅ | ✅ |
| System tray | ✅ | ✅ |
| Logging | ✅ | ✅ |
| **Customizable hotkey** | ❌ | ✅ |
| **Settings UI** | ❌ | ✅ |
| **Config file** | ❌ | ✅ |

---

## Known Limitations (v1.2)

- Hotkey changes require application restart
- No UI preview of hotkey key press (display only)
- Cannot have multiple different hotkeys (only one global hotkey)
- No profile system (single configuration only)
- Hotkey combo conflicts with other apps show warning but allow setting

---

## Non-Features

- ❌ Multiple hotkey profiles
- ❌ Automatic window pinning rules
- ❌ Custom hotkey per application
- ❌ Hotkey recording/key capture in UI
- ❌ Settings persistence beyond hotkey (future enhancement)
- ❌ Settings window theme customization

---

## Upgrade Path from v1.0

When v1.0 users upgrade to v1.2:
1. Application starts
2. Detects missing `config.json`
3. Creates default config (Ctrl+Backtick)
4. Previous behavior unchanged
5. Users can customize hotkey when desired

No data migration needed. Previous logs continue to work.

---

## What Changed from v1.0

**Breaking Changes:** None

**Additions:**
- New `HotkeyConfig` service class
- New `SettingsDialog` form window
- New "Settings..." menu item in tray context menu
- New `config.json` configuration file
- New global hotkey loading from config

**Modifications:**
- `TrayApp.cs` updated to use configurable hotkey
- Hotkey initialization moved from hardcoded values to config-driven

**Removals:** None

---

## Testing Notes

### Test Custom Hotkey
1. Launch app
2. Open Settings from tray menu
3. Change hotkey (e.g., Ctrl+Shift+A)
4. Click Apply
5. Close and reopen app
6. Verify new hotkey works

### Test Default Fallback
1. Delete `%LOCALAPPDATA%\WindowPin\config.json`
2. Restart app
3. Verify Ctrl+Backtick works
4. Check new config.json was created

### Test Invalid Combinations
1. Open Settings
2. Try selecting invalid combo
3. Verify error message displayed
4. Verify setting not saved

---

**Version:** 1.2  
**Release Date:** TBD  
**Status:** Development  
