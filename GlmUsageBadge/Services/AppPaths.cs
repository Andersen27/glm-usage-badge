namespace GlmUsageBadge.Services;

internal static class AppPaths
{
    public static string AppDataDirectory { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlmUsageBadge");
}
