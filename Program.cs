namespace WindowPin;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Single-instance guard: if already running, just exit.
        using var mutex = new System.Threading.Mutex(
            initiallyOwned: true,
            name: "WindowPin_SingleInstance",
            out bool createdNew);

        if (!createdNew)
        {
            MessageBox.Show(
                "Window Pin is already running.\nCheck the system tray.",
                "Window Pin",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using var log = new AppLogger();
        log.Info($"OS: {Environment.OSVersion}  CLR: {Environment.Version}");

        // Catch any unhandled UI-thread exceptions and log them before crashing.
        Application.ThreadException += (_, e) =>
        {
            log.Error("Unhandled UI thread exception", e.Exception);
            MessageBox.Show(
                $"Unexpected error:\n{e.Exception.Message}\n\nSee log for details:\n{AppLogger.LogPath}",
                "Window Pin – Fatal Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            Application.Exit();
        };
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        Application.Run(new TrayApp(log));
    }
}
