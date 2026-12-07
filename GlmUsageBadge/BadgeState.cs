using System.ComponentModel;
using System.Runtime.CompilerServices;
using GlmUsageBadge.Services;

namespace GlmUsageBadge;

public enum BadgeMode
{
    Indicators,
    Icon,
}

public sealed class BadgeState : INotifyPropertyChanged
{
    private BadgeMode _mode;
    private bool _isUnauthorized;
    private int? _fiveHourRemaining;
    private int? _weeklyRemaining;
    private bool _isStale;

    public BadgeState(BadgeMode mode, bool isUnauthorized)
    {
        _mode = mode;
        _isUnauthorized = isUnauthorized;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public BadgeMode Mode
    {
        get => _mode;
        private set
        {
            if (Set(ref _mode, value)) NotifyDerived();
        }
    }

    public bool IsUnauthorized
    {
        get => _isUnauthorized;
        private set
        {
            if (Set(ref _isUnauthorized, value)) NotifyDerived();
        }
    }

    public bool ShowsIcon => IsUnauthorized || Mode == BadgeMode.Icon;

    public bool Polls => !IsUnauthorized && Mode == BadgeMode.Indicators;

    public int? FiveHourRemaining
    {
        get => _fiveHourRemaining;
        private set => Set(ref _fiveHourRemaining, value);
    }

    public int? WeeklyRemaining
    {
        get => _weeklyRemaining;
        private set => Set(ref _weeklyRemaining, value);
    }

    public bool IsStale
    {
        get => _isStale;
        private set => Set(ref _isStale, value);
    }

    public void ToggleMode() => SetMode(Mode == BadgeMode.Indicators ? BadgeMode.Icon : BadgeMode.Indicators);

    public void MarkUnauthorized()
    {
        IsUnauthorized = true;
        IsStale = false;
    }

    public void Unauthorize()
    {
        ApiKeyStore.Clear();
        MarkUnauthorized();
    }

    public void MarkAuthorized()
    {
        SetMode(BadgeMode.Indicators);
        IsUnauthorized = false;
    }

    public void ApplyUsage(int? fiveHourRemaining, int? weeklyRemaining)
    {
        FiveHourRemaining = fiveHourRemaining;
        WeeklyRemaining = weeklyRemaining;
        IsStale = false;
    }

    public void MarkStale() => IsStale = true;

    private void SetMode(BadgeMode mode)
    {
        Mode = mode;
        SettingsStore.SaveMode(mode);
    }

    private void NotifyDerived()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowsIcon)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Polls)));
    }

    private bool Set<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
