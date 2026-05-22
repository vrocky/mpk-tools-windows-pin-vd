# WindowPin v1.2 Implementation Plan: Customizable Hotkey Support

## Context

Currently, WindowPin v1.0 has a hardcoded hotkey (Ctrl+backtick) that cannot be customized. v1.2 adds user-configurable hotkey support, allowing users to choose their own key combination (modifiers + main key). This improves accessibility and reduces conflicts with other applications.

**Why v1.2?** This is a new feature that changes user-facing behavior without breaking existing functionality.

---

## Requirements

- ✅ Allow users to customize the hotkey (modifiers: Ctrl/Alt/Shift/Win, main key: any valid VK code)
- ✅ Persist custom hotkey across application restarts
- ✅ Provide UI to configure hotkey (Settings dialog in tray menu)
- ✅ Support JSON config file as alternative input method
- ✅ Graceful fallback if hotkey registration fails
- ✅ Backward compatible with v1.0 (migrate existing users to defaults)
- ✅ Validate hotkey combinations before applying

---

## Implementation Approach

### 1. Configuration Storage

**Storage Format:** JSON file at `%LOCALAPPDATA%\WindowPin\config.json`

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

**Fallback:** If config missing or invalid → use defaults (Ctrl+backtick)

### 2. New Components to Add

#### A. **Settings Service** (`src/Services/HotkeyConfig.cs`)
- Reads/writes JSON config file
- Validates hotkey combinations
- Provides default values
- Thread-safe (uses AppLogger pattern)

**Public API:**
```csharp
public sealed class HotkeyConfig : IDisposable
{
    public HotkeyConfig(AppLogger? log = null);
    
    // Get current config
    public (uint modifiers, uint vk) GetHotkey();
    public string GetHotkeyDescription();
    
    // Save changes
    public bool TrySaveHotkey(uint modifiers, uint vk, out string? error);
    
    // Validation
    public static bool IsValidModifiers(uint modifiers);
    public static bool IsValidVirtualKey(uint vk);
    public static string VirtualKeyToString(uint vk);
}
```

#### B. **Settings UI Dialog** (`src/UI/SettingsDialog.cs`)
- New Form window for hotkey configuration
- Shows current hotkey with description
- Allows selecting modifier checkboxes (Ctrl, Alt, Shift, Win)
- Dropdown or text input for main key
- "Apply" button saves to config
- "Reset to Default" button
- Error display for conflicts/invalid combinations

**No hot-reload** (simpler): Changes require app restart

#### C. **Update TrayApp** (`src/UI/TrayApp.cs`)
- Add "Settings..." menu item in context menu
- Load hotkey from HotkeyConfig instead of hardcoded values
- Change hotkey registration to use config values
- Display selected hotkey in tray tooltip

### 3. File Structure After Changes

```
src/
├── Program.cs
├── UI/
│   ├── TrayApp.cs          [MODIFIED] - use HotkeyConfig
│   └── SettingsDialog.cs   [NEW] - settings UI
├── Services/
│   ├── AppLogger.cs
│   ├── GlobalHotkey.cs
│   ├── VirtualDesktopPinHelper.cs
│   └── HotkeyConfig.cs     [NEW] - config management
└── Interop/
    └── ComInterfaces.cs
```

### 4. Data Flow

#### Startup Flow
```
Program.Main()
    ↓
TrayApp.__construct()
    ├→ HotkeyConfig.Load() → reads %LOCALAPPDATA%\WindowPin\config.json
    │   └→ (if missing: uses defaults Ctrl+backtick)
    └→ Stores hotkey config in instance variable
    ↓
TrayApp.OnLoad()
    ├→ Get hotkey from HotkeyConfig
    ├→ new GlobalHotkey(hwnd, id, modifiers, vk)
    └→ If registration fails: log warning, show balloon, allow menu-only mode
```

#### Settings Change Flow
```
User: Right-click tray → "Settings..."
    ↓
SettingsDialog opens
    ├→ Displays current hotkey from HotkeyConfig
    ├→ User selects modifiers & main key
    ├→ Validation: check valid combination
    └→ User clicks "Apply"
    ↓
SettingsDialog.TrySaveHotkey()
    ├→ HotkeyConfig.TrySaveHotkey(modifiers, vk)
    │   └→ Writes to config.json
    ├→ Show success message (restart required)
    └→ Close dialog
    ↓
User: Restarts application
    ↓
New hotkey takes effect
```

### 5. Virtual Key Code Mapping

Support common keys:
- Letters: A-Z (0x41-0x5A)
- Numbers: 0-9 (0x30-0x39)
- Function keys: F1-F12 (0x70-0x7B)
- Special keys: Enter (0x0D), Escape (0x1B), Space (0x20)
- OEM keys: `;:` (0xBA), `=/+` (0xBB), `-/_` (0xBD), ``` (0xC0), `[{` (0xDB), etc.

**Strategy:** Pre-define a dictionary mapping friendly names to VK codes:
```csharp
private static readonly Dictionary<string, uint> VirtualKeyMap = new()
{
    { "A", 0x41 }, { "B", 0x42 }, ...,
    { "0", 0x30 }, { "1", 0x31 }, ...,
    { "Backtick", 0xC0 }, { "Semicolon", 0xBA }, ...
};
```

### 6. Error Handling

| Scenario | Behavior |
|----------|----------|
| Config file missing | Use defaults (Ctrl+backtick) |
| Config file corrupted | Log error, use defaults |
| Invalid VK code in config | Log warning, use defaults |
| Hotkey registration fails | Log & warn, allow menu-only mode |
| User selects invalid combo | Show error, don't save |
| Permission denied writing config | Show error, suggest check folder permissions |

### 7. Backward Compatibility

- v1.0 users have no config.json → app creates defaults on first run
- Existing log files continue to work
- If user manually deletes config → app regenerates with defaults
- Tray icon continues to show pin/unpin state as before

---

## Implementation Steps

### Phase 1: Configuration Service (Foundation)
1. Create `src/Services/HotkeyConfig.cs`
   - JSON serialization/deserialization
   - Default values
   - Validation methods
   - Thread-safe file access

2. Create config file format
   - Location: `%LOCALAPPDATA%\WindowPin\config.json`
   - Default content on first run
   - Version field for future migrations

### Phase 2: UI Components
1. Create `src/UI/SettingsDialog.cs`
   - Modal dialog form
   - Checkbox controls for modifiers
   - Dropdown/textbox for main key
   - Apply/Reset buttons

2. Update `src/UI/TrayApp.cs`
   - Add "Settings..." menu item
   - Load hotkey from HotkeyConfig in OnLoad()
   - Adjust initialization to be configurable

### Phase 3: Integration
1. Wire SettingsDialog to TrayApp
   - Menu click handler
   - Pass HotkeyConfig instance
   - Handle restart prompts

2. Update GlobalHotkey usage
   - Accept modifiers/vk from config
   - Graceful failure handling

### Phase 4: Testing & Validation
1. Manual testing scenarios:
   - Default hotkey (Ctrl+backtick) works on fresh install
   - Custom hotkey can be saved and persists across restarts
   - Invalid combinations are rejected
   - Menu still works if hotkey registration fails
   - Tray menu displays Settings option

2. Edge cases:
   - Empty/corrupted config.json
   - Very long key names
   - Rapid settings changes
   - Permissions issues on config file

### Phase 5: Documentation
1. Create v1.2 feature docs
2. Migration guide from v1.0
3. Update API reference
4. Update workflow instructions

---

## File Modifications Summary

### Modified Files
- **src/UI/TrayApp.cs**
  - Remove hardcoded `VK_OEM_3`
  - OnLoad(): Use HotkeyConfig to get hotkey values
  - Constructor: Add HotkeyConfig instance
  - Menu building: Add "Settings..." item

### New Files
- **src/Services/HotkeyConfig.cs** (~200 lines)
- **src/UI/SettingsDialog.cs** (~300 lines)
- **docs/versions/v1.2/FEATURES.md**
- **docs/versions/v1.2/API.md**
- **docs/versions/v1.2/MIGRATION.md**

---

## Design Decisions

### Why JSON over Registry?
- **Simpler:** Plain text, portable, human-readable
- **Testable:** Can be edited manually for testing
- **Portable:** Works on all Windows versions
- **Familiar:** Common format for app config

### Why Require Restart?
- **Simpler:** No need for hotkey unregister/re-register logic
- **Safer:** Ensures clean state
- **User-friendly:** Can show "restart required" message

### Why Validation Before Save?
- **User-friendly:** Immediate feedback
- **Prevents corruption:** Config always valid
- **Logging:** Can log why a combination was rejected

### Why Keep AppLogger Pattern?
- **Consistency:** Matches existing service architecture
- **Thread-safety:** Lock-based like AppLogger
- **Testability:** Clear dependencies

---

## Testing Verification

### Manual Test Checklist
- [ ] App starts, loads default hotkey (Ctrl+backtick)
- [ ] Settings dialog opens from tray menu
- [ ] Can select different modifiers and keys
- [ ] Invalid combinations show error
- [ ] Valid combination saves and requires restart
- [ ] After restart, new hotkey works
- [ ] New hotkey persists across multiple restarts
- [ ] Reset to Default button works
- [ ] Menu-only fallback works if hotkey registration fails
- [ ] No error logs on successful operation
- [ ] Config file format is valid JSON

### Edge Cases
- [ ] Delete config.json while app running
- [ ] Corrupt config.json content
- [ ] Settings dialog closed without saving
- [ ] Multiple rapid settings changes
- [ ] Very unusual key combinations (Win+A, Shift+F1, etc.)

---

## Timeline Estimate

- **Phase 1 (Config Service):** ~2 hours
- **Phase 2 (UI Dialog):** ~3 hours
- **Phase 3 (Integration):** ~1 hour
- **Phase 4 (Testing):** ~1 hour
- **Phase 5 (Docs):** ~1 hour
- **Total:** ~8 hours development time

---

## Success Criteria

1. ✅ Users can customize hotkey via UI
2. ✅ Custom hotkey persists across restarts
3. ✅ Config is stored in JSON format
4. ✅ Backward compatible with v1.0 (no breaking changes)
5. ✅ Graceful error handling if registration fails
6. ✅ Zero new external dependencies
7. ✅ Documentation complete for v1.2
8. ✅ All manual tests pass
