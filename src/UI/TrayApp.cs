using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using WindowPin.Services;

namespace WindowPin.UI;

/// <summary>
/// Invisible message-pump form that hosts the system-tray icon and the
/// global hotkey. Supports customizable hotkey and minimize-to-tray behavior.
/// </summary>
internal sealed class TrayApp : Form
{
    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

    private readonly NotifyIcon              _trayIcon;
    private readonly VirtualDesktopPinHelper _pin;
    private readonly AppLogger               _log;
    private readonly AppConfig               _config;
    private          GlobalHotkey?           _hotkey;
    private          bool                    _isClosing;

    private readonly Icon _iconPinned;
    private readonly Icon _iconUnpinned;

    public TrayApp(AppLogger log)
    {
        _log = log;
        _config = new AppConfig(_log);
        _isClosing = false;

        Text            = "WindowPin";
        ShowInTaskbar   = false;
        WindowState     = FormWindowState.Minimized;
        FormBorderStyle = FormBorderStyle.None;
        Opacity         = 0;
        Size            = new Size(1, 1);

        _iconPinned   = BuildPinIcon(pinned: true);
        _iconUnpinned = BuildPinIcon(pinned: false);

        try
        {
            _pin = new VirtualDesktopPinHelper(_log);
            _log.Info("VirtualDesktopPinHelper initialised (COM objects acquired).");
        }
        catch (Exception ex)
        {
            _log.Error("Failed to initialise VirtualDesktopPinHelper", ex);
            throw;
        }

        string hotkeyDesc = _config.GetHotkeyDescription();
        _trayIcon = new NotifyIcon
        {
            Icon             = _iconUnpinned,
            Text             = $"Window Pin  -  {hotkeyDesc} to toggle",
            Visible          = true,
            ContextMenuStrip = BuildContextMenu(),
        };

        _trayIcon.DoubleClick += (_, _) => TogglePinForeground();

        _log.Info($"Tray icon created. Hotkey: {hotkeyDesc}");
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Visible = false;

        try
        {
            var (modifiers, vk) = _config.GetHotkey();
            _hotkey = new GlobalHotkey(
                hwnd:      Handle,
                id:        1,
                modifiers: modifiers,
                vk:        vk);

            _hotkey.HotkeyPressed += (_, _) => TogglePinForeground();
            _log.Info($"Global hotkey registered: {_config.GetHotkeyDescription()}");
        }
        catch (InvalidOperationException ex)
        {
            string hotkey = _config.GetHotkeyDescription();
            _log.Warn($"Could not register {hotkey} hotkey: {ex.Message}. Tray/menu still available.");
            MessageBox.Show(
                $"Could not register {hotkey} hotkey:\n{ex.Message}\n\n" +
                "Use the tray icon or right-click menu instead.",
                "Window Pin - Hotkey Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    protected override void WndProc(ref Message m)
    {
        _hotkey?.ProcessMessage(ref m);
        base.WndProc(ref m);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Minimize to tray unless explicitly closing
        if (!_isClosing && _config.IsCloseToTrayEnabled())
        {
            e.Cancel = true;
            WindowState = FormWindowState.Minimized;
            Visible = false;

            if (_config.AreNotificationsEnabled())
            {
                _trayIcon.ShowBalloonTip(
                    timeout: 2000,
                    tipTitle: "Window Pin",
                    tipText: "Minimized to system tray. Click to restore.",
                    tipIcon: ToolTipIcon.Info);
            }

            _log.Info("Window minimized to tray");
            return;
        }

        // Actual close
        _log.Info("Application closing.");
        _hotkey?.Dispose();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        _iconPinned.Dispose();
        _iconUnpinned.Dispose();
        _config.Dispose();
        _log.Dispose();
        base.OnFormClosing(e);
    }

    private void TogglePinForeground()
    {
        try
        {
            IntPtr hwnd = GetForegroundWindow();

            if (hwnd == IntPtr.Zero || hwnd == Handle)
            {
                _log.Info("TogglePin skipped: no valid foreground window.");
                return;
            }

            string title = GetWindowTitle(hwnd);
            _log.Info($"TogglePin requested → HWND=0x{hwnd:X}  Title=\"{title}\"");

            bool nowPinned = _pin.TogglePinWindow(hwnd);

            string state = nowPinned ? "PINNED (all desktops)" : "UNPINNED (own desktop)";
            _log.Info($"TogglePin result     → HWND=0x{hwnd:X}  State={state}  Title=\"{title}\"");

            _trayIcon.Icon = nowPinned ? _iconPinned : _iconUnpinned;
            _trayIcon.Text = nowPinned
                ? $"Window Pin  –  [{TruncateTitle(title, 40)}] pinned"
                : "Window Pin  –  Ctrl+` to toggle";

            _trayIcon.ShowBalloonTip(
                timeout: 2000,
                tipTitle: "Window Pin",
                tipText:  nowPinned
                    ? $"Pinned to all desktops:\n{title}"
                    : $"Back to own desktop:\n{title}",
                tipIcon: ToolTipIcon.Info);
        }
        catch (Exception ex)
        {
            _log.Error("TogglePin failed", ex);
            MessageBox.Show(
                $"Failed to toggle pin:\n{ex.Message}",
                "Window Pin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private static string GetWindowTitle(IntPtr hwnd)
    {
        var sb = new StringBuilder(256);
        GetWindowText(hwnd, sb, sb.Capacity);
        return sb.ToString();
    }

    private static string TruncateTitle(string title, int max)
        => title.Length <= max ? title : title[..max] + "…";

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();

        string hotkey = _config.GetHotkeyDescription();
        var pinItem = new ToolStripMenuItem($"Pin / Unpin active window  ({hotkey})");
        pinItem.Click += (_, _) => TogglePinForeground();
        menu.Items.Add(pinItem);

        menu.Items.Add(new ToolStripSeparator());

        var settingsItem = new ToolStripMenuItem("Settings...");
        settingsItem.Click += (_, _) => ShowSettings();
        menu.Items.Add(settingsItem);

        menu.Items.Add(new ToolStripSeparator());

        var logItem = new ToolStripMenuItem("Open Log File");
        logItem.Click += (_, _) => AppLogger.OpenLogFile();
        menu.Items.Add(logItem);

        menu.Items.Add(new ToolStripSeparator());

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) => ForceExit();
        menu.Items.Add(exitItem);

        return menu;
    }

    private void ShowSettings()
    {
        var dialog = new SettingsDialog(_config, _log);
        dialog.ShowDialog();
    }

    private void ForceExit()
    {
        _isClosing = true;
        Application.Exit();
    }

    private static Icon BuildPinIcon(bool pinned)
    {
        using var bmp = new Bitmap(16, 16);
        using var g   = Graphics.FromImage(bmp);

        g.Clear(Color.Transparent);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (pinned)
        {
            using var headBrush = new SolidBrush(Color.FromArgb(0, 120, 215));
            using var shaftBrush = new SolidBrush(Color.FromArgb(0, 80, 160));

            g.FillEllipse(headBrush, 3, 1, 10, 10);
            g.FillRectangle(shaftBrush, 7, 10, 2, 5);
        }
        else
        {
            using var headPen  = new Pen(Color.FromArgb(140, 140, 140), 1.5f);
            using var shaftPen = new Pen(Color.FromArgb(140, 140, 140), 1.5f);

            g.DrawEllipse(headPen, 3, 1, 10, 10);
            g.DrawLine(shaftPen, 8, 11, 8, 15);
        }

        IntPtr hIcon = bmp.GetHicon();
        try
        {
            return (Icon)Icon.FromHandle(hIcon).Clone();
        }
        finally
        {
            DestroyIcon(hIcon);
        }
    }
}
