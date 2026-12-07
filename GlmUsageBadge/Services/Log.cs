namespace GlmUsageBadge.Services;

internal static class Log
{
    private static readonly object SyncRoot = new();
    private static string LogFilePath => Path.Combine(AppPaths.AppDataDirectory, "log.txt");

    public static void Initialize()
    {
        lock (SyncRoot)
        {
            Directory.CreateDirectory(AppPaths.AppDataDirectory);
            File.WriteAllText(LogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} started{Environment.NewLine}");
        }
    }

    public static void Write(string message)
    {
        lock (SyncRoot)
        {
            Directory.CreateDirectory(AppPaths.AppDataDirectory);
            File.AppendAllText(LogFilePath, $"{DateTime.Now:HH:mm:ss.fff} {message}{Environment.NewLine}");
        }
    }
}
