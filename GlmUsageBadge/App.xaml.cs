using Deskband11Lib.WinUI;
using GlmUsageBadge.Services;
using Microsoft.UI.Xaml;

namespace GlmUsageBadge;

public partial class App : Application
{
    private const string InstanceMutexName = @"Local\GlmUsageBadge.B5D6E2F4-3A47-4C9E-9F10-7C1D2E3A4B58";

    // The mutex must stay referenced for the lifetime of the process, otherwise it gets collected and the lock is released.
    private static Mutex? s_instanceMutex;
    private static BadgeState? s_state;

    private MainWindow? _mainWindow;

    public App()
    {
        InitializeComponent();
        UnhandledException += (_, e) =>
        {
            Log.Write($"unhandled exception: {e.Exception}");
            // Staying alive without a window would keep the single-instance lock and block the next start.
            Environment.Exit(1);
        };
    }

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        s_instanceMutex = new Mutex(initiallyOwned: true, InstanceMutexName, out bool createdNew);
        if (!createdNew)
        {
            Environment.Exit(0);
            return;
        }

        Log.Initialize();
        OpenWithWindows.UpdateCommand();
        s_state = new BadgeState(SettingsStore.LoadMode(), isUnauthorized: ApiKeyStore.Load() is null);
        var poller = new Poller(s_state);
        poller.SetRunning(s_state.Polls);

        await ShowMainWindowAsync();
    }

    private async Task ShowMainWindowAsync()
    {
        var window = new MainWindow(s_state!);
        _mainWindow = window;
        window.TaskbarContentHost.TaskbarWindowRecreationRequired += OnTaskbarWindowRecreationRequired;

        await window.TaskbarContentHost.AttachWhenLayoutReadyAsync();
        window.Activate();
    }

    // The hosted window is destroyed when Explorer restarts, the monitor is disconnected, or the system DPI changes,
    // so a new window has to be created and attached to the new taskbar. The app state outlives every window.
    private async void OnTaskbarWindowRecreationRequired(object? sender, EventArgs e)
    {
        var oldWindow = _mainWindow;
        Log.Write("taskbar window recreation required");
        if (oldWindow is not null)
        {
            // The old badge lives on until the new window is attached, and a width change on it would refresh a disposed host.
            oldWindow.DetachContent();
            _mainWindow = null;
        }

        // Wait for the taskbar to be ready before recreating the main window.
        await Task.Delay(1000);
        await ShowMainWindowAsync();

        if (oldWindow?.IsWindowAlive() == true) oldWindow.Close();
    }
}
