using Microsoft.Win32;

namespace GlmUsageBadge.Services;

internal static class OpenWithWindows
{
    private const string Name = "GLM Usage Badge";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    // Task Manager keeps the state of its startup toggle here. An entry that starts with 02 or 06 is enabled,
    // anything else is disabled.
    private const string TaskManagerKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    private static readonly byte[] TaskManagerEnabled = [2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

    public static bool IsEnabled()
    {
        using var run = Registry.CurrentUser.OpenSubKey(RunKey);
        if (run?.GetValue(Name) is null) return false;

        using var taskManager = Registry.CurrentUser.OpenSubKey(TaskManagerKey);
        return taskManager?.GetValue(Name) is not byte[] { Length: > 0 } state || state[0] is 2 or 6;
    }

    public static void SetEnabled(bool enabled)
    {
        if (Environment.ProcessPath is not { } exePath) return;

        using var run = Registry.CurrentUser.CreateSubKey(RunKey, writable: true);
        if (!enabled)
        {
            run.DeleteValue(Name, throwOnMissingValue: false);
            return;
        }

        // The toggle state is written as well, so that an entry switched off in Task Manager really comes back.
        using var taskManager = Registry.CurrentUser.CreateSubKey(TaskManagerKey, writable: true);
        run.SetValue(Name, $"\"{exePath}\"");
        taskManager.SetValue(Name, TaskManagerEnabled);
    }

    // The exe has no fixed location, so a command that was registered for another location is brought up to date.
    public static void UpdateCommand()
    {
        if (Environment.ProcessPath is not { } exePath) return;

        var command = $"\"{exePath}\"";
        using var run = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
        if (run?.GetValue(Name) is string registered && registered != command) run.SetValue(Name, command);
    }
}
