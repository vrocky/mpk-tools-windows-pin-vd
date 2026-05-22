# WindowPin v1.0 → v1.2 Migration Guide

## Overview

Upgrading from v1.0 to v1.2 is straightforward—there are **no breaking changes** and **no manual steps required**. v1.2 is fully backward compatible.

---

## What's New in v1.2

| Feature | v1.0 | v1.2 |
|---------|------|------|
| Customizable hotkey | ❌ | ✅ |
| Settings dialog | ❌ | ✅ |
| JSON config file | ❌ | ✅ |
| Window pinning | ✅ | ✅ |
| System tray | ✅ | ✅ |
| Logging | ✅ | ✅ |

---

## Automatic Upgrade Process

### Step 1: Replace Executable
Simply replace the v1.0 executable with the v1.2 executable:
- `WindowPin.exe` → `WindowPin-v1.2.exe` (or same name)

### Step 2: Launch Application
Run v1.2 the same way you ran v1.0—no configuration needed.

### Step 3: First Run (Automatic)
On first run, v1.2 will:
1. Detect missing `config.json`
2. Create default configuration at `%LOCALAPPDATA%\WindowPin\config.json`
3. Use Ctrl+Backtick (same as v1.0 default)
4. Continue normally

**Result:** Your application works exactly like v1.0 without any changes.

---

## File Changes

### New Files Created
On first run, v1.2 creates:

**`%LOCALAPPDATA%\WindowPin\config.json`**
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

### Existing Files Preserved
- `%LOCALAPPDATA%\WindowPin\windowpin.log` — Unchanged
- `%LOCALAPPDATA%\WindowPin\windowpin.old.log` — Unchanged
- All previous logs and history remain intact

---

## What Stays the Same

### Behavior
- Default hotkey still **Ctrl+Backtick**
- Window pinning works identically
- System tray icon looks the same
- Logging format unchanged
- Single-instance guard works the same

### Data
- All previous log files continue to work
- No migration of data needed
- No backup required

### Compatibility
- Works on same systems as v1.0 (Windows 10 1809+, Windows 11)
- Same .NET 8.0 requirement
- No admin privileges needed

---

## New Features You Can Use (Optional)

### Customize Your Hotkey
After upgrading, you can now customize your hotkey:

1. Right-click the tray icon
2. Select **"Settings..."** (new in v1.2)
3. Choose your preferred modifier keys and main key
4. Click **"Apply"**
5. Restart the application

Your custom hotkey is saved and persists across sessions.

### Reset to Default
If you change your mind:

1. Right-click → "Settings..."
2. Click **"Reset to Default"**
3. Restart application
4. Hotkey returns to Ctrl+Backtick

---

## Downgrade from v1.2 to v1.0 (If Needed)

If you need to revert to v1.0:

1. **Delete config file** (optional but recommended):
   - Delete `%LOCALAPPDATA%\WindowPin\config.json`

2. **Replace executable** with v1.0

3. **Restart application**

**Result:** Application works exactly as v1.0

No cleanup needed—v1.0 simply ignores the `config.json` file if present.

---

## Migration Path Examples

### Scenario 1: Simple Upgrade (Recommended)
```
1. Close v1.0 application
2. Replace WindowPin.exe with v1.2 version
3. Open v1.2 application
4. Everything works—no configuration needed
```

### Scenario 2: Portable Installation
```
1. Download WindowPin-v1.2.exe
2. Replace WindowPin-v1.0.exe in your current directory
3. Run WindowPin-v1.2.exe
4. Use as before, or customize hotkey as desired
```

### Scenario 3: Settings Management
```
1. v1.2 starts and creates config.json automatically
2. If you want to modify hotkey:
   - Use Settings dialog (easy)
   - Or edit config.json directly (advanced)
3. Restart app to apply changes
```

---

## Common Questions

### Q: Will my v1.0 logs be preserved?
**A:** Yes! All log files continue to work unchanged. The new `config.json` is created separately and doesn't affect logging.

### Q: Do I need to reconfigure anything?
**A:** No. v1.2 automatically creates default settings that match v1.0 behavior. Everything works without any action from you.

### Q: Can I go back to v1.0 if I don't like v1.2?
**A:** Yes. Simply replace v1.2 with v1.0 executable. The `config.json` file won't interfere—v1.0 ignores it.

### Q: What if I accidentally change my hotkey and want to reset?
**A:** Open Settings → click "Reset to Default" → restart app. Your hotkey returns to Ctrl+Backtick.

### Q: Will my custom hotkey be saved?
**A:** Yes. Once you set a custom hotkey and click "Apply", it's saved to `config.json` and persists across application restarts.

### Q: What if I delete the config file?
**A:** v1.2 will create a new default config on next startup. No data loss—it just resets to defaults.

### Q: Can I edit the config file directly?
**A:** Yes. The `config.json` file is plain text JSON. Advanced users can edit it directly and restart the app. Just ensure valid JSON.

### Q: Do I need admin privileges to upgrade?
**A:** No. v1.2 requires the same permissions as v1.0 (user-level only).

### Q: Will my old shortcut files still work?
**A:** If you have shortcuts pointing to `WindowPin.exe`, they'll continue to work. Replace the file at that location with v1.2.

---

## Troubleshooting

### Issue: New hotkey isn't working after restart
**Solution:**
1. Check that you clicked "Apply" in Settings
2. Verify app was fully closed before restarting
3. Check `%LOCALAPPDATA%\WindowPin\windowpin.log` for errors
4. If still broken, delete `config.json` and restart (reverts to defaults)

### Issue: Settings dialog won't open
**Solution:**
1. Ensure you right-clicked the tray icon correctly
2. Check that application is running (look for tray icon)
3. Try restarting the application
4. Check log file for errors

### Issue: Application crashes on startup
**Solution:**
1. Delete `config.json` to reset to defaults
2. Restart application
3. If still crashes, try v1.0 executable to verify system compatibility
4. Check log file at `%LOCALAPPDATA%\WindowPin\windowpin.log`

### Issue: Config file appears corrupted
**Solution:**
1. Close application
2. Delete `%LOCALAPPDATA%\WindowPin\config.json`
3. Restart application
4. v1.2 will create a fresh default config

---

## Deployment Notes (For Admins)

### Silent Deployment
v1.2 can be deployed silently with no user interaction:
- Simply copy `WindowPin.exe` to desired location
- First run automatically creates `config.json`
- No registry changes
- No additional setup steps

### Configuration via Group Policy (Future)
Currently, v1.2 only reads from per-user `config.json`. Future versions may support enterprise configuration via registry or Group Policy.

### Update Process
1. Stop existing v1.0 instances (if needed)
2. Backup old `windowpin.log` if desired
3. Replace `WindowPin.exe` with v1.2 version
4. Users restart application
5. v1.2 starts with automatic defaults

No installation wizard needed.

---

## Success Criteria for Migration

After upgrading to v1.2, verify:

- ✅ Application starts normally
- ✅ Ctrl+Backtick still works (or your custom hotkey if changed)
- ✅ Tray icon appears and works
- ✅ Window pinning still functions
- ✅ Right-click menu includes "Settings..." option
- ✅ Previous logs still accessible
- ✅ Balloon notifications still work

If all checks pass, your migration is complete!

---

## Timeline

| Version | Release Date | Support |
|---------|-------------|---------|
| v1.0 | Original | ✅ v1.0 exe still works |
| v1.2 | Current | ✅ Recommended upgrade |
| Future | TBD | Will announce when released |

v1.0 remains available for download if needed, though v1.2 is fully backward compatible.

---

## Support

### Need Help?
1. Check logs: `%LOCALAPPDATA%\WindowPin\windowpin.log`
2. Review this migration guide
3. Try resetting: Delete `config.json` and restart
4. Downgrade to v1.0 if critical issues occur

### Report Issues
If you encounter unexpected behavior:
1. Note the error message or symptoms
2. Check the log file
3. Try reproducing with defaults (delete `config.json`)
4. Report with your findings

---

## Quick Summary

```
┌─────────────────────────────────────────┐
│ v1.0 → v1.2 Upgrade Checklist          │
├─────────────────────────────────────────┤
│ ✓ Close v1.0 app                        │
│ ✓ Replace WindowPin.exe with v1.2       │
│ ✓ Open v1.2 app                         │
│ ✓ Verify hotkey works                   │
│ ✓ (Optional) Customize hotkey in        │
│   Settings dialog                       │
│                                         │
│ Done! You're now on v1.2               │
└─────────────────────────────────────────┘
```

---

**Migration Guide for v1.2**  
**Status:** Ready to Use  
**Difficulty:** ⭐ (Easy - automatic)
