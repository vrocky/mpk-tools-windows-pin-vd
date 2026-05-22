# WindowPin v1.2 API Reference

## Overview

v1.2 introduces the `HotkeyConfig` service for managing customizable hotkeys. All existing v1.0 APIs remain unchanged.

---

## New in v1.2: HotkeyConfig Service

### Namespace
```csharp
namespace WindowPin.Services;
```

### Class Definition

```csharp
public sealed class HotkeyConfig : IDisposable
{
    public HotkeyConfig(AppLogger? log = null);
    
    // Get current configuration
    public (uint modifiers, uint vk) GetHotkey();
    public string GetHotkeyDescription();
    
    // Persist changes
    public bool TrySaveHotkey(uint modifiers, uint vk, out string? error);
    
    // Validation
    public static bool IsValidModifiers(uint modifiers);
    public static bool IsValidVirtualKey(uint vk);
    public static string VirtualKeyToString(uint vk);
    public static uint? StringToVirtualKey(string keyName);
    
    // Defaults
    public static (uint modifiers, uint vk) GetDefaultHotkey();
    
    // Reset
    public void ResetToDefault();
    
    // Cleanup
    public void Dispose();
}
```

---

## Method Reference

### Constructor

#### `HotkeyConfig(AppLogger? log = null)`
Creates a new hotkey configuration instance and loads from disk.

**Parameters:**
- `log` (optional) - AppLogger instance for diagnostic logging

**Behavior:**
- Reads `%LOCALAPPDATA%\WindowPin\config.json` if exists
- Falls back to defaults (Ctrl+Backtick) if file missing or invalid
- Creates config file on first write
- Logs all operations (if logger provided)

**Example:**
```csharp
var config = new HotkeyConfig(logger);
var (modifiers, vk) = config.GetHotkey();
```

---

### Get Configuration

#### `GetHotkey() → (uint modifiers, uint vk)`
Returns the current hotkey combination.

**Returns:** Tuple of:
- `modifiers` - Combination of modifier flags (see Modifier Constants)
- `vk` - Virtual key code (0x00-0xFF)

**Example:**
```csharp
var (mods, key) = config.GetHotkey();
Console.WriteLine($"Ctrl: {(mods & GlobalHotkey.MOD_CONTROL) != 0}");
Console.WriteLine($"Alt: {(mods & GlobalHotkey.MOD_ALT) != 0}");
Console.WriteLine($"Key Code: 0x{key:X2}");
```

#### `GetHotkeyDescription() → string`
Returns a human-readable description of the current hotkey.

**Returns:** String like "Ctrl+Backtick", "Ctrl+Shift+A", "Alt+Delete"

**Example:**
```csharp
string desc = config.GetHotkeyDescription();
_trayIcon.Text = $"Window Pin – {desc} to toggle";
```

---

### Persist Changes

#### `TrySaveHotkey(uint modifiers, uint vk, out string? error) → bool`
Validates and saves a new hotkey combination.

**Parameters:**
- `modifiers` - Modifier combination (GlobalHotkey.MOD_CONTROL, etc.)
- `vk` - Virtual key code
- `error` (out) - Error message if validation fails

**Returns:** `true` if saved successfully, `false` if validation failed

**Error Scenarios:**
- Invalid modifier flags → error = "Invalid modifier combination"
- Invalid virtual key → error = "Invalid virtual key code"
- File write permission denied → error = "Cannot write to config file"
- Reserved key combinations → error = "This key combination is reserved"

**Example:**
```csharp
bool success = config.TrySaveHotkey(
    GlobalHotkey.MOD_CONTROL | GlobalHotkey.MOD_SHIFT,
    0x41, // 'A'
    out string? error);

if (!success)
{
    MessageBox.Show($"Cannot save hotkey: {error}", "Settings");
}
```

---

### Validation

#### `IsValidModifiers(uint modifiers) → bool`
Checks if a modifier combination is valid.

**Parameters:**
- `modifiers` - Bit-wise combination of MOD_* constants

**Returns:** `true` if valid

**Valid combinations:**
- Empty (no modifiers)
- Any combination of: MOD_CONTROL | MOD_ALT | MOD_SHIFT | MOD_WIN

**Example:**
```csharp
if (HotkeyConfig.IsValidModifiers(GlobalHotkey.MOD_CONTROL | GlobalHotkey.MOD_ALT))
{
    // Valid combination
}
```

#### `IsValidVirtualKey(uint vk) → bool`
Checks if a virtual key code is supported.

**Parameters:**
- `vk` - Virtual key code (0x00-0xFF)

**Returns:** `true` if supported

**Supported Keys:**
- A-Z (0x41-0x5A)
- 0-9 (0x30-0x39)
- F1-F12 (0x70-0x7B)
- OEM keys (0xBA-0xDF)
- Special keys (Enter, Escape, Space, etc.)

**Example:**
```csharp
if (HotkeyConfig.IsValidVirtualKey(0xC0)) // Backtick
{
    // Valid key
}
```

#### `VirtualKeyToString(uint vk) → string`
Converts a virtual key code to human-readable name.

**Parameters:**
- `vk` - Virtual key code

**Returns:** Friendly name like "A", "Backtick", "F1"

**Example:**
```csharp
string name = HotkeyConfig.VirtualKeyToString(0x41);
Console.WriteLine(name); // Output: "A"
```

#### `StringToVirtualKey(string keyName) → uint?`
Converts a key name to virtual key code.

**Parameters:**
- `keyName` - Key name (case-insensitive)

**Returns:** Virtual key code, or `null` if not found

**Supported Names:**
- A-Z, 0-9
- Backtick, Semicolon, Comma, Period, Slash, Apostrophe
- LeftBracket, RightBracket, Backslash, Equals, Minus
- Enter, Escape, Tab, Space, Backspace, Delete
- Home, End, PageUp, PageDown, Insert
- F1-F12
- Left, Right, Up, Down (arrow keys)

**Example:**
```csharp
uint? vk = HotkeyConfig.StringToVirtualKey("A");
if (vk.HasValue)
{
    Console.WriteLine($"Key code: 0x{vk.Value:X2}");
}
```

---

### Defaults

#### `GetDefaultHotkey() → (uint modifiers, uint vk)`
Returns the default hotkey combination.

**Returns:** Tuple of (MOD_CONTROL, 0xC0) representing Ctrl+Backtick

**Example:**
```csharp
var (defaultMods, defaultVk) = HotkeyConfig.GetDefaultHotkey();
```

---

### Reset

#### `ResetToDefault()`
Resets configuration to default hotkey and saves to disk.

**Behavior:**
- Sets hotkey to Ctrl+Backtick
- Writes updated config.json
- Updates internal state

**Example:**
```csharp
config.ResetToDefault();
// Now GetHotkey() returns (MOD_CONTROL, 0xC0)
```

---

### Cleanup

#### `Dispose()`
Releases resources and closes file handles.

**Implementation Notes:**
- Thread-safe (uses lock pattern like AppLogger)
- Can be called multiple times safely
- Implements IDisposable pattern

**Example:**
```csharp
using var config = new HotkeyConfig(logger);
// ... use config ...
// Dispose called automatically at end of using block
```

---

## Constants & Modifiers

### GlobalHotkey Modifier Constants
```csharp
public const uint MOD_CONTROL = 0x0002;  // Ctrl key
public const uint MOD_ALT     = 0x0001;  // Alt key
public const uint MOD_SHIFT   = 0x0004;  // Shift key
public const uint MOD_WIN     = 0x0008;  // Windows key
public const uint MOD_NOREPEAT= 0x4000;  // Prevents auto-repeat
```

### Virtual Key Code Examples
```csharp
const uint VK_A = 0x41;          // Letter A
const uint VK_0 = 0x30;          // Number 0
const uint VK_F1 = 0x70;         // Function key F1
const uint VK_RETURN = 0x0D;     // Enter key
const uint VK_ESCAPE = 0x1B;     // Escape key
const uint VK_OEM_3 = 0xC0;      // Backtick (`)
const uint VK_OEM_1 = 0xBA;      // Semicolon (;)
```

---

## Configuration File Format

### File Location
`%LOCALAPPDATA%\WindowPin\config.json`

### Default Content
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

### Schema

**Root Object:**
- `hotkey` (object) - Hotkey configuration
- `version` (string) - Config format version

**Hotkey Object:**
- `modifiers` (array of strings) - Modifier keys: "ctrl", "alt", "shift", "win"
- `mainKey` (string) - Main key name
- `description` (string) - Human-readable description
- `enabled` (boolean) - Whether hotkey is active

---

## Usage Examples

### Example 1: Load and Display Current Hotkey
```csharp
var config = new HotkeyConfig(logger);
var (mods, vk) = config.GetHotkey();
string description = config.GetHotkeyDescription();

Console.WriteLine($"Current hotkey: {description}");
_trayIcon.Text = $"Window Pin – {description} to toggle";
```

### Example 2: Save Custom Hotkey from Settings Dialog
```csharp
// User selected Ctrl+Shift+A
uint newMods = GlobalHotkey.MOD_CONTROL | GlobalHotkey.MOD_SHIFT;
uint newVk = 0x41; // 'A'

bool success = _config.TrySaveHotkey(newMods, newVk, out string? error);

if (success)
{
    MessageBox.Show(
        "Hotkey saved! Please restart the application.",
        "Settings",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
}
else
{
    MessageBox.Show(
        $"Cannot save hotkey: {error}",
        "Settings Error",
        MessageBoxButtons.OK,
        MessageBoxIcon.Error);
}
```

### Example 3: Validate Before User Saves
```csharp
// Check if combination is valid before allowing save
bool modsValid = HotkeyConfig.IsValidModifiers(selectedMods);
bool keyValid = HotkeyConfig.IsValidVirtualKey(selectedVk);

if (modsValid && keyValid)
{
    // User can click "Apply"
    buttonApply.Enabled = true;
}
else
{
    // Show error, disable button
    labelError.Text = "Invalid key combination";
    buttonApply.Enabled = false;
}
```

### Example 4: Convert Key Names for UI
```csharp
// Populate dropdown with available keys
string[] keyNames = new[]
{
    "A", "B", "C", /* ... A-Z ... */
    "0", "1", /* ... 0-9 ... */
    "Backtick", "Semicolon", "Comma", /* ... OEM keys ... */
    "F1", "F2", /* ... F1-F12 ... */
};

foreach (string name in keyNames)
{
    uint? vk = HotkeyConfig.StringToVirtualKey(name);
    if (vk.HasValue)
    {
        comboBoxKey.Items.Add(name);
    }
}
```

### Example 5: Reset to Default
```csharp
// User clicked "Reset to Default" button
_config.ResetToDefault();
var (mods, vk) = _config.GetHotkey();

MessageBox.Show(
    $"Hotkey reset to {_config.GetHotkeyDescription()}",
    "Settings",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information);

// Would need to restart app to apply
```

---

## Error Handling

### Common Error Messages

| Error | Cause | Solution |
|-------|-------|----------|
| "Invalid modifier combination" | Bad modifier flags | Use GlobalHotkey.MOD_* constants |
| "Invalid virtual key code" | Unsupported key | Use supported VK codes |
| "Cannot write to config file" | Permission denied | Check folder permissions |
| "This key combination is reserved" | System hotkey conflict | Choose different combination |

### Example Error Handling
```csharp
try
{
    var config = new HotkeyConfig(logger);
    bool saved = config.TrySaveHotkey(mods, vk, out string? error);
    
    if (!saved)
    {
        logger.Warn($"Failed to save hotkey: {error}");
        MessageBox.Show($"Settings Error: {error}");
    }
}
catch (Exception ex)
{
    logger.Error("Hotkey config error", ex);
    MessageBox.Show("An unexpected error occurred");
}
finally
{
    config?.Dispose();
}
```

---

## Thread Safety

**HotkeyConfig** uses the same lock-based pattern as `AppLogger`:

- **Safe:** Reading from multiple threads
- **Safe:** Writing from single UI thread
- **Unsafe:** Concurrent writes (not supported)

Recommendation: Only call `TrySaveHotkey()` from UI thread.

---

## Version & Compatibility

- **API Version:** 1.2
- **.NET Target:** net8.0-windows
- **First Release:** v1.2.0
- **Backward Compatible:** v1.0 config (auto-migrates)

---

## See Also

- [FEATURES.md](./FEATURES.md) - Feature overview
- [MIGRATION.md](./MIGRATION.md) - Upgrade from v1.0
- [GlobalHotkey API](../v1.0/API.md#globalhot key) - v1.0 hotkey registration
- [AppLogger API](../v1.0/API.md#applogger) - Logging service
