using Deskband11Lib.Core;
using Deskband11Lib.WinUI;
using GlmUsageBadge.Controls;
using Microsoft.UI.Xaml;

namespace GlmUsageBadge;

public sealed partial class MainWindow : Window
{
    private readonly TaskbarContentHostOptions _options;

    public MainWindow(BadgeState state)
    {
        InitializeComponent();
        Badge.Bind(state);

        _options = new TaskbarContentHostOptions
        {
            Placement = TaskbarContentPlacement.BeforeNotificationArea,
            PreferredWidth = Badge.PreferredWidth,
            LayoutAnimationDuration = BadgeControl.WidthAnimationMilliseconds,
        };
        TaskbarContentHost = new TaskbarContentHost(this, Badge, _options);
        Badge.PreferredWidthChanged += OnPreferredWidthChanged;
    }

    public TaskbarContentHost TaskbarContentHost { get; }

    private void OnPreferredWidthChanged(object? sender, EventArgs e)
    {
        _options.PreferredWidth = Badge.PreferredWidth;
        TaskbarContentHost.RefreshLayout();
    }

    public void DetachContent()
    {
        Badge.PreferredWidthChanged -= OnPreferredWidthChanged;
        Badge.Unbind();
        TaskbarContentHost.Dispose();
    }

    private void OnWindowClosed(object sender, WindowEventArgs e) => DetachContent();
}
