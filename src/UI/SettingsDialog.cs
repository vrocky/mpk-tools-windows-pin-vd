using WindowPin.Services;

namespace WindowPin.UI;

internal sealed class SettingsDialog : Form
{
    private readonly AppConfig _config;
    private readonly AppLogger _log;

    private TabControl _tabControl = null!;
    private TabPage _hotkeyTab = null!;
    private TabPage _startupTab = null!;
    private TabPage _behaviorTab = null!;

    // Hotkey tab controls
    private CheckBox _chkCtrl = null!;
    private CheckBox _chkAlt = null!;
    private CheckBox _chkShift = null!;
    private CheckBox _chkWin = null!;
    private ComboBox _cmbMainKey = null!;
    private Label _lblCurrentHotkey = null!;
    private Button _btnResetHotkey = null!;

    // Startup tab controls
    private CheckBox _chkAutoStart = null!;
    private CheckBox _chkLaunchHidden = null!;
    private Label _lblAutoStartInfo = null!;

    // Behavior tab controls
    private CheckBox _chkCloseToTray = null!;
    private CheckBox _chkNotifications = null!;
    private CheckBox _chkAlwaysOnTop = null!;

    // Dialog buttons
    private Button _btnApply = null!;
    private Button _btnCancel = null!;
    private Button _btnReset = null!;
    private Button _btnViewLog = null!;
    private Label _lblError = null!;

    public SettingsDialog(AppConfig config, AppLogger log)
    {
        _config = config;
        _log = log;

        InitializeComponent();
        LoadSettings();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "WindowPin Settings";
        Size = new Size(500, 450);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        // Error label
        _lblError = new Label
        {
            Dock = DockStyle.Top,
            Height = 40,
            ForeColor = Color.Red,
            AutoSize = false,
            Padding = new Padding(10),
            Visible = false
        };
        Controls.Add(_lblError);

        // Tab control
        _tabControl = new TabControl
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10)
        };

        _hotkeyTab = CreateHotkeyTab();
        _startupTab = CreateStartupTab();
        _behaviorTab = CreateBehaviorTab();

        _tabControl.TabPages.Add(_hotkeyTab);
        _tabControl.TabPages.Add(_startupTab);
        _tabControl.TabPages.Add(_behaviorTab);

        Controls.Add(_tabControl);

        // Button panel
        var buttonPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            Padding = new Padding(10)
        };

        _btnApply = new Button
        {
            Text = "Apply",
            DialogResult = DialogResult.OK,
            Width = 80
        };
        _btnApply.Click += (_, _) => ApplySettings();

        _btnCancel = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Width = 80,
            Left = _btnApply.Right + 10
        };

        _btnReset = new Button
        {
            Text = "Reset to Defaults",
            Width = 120,
            Left = _btnCancel.Right + 10
        };
        _btnReset.Click += (_, _) => ResetToDefaults();

        _btnViewLog = new Button
        {
            Text = "View Log",
            Width = 80,
            Left = _btnReset.Right + 10
        };
        _btnViewLog.Click += (_, _) => AppLogger.OpenLogFile();

        buttonPanel.Controls.Add(_btnApply);
        buttonPanel.Controls.Add(_btnCancel);
        buttonPanel.Controls.Add(_btnReset);
        buttonPanel.Controls.Add(_btnViewLog);

        Controls.Add(buttonPanel);

        ResumeLayout(false);
    }

    private TabPage CreateHotkeyTab()
    {
        var tab = new TabPage("Hotkey");
        var y = 20;

        var lblInfo = new Label
        {
            Text = "Customize your hotkey combination:",
            Left = 20,
            Top = y,
            Width = 400,
            Height = 30
        };
        tab.Controls.Add(lblInfo);
        y += 40;

        // Modifier checkboxes
        var lblModifiers = new Label
        {
            Text = "Modifiers:",
            Left = 20,
            Top = y,
            Width = 80,
            Height = 20
        };
        tab.Controls.Add(lblModifiers);

        _chkCtrl = new CheckBox { Text = "Ctrl", Left = 120, Top = y, Width = 60, Height = 20 };
        _chkAlt = new CheckBox { Text = "Alt", Left = 190, Top = y, Width = 60, Height = 20 };
        _chkShift = new CheckBox { Text = "Shift", Left = 260, Top = y, Width = 60, Height = 20 };
        _chkWin = new CheckBox { Text = "Win", Left = 330, Top = y, Width = 60, Height = 20 };

        tab.Controls.Add(_chkCtrl);
        tab.Controls.Add(_chkAlt);
        tab.Controls.Add(_chkShift);
        tab.Controls.Add(_chkWin);
        y += 30;

        // Main key
        var lblKey = new Label
        {
            Text = "Main Key:",
            Left = 20,
            Top = y,
            Width = 80,
            Height = 20
        };
        tab.Controls.Add(lblKey);

        _cmbMainKey = new ComboBox
        {
            Left = 120,
            Top = y,
            Width = 270,
            Height = 20,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        PopulateKeyDropdown();
        tab.Controls.Add(_cmbMainKey);
        y += 35;

        // Current hotkey display
        _lblCurrentHotkey = new Label
        {
            Text = "Current: Ctrl+Backtick",
            Left = 20,
            Top = y,
            Width = 370,
            Height = 30,
            BorderStyle = BorderStyle.FixedSingle,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(5)
        };
        tab.Controls.Add(_lblCurrentHotkey);
        y += 40;

        _btnResetHotkey = new Button
        {
            Text = "Reset Hotkey to Default",
            Left = 20,
            Top = y,
            Width = 150,
            Height = 25
        };
        _btnResetHotkey.Click += (_, _) =>
        {
            _chkCtrl.Checked = true;
            _chkAlt.Checked = false;
            _chkShift.Checked = false;
            _chkWin.Checked = false;
            _cmbMainKey.SelectedIndex = _cmbMainKey.FindString("Backtick");
        };
        tab.Controls.Add(_btnResetHotkey);

        return tab;
    }

    private TabPage CreateStartupTab()
    {
        var tab = new TabPage("Startup");
        var y = 20;

        var lblInfo = new Label
        {
            Text = "Configure how the application starts:",
            Left = 20,
            Top = y,
            Width = 400,
            Height = 30
        };
        tab.Controls.Add(lblInfo);
        y += 40;

        _chkAutoStart = new CheckBox
        {
            Text = "Auto-start on Windows login",
            Left = 20,
            Top = y,
            Width = 300,
            Height = 25,
            AutoSize = false
        };
        _chkAutoStart.CheckedChanged += (_, _) =>
        {
            _chkLaunchHidden.Enabled = _chkAutoStart.Checked;
        };
        tab.Controls.Add(_chkAutoStart);
        y += 35;

        _chkLaunchHidden = new CheckBox
        {
            Text = "Launch hidden to system tray",
            Left = 40,
            Top = y,
            Width = 300,
            Height = 25,
            AutoSize = false
        };
        tab.Controls.Add(_chkLaunchHidden);
        y += 35;

        _lblAutoStartInfo = new Label
        {
            Text = "When auto-start is enabled, WindowPin will launch automatically when you log in.\n" +
                   "If 'Launch hidden' is checked, it will minimize to the system tray.",
            Left = 20,
            Top = y,
            Width = 420,
            Height = 80,
            AutoSize = false
        };
        tab.Controls.Add(_lblAutoStartInfo);

        return tab;
    }

    private TabPage CreateBehaviorTab()
    {
        var tab = new TabPage("Behavior");
        var y = 20;

        var lblInfo = new Label
        {
            Text = "Customize application behavior:",
            Left = 20,
            Top = y,
            Width = 400,
            Height = 30
        };
        tab.Controls.Add(lblInfo);
        y += 40;

        _chkCloseToTray = new CheckBox
        {
            Text = "Minimize to tray when closing (instead of exit)",
            Left = 20,
            Top = y,
            Width = 350,
            Height = 25,
            AutoSize = false
        };
        tab.Controls.Add(_chkCloseToTray);
        y += 35;

        _chkNotifications = new CheckBox
        {
            Text = "Show balloon notifications",
            Left = 20,
            Top = y,
            Width = 350,
            Height = 25,
            AutoSize = false
        };
        tab.Controls.Add(_chkNotifications);
        y += 35;

        _chkAlwaysOnTop = new CheckBox
        {
            Text = "Always on top",
            Left = 20,
            Top = y,
            Width = 350,
            Height = 25,
            AutoSize = false
        };
        tab.Controls.Add(_chkAlwaysOnTop);
        y += 35;

        var lblBehaviorInfo = new Label
        {
            Text = "These settings affect how WindowPin behaves while running.",
            Left = 20,
            Top = y,
            Width = 420,
            Height = 60,
            AutoSize = false
        };
        tab.Controls.Add(lblBehaviorInfo);

        return tab;
    }

    private void PopulateKeyDropdown()
    {
        var keys = new[]
        {
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
            "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
            "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12",
            "Backtick", "Minus", "Equals",
            "LeftBracket", "RightBracket", "Backslash",
            "Semicolon", "Apostrophe",
            "Comma", "Period", "Slash",
            "Enter", "Escape", "Tab", "Space", "Backspace", "Delete", "Insert",
            "Home", "End", "PageUp", "PageDown",
            "Left", "Right", "Up", "Down"
        };

        foreach (var key in keys)
        {
            _cmbMainKey.Items.Add(key);
        }
    }

    private void LoadSettings()
    {
        var (modifiers, vk) = _config.GetHotkey();

        _chkCtrl.Checked = (modifiers & GlobalHotkey.MOD_CONTROL) != 0;
        _chkAlt.Checked = (modifiers & GlobalHotkey.MOD_ALT) != 0;
        _chkShift.Checked = (modifiers & GlobalHotkey.MOD_SHIFT) != 0;
        _chkWin.Checked = (modifiers & GlobalHotkey.MOD_WIN) != 0;

        string keyName = AppConfig.VirtualKeyToString(vk);
        _cmbMainKey.SelectedIndex = Math.Max(0, _cmbMainKey.FindString(keyName));
        _lblCurrentHotkey.Text = $"Current: {_config.GetHotkeyDescription()}";

        _chkAutoStart.Checked = _config.IsAutoStartEnabled();
        _chkLaunchHidden.Checked = _config.IsLaunchHidden();
        _chkLaunchHidden.Enabled = _chkAutoStart.Checked;

        _chkCloseToTray.Checked = _config.IsCloseToTrayEnabled();
        _chkNotifications.Checked = _config.AreNotificationsEnabled();
        _chkAlwaysOnTop.Checked = _config.IsAlwaysOnTop();
    }

    private void ApplySettings()
    {
        _lblError.Visible = false;
        _lblError.Text = string.Empty;

        // Validate hotkey
        uint modifiers = 0;
        if (_chkCtrl.Checked) modifiers |= GlobalHotkey.MOD_CONTROL;
        if (_chkAlt.Checked) modifiers |= GlobalHotkey.MOD_ALT;
        if (_chkShift.Checked) modifiers |= GlobalHotkey.MOD_SHIFT;
        if (_chkWin.Checked) modifiers |= GlobalHotkey.MOD_WIN;

        if (_cmbMainKey.SelectedItem == null)
        {
            ShowError("Please select a main key");
            return;
        }

        string keyName = _cmbMainKey.SelectedItem.ToString()!;
        uint? vkNullable = AppConfig.StringToVirtualKey(keyName);

        if (!vkNullable.HasValue)
        {
            ShowError("Invalid key selected");
            return;
        }

        uint vk = vkNullable.Value;

        // Save hotkey
        if (!_config.TrySaveHotkey(modifiers, vk, out string? hotkeyError))
        {
            ShowError($"Hotkey error: {hotkeyError}");
            return;
        }

        // Save startup settings
        _config.SetAutoStartEnabled(_chkAutoStart.Checked);
        _config.SetLaunchHidden(_chkLaunchHidden.Checked);

        // Handle auto-start registry
        if (_chkAutoStart.Checked)
        {
            if (!StartupManager.TryEnableAutoStart(out string? regError))
            {
                _log.Warn($"Failed to enable auto-start: {regError}");
                ShowError($"Could not enable auto-start: {regError}");
                return;
            }
            _log.Info("Auto-start enabled in registry");
        }
        else
        {
            if (!StartupManager.TryDisableAutoStart(out string? regError))
            {
                _log.Warn($"Failed to disable auto-start: {regError}");
                ShowError($"Could not disable auto-start: {regError}");
                return;
            }
            _log.Info("Auto-start disabled in registry");
        }

        // Save behavior settings
        _config.SetCloseToTrayEnabled(_chkCloseToTray.Checked);
        _config.SetNotificationsEnabled(_chkNotifications.Checked);
        _config.SetAlwaysOnTop(_chkAlwaysOnTop.Checked);

        _log.Info("All settings saved successfully");

        MessageBox.Show(
            "Settings saved successfully!\n\n" +
            "Note: Some changes may require restarting the application.",
            "Settings",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ResetToDefaults()
    {
        var result = MessageBox.Show(
            "Reset all settings to defaults?",
            "Confirm Reset",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            _config.ResetToDefaults();
            _log.Info("Settings reset to defaults");
            LoadSettings();

            // Also disable auto-start when resetting
            StartupManager.TryDisableAutoStart(out _);

            MessageBox.Show(
                "Settings reset to defaults.",
                "Reset Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }

    private void ShowError(string message)
    {
        _lblError.Text = message;
        _lblError.Visible = true;
    }
}
