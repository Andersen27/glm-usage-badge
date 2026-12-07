using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.Foundation;
using Windows.UI;

namespace GlmUsageBadge.Controls;

public sealed partial class Indicator : UserControl
{
    private const double Size = 16;
    private const double StrokeThickness = 3;
    private const double Radius = (Size - StrokeThickness) / 2;

    private static readonly Duration ColorFadeDuration = new(TimeSpan.FromMilliseconds(200));

    private static readonly Color TrackDark = Color.FromArgb(0x26, 0xFF, 0xFF, 0xFF);
    private static readonly Color TrackLight = Color.FromArgb(0x1F, 0x00, 0x00, 0x00);
    private static readonly Color StaleFillDark = Color.FromArgb(0xFF, 0x9E, 0x9E, 0x9E);
    private static readonly Color StaleFillLight = Color.FromArgb(0xFF, 0x5D, 0x5D, 0x5D);
    private static readonly Color StaleTrackDark = Color.FromArgb(0x4D, 0xFF, 0xFF, 0xFF);
    private static readonly Color StaleTrackLight = Color.FromArgb(0x3D, 0x00, 0x00, 0x00);

    private readonly SolidColorBrush _arcBrush = new();
    private readonly SolidColorBrush _trackBrush = new();
    private Storyboard? _colorFade;
    private Color _accent;
    private int? _remaining;
    private bool _isStale;

    public Indicator()
    {
        InitializeComponent();
        RingBox.Width = Size;
        RingBox.Height = Size;
        Arc.Stroke = _arcBrush;
        Track.Stroke = _trackBrush;
        Arc.StrokeThickness = StrokeThickness;
        Track.StrokeThickness = StrokeThickness;
        ActualThemeChanged += (_, _) => ApplyColors(animated: false);
    }

    public Color Accent
    {
        get => _accent;
        set
        {
            _accent = value;
            ApplyColors(animated: false);
        }
    }

    public int? Remaining
    {
        get => _remaining;
        set
        {
            _remaining = value;
            if (value is int percent)
            {
                ValueText.Text = $"{percent}%";
                Arc.Data = percent > 0 ? CreateArc(percent * 3.6) : null;
            }
            else
            {
                ValueText.Text = "—";
                Arc.Data = null;
            }
        }
    }

    public bool IsStale
    {
        get => _isStale;
        set
        {
            if (_isStale == value) return;
            _isStale = value;
            ApplyColors(animated: true);
        }
    }

    private void ApplyColors(bool animated)
    {
        var dark = ActualTheme == ElementTheme.Dark;
        var fill = _isStale ? (dark ? StaleFillDark : StaleFillLight) : _accent;
        var track = _isStale ? (dark ? StaleTrackDark : StaleTrackLight) : dark ? TrackDark : TrackLight;

        var fromFill = _arcBrush.Color;
        var fromTrack = _trackBrush.Color;
        _colorFade?.Stop();
        _arcBrush.Color = fill;
        _trackBrush.Color = track;

        if (!animated) return;

        var storyboard = new Storyboard();
        storyboard.Children.Add(CreateColorFade(_arcBrush, fromFill, fill));
        storyboard.Children.Add(CreateColorFade(_trackBrush, fromTrack, track));
        storyboard.Begin();
        _colorFade = storyboard;
    }

    private static ColorAnimation CreateColorFade(SolidColorBrush brush, Color from, Color to)
    {
        var animation = new ColorAnimation
        {
            From = from,
            To = to,
            Duration = ColorFadeDuration,
            EasingFunction = new CircleEase { EasingMode = EasingMode.EaseOut },
        };
        Storyboard.SetTarget(animation, brush);
        Storyboard.SetTargetProperty(animation, nameof(SolidColorBrush.Color));
        return animation;
    }

    private static Geometry CreateArc(double sweepDegrees)
    {
        // A sweep of exactly 360° starts and ends at the same point and draws nothing.
        sweepDegrees = Math.Min(sweepDegrees, 359.9);
        var radians = sweepDegrees * Math.PI / 180;
        var center = Size / 2;

        var figure = new PathFigure
        {
            StartPoint = new Point(center, center - Radius),
            Segments = new PathSegmentCollection
            {
                new ArcSegment
                {
                    Point = new Point(center - Radius * Math.Sin(radians), center - Radius * Math.Cos(radians)),
                    Size = new Size(Radius, Radius),
                    SweepDirection = SweepDirection.Counterclockwise,
                    IsLargeArc = sweepDegrees > 180,
                },
            },
        };
        return new PathGeometry { Figures = new PathFigureCollection { figure } };
    }
}
