using System.ComponentModel;
using GlmUsageBadge.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.Foundation;
using Windows.UI;

namespace GlmUsageBadge.Controls;

public sealed partial class BadgeControl : UserControl
{
    public const double IconWidth = 32;

    // Duration of the hosted window's width animation. It starts once the outgoing element has faded out,
    // so that nothing is clipped while the window shrinks or grows.
    public const double WidthAnimationMilliseconds = 110;

    private static readonly Duration FadeDuration = new(TimeSpan.FromMilliseconds(70));
    private static readonly TimeSpan WidthChangeDelay = TimeSpan.FromMilliseconds(60);

    // While the window animates, content aligned to its right edge lags a frame behind the window and looks
    // as if it slid in from the right, so the incoming element only fades in after the window has stopped.
    private static readonly TimeSpan IncomingFadeInDelay = TimeSpan.FromMilliseconds(60 + WidthAnimationMilliseconds + 20);

    private BadgeState? _state;
    private Storyboard? _indicatorsFade;
    private Storyboard? _iconFade;
    private readonly DispatcherTimer _widthChangeTimer = new() { Interval = WidthChangeDelay };
    private double _indicatorsWidth;

    public BadgeControl()
    {
        InitializeComponent();
        _widthChangeTimer.Tick += OnWidthChangeTimerTick;
        FiveHourIndicator.Accent = Color.FromArgb(0xFF, 0x40, 0x99, 0xFF);
        WeeklyIndicator.Accent = Color.FromArgb(0xFF, 0x46, 0xBF, 0x72);
    }

    public event EventHandler? PreferredWidthChanged;

    public double PreferredWidth => _state?.ShowsIcon == true ? IconWidth : _indicatorsWidth;

    public void Bind(BadgeState state)
    {
        _state = state;
        state.PropertyChanged += OnStateChanged;
        ApplyPresentation(animated: false);
        UpdateValues();
        UpdateIndicatorsWidth();
        UpdateToolTip();
    }

    public void Unbind()
    {
        if (_state is not null) _state.PropertyChanged -= OnStateChanged;
        _widthChangeTimer.Stop();
    }

    private void OnStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(BadgeState.ShowsIcon):
                ApplyPresentation(animated: true);
                UpdateToolTip();
                break;
            case nameof(BadgeState.FiveHourRemaining):
            case nameof(BadgeState.WeeklyRemaining):
            case nameof(BadgeState.IsStale):
                UpdateValues();
                UpdateToolTip();
                break;
        }
    }

    private void ApplyPresentation(bool animated)
    {
        var showIcon = _state?.ShowsIcon == true;
        _indicatorsFade?.Stop();
        _iconFade?.Stop();
        _widthChangeTimer.Stop();

        if (!animated)
        {
            IndicatorsPanel.Opacity = showIcon ? 0 : 1;
            BadgeIcon.Opacity = showIcon ? 1 : 0;
            PreferredWidthChanged?.Invoke(this, EventArgs.Empty);
            return;
        }

        if (showIcon)
        {
            StartFade(ref _indicatorsFade, IndicatorsPanel, to: 0, TimeSpan.Zero);
            StartFade(ref _iconFade, BadgeIcon, to: 1, IncomingFadeInDelay);
        }
        else
        {
            StartFade(ref _iconFade, BadgeIcon, to: 0, TimeSpan.Zero);
            StartFade(ref _indicatorsFade, IndicatorsPanel, to: 1, IncomingFadeInDelay);
        }

        _widthChangeTimer.Start();
    }

    private static void StartFade(ref Storyboard? running, UIElement element, double to, TimeSpan delay)
    {
        var from = element.Opacity;
        running?.Stop();
        element.Opacity = to;

        var animation = new DoubleAnimation
        {
            From = from,
            To = to,
            BeginTime = delay,
            Duration = FadeDuration,
            EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut },
        };
        Storyboard.SetTarget(animation, element);
        Storyboard.SetTargetProperty(animation, nameof(UIElement.Opacity));

        var storyboard = new Storyboard();
        storyboard.Children.Add(animation);
        storyboard.Begin();
        running = storyboard;
    }

    private void OnWidthChangeTimerTick(object? sender, object e)
    {
        _widthChangeTimer.Stop();
        PreferredWidthChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateIndicatorsWidth()
    {
        IndicatorsPanel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        _indicatorsWidth = IndicatorsPanel.DesiredSize.Width;
    }

    private void OnIndicatorsPanelSizeChanged(object sender, SizeChangedEventArgs e)
    {
        _indicatorsWidth = e.NewSize.Width;
        PreferredWidthChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateValues()
    {
        var stale = _state?.IsStale == true;
        FiveHourIndicator.Remaining = _state?.FiveHourRemaining;
        WeeklyIndicator.Remaining = _state?.WeeklyRemaining;
        FiveHourIndicator.IsStale = stale;
        WeeklyIndicator.IsStale = stale;
    }

    private void UpdateToolTip()
    {
        if (_state is null) return;

        const string prefix = "GLM Usage: ";
        var toolTip = _state.IsUnauthorized ? $"{prefix}Authorize"
            : _state.ShowsIcon ? $"{prefix}Disabled"
            : $"{prefix}5h - {FormatRemaining(_state.FiveHourRemaining)} · week - {FormatRemaining(_state.WeeklyRemaining)}";
        ToolTipService.SetToolTip(this, toolTip);
    }

    private static string FormatRemaining(int? remaining) => remaining is int percent ? $"{percent}%" : "No data";

    private void OnTapped(object sender, TappedRoutedEventArgs e)
    {
        if (_state is null) return;
        if (_state.IsUnauthorized) AuthorizeWindow.Show(_state);
        else _state.ToggleMode();
    }

    private void OnPointerEntered(object sender, PointerRoutedEventArgs e) => HoverHighlight.Opacity = 1;

    private void OnPointerExited(object sender, PointerRoutedEventArgs e) => HoverHighlight.Opacity = 0;

    private void OnMenuOpening(object sender, object e) =>
        OpenWithWindowsItem.Text = $"Open with Windows: {(OpenWithWindows.IsEnabled() ? "on" : "off")}";

    private void OnOpenWithWindowsClick(object sender, RoutedEventArgs e) =>
        OpenWithWindows.SetEnabled(!OpenWithWindows.IsEnabled());

    private void OnUnauthorizeClick(object sender, RoutedEventArgs e) => _state?.Unauthorize();

    private void OnExitClick(object sender, RoutedEventArgs e) => Environment.Exit(0);
}
