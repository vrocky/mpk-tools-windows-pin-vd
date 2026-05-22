using System.Text;

namespace WindowPin.Services;

/// <summary>
/// Simple thread-safe file logger.
/// Writes to %LOCALAPPDATA%\WindowPin\windowpin.log.
/// Rotates the file when it exceeds <see cref="MaxFileSizeBytes"/>.
/// </summary>
internal sealed class AppLogger : IDisposable
{
    public static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WindowPin",
        "windowpin.log");

    private const long MaxFileSizeBytes = 1 * 1024 * 1024; // 1 MB

    private readonly StreamWriter _writer;
    private readonly object       _lock = new();
    private bool                  _disposed;

    public AppLogger()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
        RotateIfNeeded();

        var fs = new FileStream(LogPath, FileMode.Append, FileAccess.Write,
                                FileShare.Read, 4096, FileOptions.WriteThrough);
        _writer = new StreamWriter(fs, Encoding.UTF8, leaveOpen: false)
        {
            AutoFlush = true,
        };

        Write("INFO", "─── WindowPin started ───────────────────────────────");
        Write("INFO", $"Log: {LogPath}");
    }

    // ── Public API ────────────────────────────────────────────────────────────

    public void Info(string message)  => Write("INFO ", message);
    public void Warn(string message)  => Write("WARN ", message);
    public void Error(string message) => Write("ERROR", message);
    public void Error(string message, Exception ex)
        => Write("ERROR", $"{message} → {ex.GetType().Name}: {ex.Message}");

    /// <summary>Opens the log file in the default text viewer.</summary>
    public static void OpenLogFile()
    {
        if (!File.Exists(LogPath))
        {
            MessageBox.Show("No log file found yet.", "Window Pin",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = LogPath,
            UseShellExecute = true,
        });
    }

    // ── Internals ─────────────────────────────────────────────────────────────

    private void Write(string level, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";
        lock (_lock)
        {
            if (_disposed) return;
            _writer.WriteLine(line);
        }
    }

    private static void RotateIfNeeded()
    {
        if (!File.Exists(LogPath)) return;
        if (new FileInfo(LogPath).Length < MaxFileSizeBytes) return;

        string archive = Path.ChangeExtension(LogPath, ".old.log");
        File.Copy(LogPath, archive, overwrite: true);
        File.Delete(LogPath);
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed) return;
            _disposed = true;
            Write("INFO", "─── WindowPin stopped ───────────────────────────────");
            _writer.Dispose();
        }
    }
}
