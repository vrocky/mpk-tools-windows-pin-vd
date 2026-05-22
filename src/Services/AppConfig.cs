using System.Text.Json;
using System.Text.Json.Serialization;

namespace WindowPin.Services;

internal sealed class AppConfig : IDisposable
{
    private static readonly string ConfigPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WindowPin",
        "config.json");

    private readonly AppLogger? _log;
    private readonly object _lock = new();
    private ConfigData _data;
    private bool _disposed;

    public AppConfig(AppLogger? log = null)
    {
        _log = log;
        _data = Load();
    }

    // ── Hotkey Configuration ──────────────────────────────────────────

    public (uint modifiers, uint vk) GetHotkey()
    {
        lock (_lock)
        {
            uint vk = StringToVirtualKey(_data.Hotkey.MainKey) ?? 0xC0; // Default to backtick
            return (StringToModifiers(_data.Hotkey.Modifiers), vk);
        }
    }

    public string GetHotkeyDescription() => _data.Hotkey.Description;

    public bool TrySaveHotkey(uint modifiers, uint vk, out string? error)
    {
        if (!IsValidModifiers(modifiers))
        {
            error = "Invalid modifier combination";
            return false;
        }

        if (!IsValidVirtualKey(vk))
        {
            error = "Invalid virtual key code";
            return false;
        }

        lock (_lock)
        {
            _data.Hotkey.Modifiers = ModifiersToString(modifiers);
            _data.Hotkey.MainKey = VirtualKeyToString(vk);
            _data.Hotkey.Description = BuildDescription(modifiers, vk);

            if (!SaveToDisk(out error))
                return false;

            _log?.Info($"Hotkey saved: {_data.Hotkey.Description}");
            return true;
        }
    }

    // ── Startup Configuration ─────────────────────────────────────────

    public bool IsAutoStartEnabled()
    {
        lock (_lock)
            return _data.Startup.AutoStartEnabled;
    }

    public void SetAutoStartEnabled(bool enabled)
    {
        lock (_lock)
        {
            _data.Startup.AutoStartEnabled = enabled;
            SaveToDisk(out _);
        }
    }

    public bool IsLaunchHidden()
    {
        lock (_lock)
            return _data.Startup.LaunchHidden;
    }

    public void SetLaunchHidden(bool hidden)
    {
        lock (_lock)
        {
            _data.Startup.LaunchHidden = hidden;
            SaveToDisk(out _);
        }
    }

    // ── Behavior Configuration ────────────────────────────────────────

    public bool IsCloseToTrayEnabled()
    {
        lock (_lock)
            return _data.Behavior.CloseToTray;
    }

    public void SetCloseToTrayEnabled(bool enabled)
    {
        lock (_lock)
        {
            _data.Behavior.CloseToTray = enabled;
            SaveToDisk(out _);
        }
    }

    public bool AreNotificationsEnabled()
    {
        lock (_lock)
            return _data.Behavior.ShowNotifications;
    }

    public void SetNotificationsEnabled(bool enabled)
    {
        lock (_lock)
        {
            _data.Behavior.ShowNotifications = enabled;
            SaveToDisk(out _);
        }
    }

    public bool IsAlwaysOnTop()
    {
        lock (_lock)
            return _data.Behavior.AlwaysOnTop;
    }

    public void SetAlwaysOnTop(bool onTop)
    {
        lock (_lock)
        {
            _data.Behavior.AlwaysOnTop = onTop;
            SaveToDisk(out _);
        }
    }

    // ── Reset & Validation ────────────────────────────────────────────

    public void ResetToDefaults()
    {
        lock (_lock)
        {
            _data = CreateDefaults();
            SaveToDisk(out _);
            _log?.Info("Settings reset to defaults");
        }
    }

    public static bool IsValidModifiers(uint modifiers)
    {
        const uint validBits = GlobalHotkey.MOD_CONTROL | GlobalHotkey.MOD_ALT |
                               GlobalHotkey.MOD_SHIFT | GlobalHotkey.MOD_WIN;
        return (modifiers & ~validBits) == 0;
    }

    public static bool IsValidVirtualKey(uint vk) => VirtualKeyMap.ContainsValue(vk);

    public static string VirtualKeyToString(uint vk)
    {
        foreach (var kvp in VirtualKeyMap)
        {
            if (kvp.Value == vk)
                return kvp.Key;
        }
        return $"0x{vk:X2}";
    }

    public static uint? StringToVirtualKey(string keyName)
    {
        if (VirtualKeyMap.TryGetValue(keyName, out uint vk))
            return vk;
        return null;
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed) return;
            _disposed = true;
        }
    }

    // ── Private Helpers ───────────────────────────────────────────────

    private ConfigData Load()
    {
        try
        {
            if (!File.Exists(ConfigPath))
            {
                var defaults = CreateDefaults();
                SaveToDisk(defaults);
                _log?.Info("Created default config.json");
                return defaults;
            }

            string json = File.ReadAllText(ConfigPath);
            var data = JsonSerializer.Deserialize<ConfigData>(json);

            if (data == null)
                throw new InvalidOperationException("Config deserialized to null");

            _log?.Info("Loaded config.json");
            return data;
        }
        catch (Exception ex)
        {
            _log?.Warn($"Failed to load config: {ex.Message}, using defaults");
            return CreateDefaults();
        }
    }

    private bool SaveToDisk(out string? error)
    {
        error = null;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            string json = JsonSerializer.Serialize(_data, options);
            File.WriteAllText(ConfigPath, json);
            return true;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            _log?.Warn($"Failed to save config: {ex.Message}");
            return false;
        }
    }

    private bool SaveToDisk(ConfigData data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath)!);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };

            string json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(ConfigPath, json);
            return true;
        }
        catch (Exception ex)
        {
            _log?.Warn($"Failed to save config: {ex.Message}");
            return false;
        }
    }

    private static ConfigData CreateDefaults() => new()
    {
        Hotkey = new()
        {
            Modifiers = new[] { "ctrl" },
            MainKey = "backtick",
            Description = "Ctrl+Backtick",
            Enabled = true
        },
        Startup = new()
        {
            AutoStartEnabled = false,
            LaunchHidden = false
        },
        Behavior = new()
        {
            CloseToTray = true,
            ShowNotifications = true,
            AlwaysOnTop = false
        },
        Version = "1.2"
    };

    private static string BuildDescription(uint modifiers, uint vk)
    {
        var parts = new List<string>();

        if ((modifiers & GlobalHotkey.MOD_CONTROL) != 0)
            parts.Add("Ctrl");
        if ((modifiers & GlobalHotkey.MOD_ALT) != 0)
            parts.Add("Alt");
        if ((modifiers & GlobalHotkey.MOD_SHIFT) != 0)
            parts.Add("Shift");
        if ((modifiers & GlobalHotkey.MOD_WIN) != 0)
            parts.Add("Win");

        parts.Add(VirtualKeyToString(vk));
        return string.Join("+", parts);
    }

    private static uint StringToModifiers(string[] modifiers)
    {
        uint result = 0;
        foreach (string mod in modifiers)
        {
            result |= mod.ToLower() switch
            {
                "ctrl" => GlobalHotkey.MOD_CONTROL,
                "alt" => GlobalHotkey.MOD_ALT,
                "shift" => GlobalHotkey.MOD_SHIFT,
                "win" => GlobalHotkey.MOD_WIN,
                _ => 0
            };
        }
        return result;
    }

    private static string[] ModifiersToString(uint modifiers)
    {
        var result = new List<string>();
        if ((modifiers & GlobalHotkey.MOD_CONTROL) != 0) result.Add("ctrl");
        if ((modifiers & GlobalHotkey.MOD_ALT) != 0) result.Add("alt");
        if ((modifiers & GlobalHotkey.MOD_SHIFT) != 0) result.Add("shift");
        if ((modifiers & GlobalHotkey.MOD_WIN) != 0) result.Add("win");
        return result.ToArray();
    }

    // ── Virtual Key Map ───────────────────────────────────────────────

    private static readonly Dictionary<string, uint> VirtualKeyMap = new(StringComparer.OrdinalIgnoreCase)
    {
        // Letters
        { "A", 0x41 }, { "B", 0x42 }, { "C", 0x43 }, { "D", 0x44 }, { "E", 0x45 },
        { "F", 0x46 }, { "G", 0x47 }, { "H", 0x48 }, { "I", 0x49 }, { "J", 0x4A },
        { "K", 0x4B }, { "L", 0x4C }, { "M", 0x4D }, { "N", 0x4E }, { "O", 0x4F },
        { "P", 0x50 }, { "Q", 0x51 }, { "R", 0x52 }, { "S", 0x53 }, { "T", 0x54 },
        { "U", 0x55 }, { "V", 0x56 }, { "W", 0x57 }, { "X", 0x58 }, { "Y", 0x59 },
        { "Z", 0x5A },

        // Numbers
        { "0", 0x30 }, { "1", 0x31 }, { "2", 0x32 }, { "3", 0x33 }, { "4", 0x34 },
        { "5", 0x35 }, { "6", 0x36 }, { "7", 0x37 }, { "8", 0x38 }, { "9", 0x39 },

        // Function keys
        { "F1", 0x70 }, { "F2", 0x71 }, { "F3", 0x72 }, { "F4", 0x73 }, { "F5", 0x74 },
        { "F6", 0x75 }, { "F7", 0x76 }, { "F8", 0x77 }, { "F9", 0x78 }, { "F10", 0x79 },
        { "F11", 0x7A }, { "F12", 0x7B },

        // Special keys
        { "Enter", 0x0D }, { "Escape", 0x1B }, { "Tab", 0x09 }, { "Space", 0x20 },
        { "Backspace", 0x08 }, { "Delete", 0x2E }, { "Insert", 0x2D },
        { "Home", 0x24 }, { "End", 0x23 }, { "PageUp", 0x21 }, { "PageDown", 0x22 },

        // Arrow keys
        { "Left", 0x25 }, { "Right", 0x27 }, { "Up", 0x26 }, { "Down", 0x28 },

        // OEM keys
        { "Backtick", 0xC0 }, { "Minus", 0xBD }, { "Equals", 0xBB },
        { "LeftBracket", 0xDB }, { "RightBracket", 0xDD }, { "Backslash", 0xDC },
        { "Semicolon", 0xBA }, { "Apostrophe", 0xDE },
        { "Comma", 0xBC }, { "Period", 0xBE }, { "Slash", 0xBF },
    };

    // ── Configuration Data Classes ────────────────────────────────────

    private class ConfigData
    {
        [JsonPropertyName("hotkey")]
        public HotkeySettings Hotkey { get; set; } = new();

        [JsonPropertyName("startup")]
        public StartupSettings Startup { get; set; } = new();

        [JsonPropertyName("behavior")]
        public BehaviorSettings Behavior { get; set; } = new();

        [JsonPropertyName("version")]
        public string Version { get; set; } = "1.2";
    }

    private class HotkeySettings
    {
        [JsonPropertyName("modifiers")]
        public string[] Modifiers { get; set; } = new[] { "ctrl" };

        [JsonPropertyName("mainKey")]
        public string MainKey { get; set; } = "backtick";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "Ctrl+Backtick";

        [JsonPropertyName("enabled")]
        public bool Enabled { get; set; } = true;
    }

    private class StartupSettings
    {
        [JsonPropertyName("autoStartEnabled")]
        public bool AutoStartEnabled { get; set; } = false;

        [JsonPropertyName("launchHidden")]
        public bool LaunchHidden { get; set; } = false;
    }

    private class BehaviorSettings
    {
        [JsonPropertyName("closeToTray")]
        public bool CloseToTray { get; set; } = true;

        [JsonPropertyName("showNotifications")]
        public bool ShowNotifications { get; set; } = true;

        [JsonPropertyName("alwaysOnTop")]
        public bool AlwaysOnTop { get; set; } = false;
    }
}
