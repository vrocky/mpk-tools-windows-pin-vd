using Microsoft.Win32;

namespace WindowPin.Services;

internal sealed class StartupManager
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "WindowPin";

    public static bool IsAutoStartEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath);
            return key?.GetValue(AppName) != null;
        }
        catch
        {
            return false;
        }
    }

    public static bool TryEnableAutoStart(out string? error)
    {
        error = null;
        try
        {
            string exePath = GetExecutablePath();
            if (string.IsNullOrEmpty(exePath))
            {
                error = "Could not determine executable path";
                return false;
            }

            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
            if (key == null)
            {
                error = "Could not access registry";
                return false;
            }

            key.SetValue(AppName, exePath);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            error = "Permission denied - cannot modify registry";
            return false;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public static bool TryDisableAutoStart(out string? error)
    {
        error = null;
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
            if (key == null)
            {
                error = "Could not access registry";
                return false;
            }

            key.DeleteValue(AppName, throwOnMissingValue: false);
            return true;
        }
        catch (UnauthorizedAccessException)
        {
            error = "Permission denied - cannot modify registry";
            return false;
        }
        catch (Exception ex)
        {
            error = ex.Message;
            return false;
        }
    }

    public static string GetExecutablePath()
    {
        try
        {
            return System.Diagnostics.Process.GetCurrentProcess().MainModule?.FileName ?? string.Empty;
        }
        catch
        {
            return Application.ExecutablePath;
        }
    }
}
