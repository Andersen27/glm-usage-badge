namespace GlmUsageBadge.Services;

internal static class SettingsStore
{
    private static string ModeFilePath => Path.Combine(AppPaths.AppDataDirectory, "mode.txt");

    public static BadgeMode LoadMode()
    {
        return File.Exists(ModeFilePath) && File.ReadAllText(ModeFilePath) == nameof(BadgeMode.Icon) ? BadgeMode.Icon : BadgeMode.Indicators;
    }

    public static void SaveMode(BadgeMode mode)
    {
        Directory.CreateDirectory(AppPaths.AppDataDirectory);
        File.WriteAllText(ModeFilePath, mode.ToString());
    }
}
