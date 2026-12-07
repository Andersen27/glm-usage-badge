using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace GlmUsageBadge;

public static class Program
{
    [STAThread]
    private static void Main()
    {
        // A single-file app unpacks the Windows App SDK into AppContext.BaseDirectory at runtime. The runtime looks
        // there instead of next to the exe only when this variable is set before any WinRT code runs.
        Environment.SetEnvironmentVariable("MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY", AppContext.BaseDirectory);

        WinRT.ComWrappersSupport.InitializeComWrappers();
        Application.Start(p =>
        {
            var context = new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread());
            SynchronizationContext.SetSynchronizationContext(context);
            new App();
        });
    }
}
