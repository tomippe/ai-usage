using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using AIUsage.Windows.Services;

namespace AIUsage.Windows;

public partial class App : Application
{
    private const string InstanceMutexName = @"Local\AIUsage_9N4C1P9HZ3VV";
    private const int ShowWindowRestore = 9;
    private const uint SetWindowPosNoMove = 0x0002;
    private const uint SetWindowPosNoSize = 0x0001;
    private const uint SetWindowPosShowWindow = 0x0040;
    private static readonly IntPtr TopmostWindow = new(-1);
    private Mutex? _instanceMutex;
    private bool _ownsInstanceMutex;

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string? className, string? windowName);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(IntPtr window, int command);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr window);

    protected override void OnStartup(StartupEventArgs e)
    {
        Settings.Load();

        if (e.Args.Contains("--claude-statusline", StringComparer.OrdinalIgnoreCase))
        {
            ClaudeUsageClient.ConsumeStatusLineInput();
            Shutdown();
            return;
        }

        base.OnStartup(e);
        DispatcherUnhandledException += (_, args) => AppLog.Error("WPF dispatcher exception", args.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception error) AppLog.Error("Unhandled process exception", error);
        };
        _instanceMutex = new Mutex(true, InstanceMutexName, out _ownsInstanceMutex);
        if (!_ownsInstanceMutex)
        {
            ActivateExistingWindow();
            Shutdown();
            return;
        }

        AppLog.Info("Application started");
        WindowsTheme.Apply(this);
        ClaudeUsageClient.InstallStatusLineIfAvailable(Environment.ProcessPath ?? "AIUsage.exe");
        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_ownsInstanceMutex)
        {
            try { _instanceMutex?.ReleaseMutex(); }
            catch (ApplicationException) { }
        }
        _instanceMutex?.Dispose();
        base.OnExit(e);
    }

    public bool ReleaseInstanceMutexForRestart()
    {
        if (!_ownsInstanceMutex) return false;
        try
        {
            _instanceMutex?.ReleaseMutex();
            _ownsInstanceMutex = false;
            return true;
        }
        catch (Exception error)
        {
            AppLog.Error("Could not release the single-instance lock for restart", error);
            return false;
        }
    }

    public void ReacquireInstanceMutexAfterFailedRestart()
    {
        if (_ownsInstanceMutex || _instanceMutex is null) return;
        try { _ownsInstanceMutex = _instanceMutex.WaitOne(0); }
        catch (AbandonedMutexException) { _ownsInstanceMutex = true; }
    }

    private static void ActivateExistingWindow()
    {
        // The first process may still be creating its HWND when Start launches a
        // second copy. Give it a short window to finish startup before exiting.
        for (var attempt = 0; attempt < 20; attempt++)
        {
            var window = FindWindow(null, "AI Usage");
            if (window != IntPtr.Zero)
            {
                ShowWindowAsync(window, ShowWindowRestore);
                SetWindowPos(window, TopmostWindow, 0, 0, 0, 0,
                    SetWindowPosNoMove | SetWindowPosNoSize | SetWindowPosShowWindow);
                SetForegroundWindow(window);
                AppLog.Info("Existing window activated from a second launch");
                return;
            }
            Thread.Sleep(100);
        }

        AppLog.Info("Second launch found an existing process but no window handle");
    }
}
