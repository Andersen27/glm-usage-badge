namespace GlmUsageBadge.Services;

internal sealed class Poller
{
    // Z.ai publishes no rate limit for the quota endpoint, and the fastest interval found in community tools
    // is 10 seconds. The badge polls slower than that while usage is actually changing, and backs off after failures.
    private static readonly TimeSpan ActiveInterval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan IdleInterval = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan[] FailureIntervals = [TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(2)];

    // Two minutes without a change at the active interval.
    private const int UnchangedPollsBeforeIdle = 4;

    private readonly BadgeState _state;
    private CancellationTokenSource? _cancellation;
    private Task? _loop;

    public Poller(BadgeState state)
    {
        _state = state;
        state.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(BadgeState.Polls)) SetRunning(state.Polls);
        };
    }

    public void SetRunning(bool running)
    {
        if (running)
        {
            if (_loop is not null) return;
            _cancellation = new CancellationTokenSource();
            _loop = PollAsync(_cancellation.Token);
            return;
        }

        _loop = null;
        _cancellation?.Cancel();
    }

    // Runs on the UI thread: it is started from the UI thread and every await resumes on its dispatcher.
    private async Task PollAsync(CancellationToken cancellationToken)
    {
        string? apiKey = null;
        string? lastLimits = null;
        var unchangedPolls = 0;
        var failures = 0;
        var delay = TimeSpan.Zero;

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(delay, cancellationToken);
                apiKey ??= ApiKeyStore.Load();
                if (apiKey is null)
                {
                    _state.MarkUnauthorized();
                    return;
                }

                var snapshot = await QuotaClient.FetchAsync(apiKey, cancellationToken);
                failures = 0;
                unchangedPolls = snapshot.RawLimits == lastLimits ? unchangedPolls + 1 : 0;
                lastLimits = snapshot.RawLimits;
                _state.ApplyUsage(snapshot.FiveHourRemaining, snapshot.WeeklyRemaining);

                delay = unchangedPolls >= UnchangedPollsBeforeIdle ? IdleInterval : ActiveInterval;
                Log.Write($"quota: 5h {Format(snapshot.FiveHourRemaining)}, week {Format(snapshot.WeeklyRemaining)}; next poll in {delay.TotalSeconds:0}s");
            }
            catch (UnauthorizedException)
            {
                // The stored key is kept: a 403 can also come from a network block rather than a bad key.
                Log.Write("quota request rejected");
                _state.MarkUnauthorized();
                return;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                failures = Math.Min(failures + 1, FailureIntervals.Length);
                delay = FailureIntervals[failures - 1];
                Log.Write($"quota request failed ({exception.GetType().Name}: {exception.Message}); next poll in {delay.TotalSeconds:0}s");
                _state.MarkStale();
            }
        }
    }

    private static string Format(int? remaining) => remaining is int percent ? $"{percent}%" : "n/a";
}
