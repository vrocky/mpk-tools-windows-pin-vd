# WindowPin v1.2 Documentation

Complete documentation for WindowPin v1.2 release with customizable hotkey support.

## Quick Links

- **[FEATURES.md](./FEATURES.md)** - Complete feature list
- **[API.md](./API.md)** - HotkeyConfig API reference
- **[IMPLEMENTATION_PLAN.md](./IMPLEMENTATION_PLAN.md)** - Technical design
- **[MIGRATION.md](./MIGRATION.md)** - Upgrade from v1.0

---

## What's New in v1.2?

### 🎯 Customizable Hotkey (Main Feature)
You can now choose your own hotkey instead of being stuck with Ctrl+Backtick.

**How to customize:**
1. Right-click the tray icon
2. Select **"Settings..."** (new!)
3. Choose your preferred modifiers (Ctrl, Alt, Shift, Win)
4. Choose your main key (A-Z, 0-9, F-keys, symbols)
5. Click **"Apply"**
6. Restart the application
7. Your new hotkey is ready to use!

### 📁 Configuration File
Your custom hotkey is saved to a JSON file:
```
%LOCALAPPDATA%\WindowPin\config.json
```

Default content (unchanged from v1.0):
```json
{
  "hotkey": {
    "modifiers": ["ctrl"],
    "mainKey": "backtick",
    "description": "Ctrl+Backtick",
    "enabled": true
  },
  "version": "1.2"
}
```

### ✨ Other Improvements
- **Settings Dialog** - Dedicated UI for hotkey configuration
- **Better Error Handling** - Clear messages if hotkey conflicts
- **Graceful Fallback** - Menu still works if hotkey registration fails
- **Documentation** - Complete API reference and implementation details

---

## Backward Compatibility

✅ **100% Compatible with v1.0**

Upgrading from v1.0 requires **zero steps**:
1. Replace the executable
2. Run it
3. Everything works exactly like before

See [MIGRATION.md](./MIGRATION.md) for detailed upgrade instructions.

---

## Key Features (Summary)

### Core Features (from v1.0)
- 📌 **Window Pinning** - Make windows appear on all virtual desktops
- ⌨️ **Global Hotkey** - System-wide keyboard shortcut
- 🖼️ **System Tray** - Visual indicator with context menu
- 📝 **Logging** - Detailed activity logs for troubleshooting
- 🔒 **Single Instance** - Only one copy can run

### New in v1.2
- ⚙️ **Customizable Hotkey** - Choose your own key combination
- 🎨 **Settings Dialog** - Easy-to-use configuration UI
- 💾 **Configuration File** - Save your preferences
- 🔄 **Reset to Defaults** - One-click restore if needed

---

## System Requirements

- **OS:** Windows 10 (1809+) or Windows 11
- **.NET:** .NET 8.0 Windows Forms
- **Privileges:** User-level (no admin required)

---

## Quick Start

### Using the Default Hotkey (v1.0 style)
Just run the application—Ctrl+Backtick works out of the box, exactly like v1.0.

### Customizing Your Hotkey (v1.2 feature)
1. **Open Settings:**
   - Right-click the tray icon
   - Click "Settings..."

2. **Configure:**
   - Check boxes for modifiers you want (Ctrl, Alt, Shift, Win)
   - Select a main key from the dropdown
   - Example: Ctrl+Shift+A

3. **Save:**
   - Click "Apply"
   - A message says "Restart required"
   - Close the dialog

4. **Activate:**
   - Close and reopen the application
   - Your new hotkey is now active!

### Reset to Default
If you want to go back to Ctrl+Backtick:
1. Open Settings
2. Click "Reset to Default"
3. Restart the application

---

## Documentation Structure

### FEATURES.md
**What:** Complete list of all features in v1.2
- Window pinning capabilities
- Hotkey customization
- Configuration system
- Performance notes
- Known limitations

**Read this if:** You want to know what v1.2 can and cannot do.

### API.md
**What:** Developer reference for the HotkeyConfig service
- Class definition and methods
- Parameter documentation
- Return values and errors
- Code examples
- Virtual key mappings

**Read this if:** You're integrating HotkeyConfig into code or want to understand the API.

### IMPLEMENTATION_PLAN.md
**What:** Technical design and architecture
- Component design
- Data flow diagrams
- File modifications
- Testing procedures
- Design decisions

**Read this if:** You're implementing v1.2 or want to understand the technical approach.

### MIGRATION.md
**What:** Upgrade guide from v1.0 to v1.2
- Automatic upgrade process
- File changes
- What stays the same
- Downgrade instructions
- Troubleshooting

**Read this if:** You're upgrading from v1.0 or having issues.

---

## Configuration Examples

### Example 1: Ctrl+Shift+A
```json
{
  "hotkey": {
    "modifiers": ["ctrl", "shift"],
    "mainKey": "a",
    "description": "Ctrl+Shift+A",
    "enabled": true
  },
  "version": "1.2"
}
```

### Example 2: Alt+P
```json
{
  "hotkey": {
    "modifiers": ["alt"],
    "mainKey": "p",
    "description": "Alt+P",
    "enabled": true
  },
  "version": "1.2"
}
```

### Example 3: Win+M
```json
{
  "hotkey": {
    "modifiers": ["win"],
    "mainKey": "m",
    "description": "Win+M",
    "enabled": true
  },
  "version": "1.2"
}
```

---

## Supported Key Combinations

### Modifiers
- **Ctrl** - Control key
- **Alt** - Alt key
- **Shift** - Shift key
- **Win** - Windows key
- **Combinations:** Any of the above can be combined (e.g., Ctrl+Shift, Alt+Win, etc.)

### Main Keys
**Letters:** A-Z (case-insensitive)  
**Numbers:** 0-9  
**Function Keys:** F1-F12  
**Symbols:** Backtick, Semicolon, Comma, Period, Slash, Apostrophe, Brackets, Backslash, Equals, Minus  
**Special:** Enter, Escape, Tab, Space, Backspace, Delete, Home, End, PageUp, PageDown, Arrow Keys

---

## Common Tasks

### Task: Change Hotkey
1. Right-click tray → Settings
2. Uncheck current modifiers
3. Check new modifiers
4. Select new key
5. Click Apply
6. Restart app

### Task: Reset to Default
1. Right-click tray → Settings
2. Click "Reset to Default"
3. Restart app

### Task: Edit Config Manually
1. Open `%LOCALAPPDATA%\WindowPin\config.json`
2. Edit `modifiers` array and `mainKey` field
3. Save file
4. Restart app

### Task: Delete Config to Use Defaults
1. Close application
2. Delete `%LOCALAPPDATA%\WindowPin\config.json`
3. Open application
4. New default config created automatically

---

## Troubleshooting

### New hotkey doesn't work
**Check:**
1. Did you click "Apply" in Settings?
2. Did you restart the application?
3. Is the hotkey conflicting with another app?
4. Check log file: `%LOCALAPPDATA%\WindowPin\windowpin.log`

**Solution:**
- Try a different key combination
- Check if another app is using that hotkey
- Reset to default and retry

### Settings dialog won't open
**Solution:**
1. Restart the application
2. Ensure you right-clicked the tray icon
3. Check that app is actually running (look for tray icon)

### Application won't start
**Solution:**
1. Delete `config.json` to reset to defaults
2. Restart application
3. If still broken, check system .NET 8.0 is installed
4. Check log file for errors

### Need to downgrade to v1.0
**Process:**
1. Delete `config.json` (optional)
2. Replace v1.2 executable with v1.0
3. Restart application

No cleanup needed—v1.0 ignores config.json.

---

## File Locations

| Item | Location |
|------|----------|
| **Application** | `C:\Program Files\...` (or portable location) |
| **Log File** | `%LOCALAPPDATA%\WindowPin\windowpin.log` |
| **Config File** | `%LOCALAPPDATA%\WindowPin\config.json` |
| **Old Log** | `%LOCALAPPDATA%\WindowPin\windowpin.old.log` |

**How to access:**
- Press `Win+R`
- Type `%LOCALAPPDATA%\WindowPin`
- Press Enter

---

## Version Information

- **Version:** 1.2.0
- **.NET Target:** net8.0-windows
- **Release Date:** TBD
- **Status:** Development (In Progress)

---

## What Changed from v1.0

### Additions ✨
- `HotkeyConfig` service (new)
- `SettingsDialog` form (new)
- "Settings..." menu item (new)
- `config.json` configuration file (new)

### Modifications 🔄
- `TrayApp.cs` - Now uses configurable hotkey from config
- Hotkey initialization - Now config-driven instead of hardcoded

### Removals ❌
- None (fully backward compatible)

### Breaking Changes ⚠️
- None (fully backward compatible)

---

## Roadmap

### v1.2 (Current)
- ✅ Customizable hotkey via Settings dialog
- ✅ JSON configuration persistence
- ✅ Validation and error handling
- ✅ Backward compatible with v1.0

### Future Versions (Ideas)
- Multiple hotkey profiles
- Pinning rules (auto-pin certain apps)
- Custom themes or appearance
- Settings for other features
- Web-based remote control
- Integration with Windows 11 features

---

## Testing Checklist

Before releasing v1.2:
- [ ] Default hotkey (Ctrl+`) works on fresh install
- [ ] Settings dialog opens and displays correctly
- [ ] Can select different modifiers and keys
- [ ] Invalid combinations show error
- [ ] Valid combination saves to config.json
- [ ] Custom hotkey works after restart
- [ ] Custom hotkey persists across multiple restarts
- [ ] "Reset to Default" button works
- [ ] Menu still works if hotkey registration fails
- [ ] No unhandled exceptions in log file
- [ ] Config file is valid JSON
- [ ] Backward compatible with v1.0 (can downgrade)
- [ ] Upgrade from v1.0 works seamlessly

---

## Contributing

### Code Standards
- Follow existing code patterns from v1.0
- No breaking changes to public APIs
- Comprehensive logging for troubleshooting
- Clear error messages for users

### Testing
- Manual test all scenarios before submission
- Check log file for errors
- Test edge cases (corrupted config, permission errors)
- Verify backward compatibility

### Documentation
- Update FEATURES.md for new features
- Update API.md for API changes
- Update MIGRATION.md for upgrade steps
- Add code examples for complex features

---

## Support & Feedback

### Getting Help
1. Check [MIGRATION.md](./MIGRATION.md) for upgrade issues
2. Check [FEATURES.md](./FEATURES.md) for capability questions
3. Check [API.md](./API.md) for usage examples
4. Check log file at `%LOCALAPPDATA%\WindowPin\windowpin.log`

### Reporting Issues
If you find bugs or have feature requests:
1. Check your log file for error details
2. Reproduce the issue with fresh config (delete `config.json`)
3. Note your Windows version
4. Describe steps to reproduce
5. Include relevant log entries

---

## License & Credits

WindowPin v1.2 - Customizable hotkey version  
Based on v1.0 architecture and patterns

Virtual Desktop APIs Reference:
- https://github.com/jamesjccccc/VirtualDesktop

---

## Quick Reference

### Most Common Commands
```
Right-click tray → Settings     Open settings dialog
Right-click tray → Exit          Close application
Hotkey (default Ctrl+`)          Toggle pin active window
Right-click tray → Open Log File View activity log
```

### File Locations
```
Config:  %LOCALAPPDATA%\WindowPin\config.json
Logs:    %LOCALAPPDATA%\WindowPin\windowpin.log
Old Log: %LOCALAPPDATA%\WindowPin\windowpin.old.log
```

### Key Commands
```
Ctrl+C in Settings           Reset to default
Apply in Settings            Save custom hotkey
Restart App                  Activate changes
Delete config.json           Reset all settings
```

---

**Documentation for WindowPin v1.2**  
**Status:** Development  
**Last Updated:** Latest  
**Maintainer:** Development Team
