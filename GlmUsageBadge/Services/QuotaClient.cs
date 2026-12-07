using System.Net;
using System.Text.Json;

namespace GlmUsageBadge.Services;

public sealed record QuotaSnapshot(int? FiveHourRemaining, int? WeeklyRemaining, string RawLimits);

public sealed class UnauthorizedException() : Exception("Z.ai rejected the API key.");

internal static class QuotaClient
{
    private const string QuotaUrl = "https://api.z.ai/api/monitor/usage/quota/limit";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(10) };

    public static async Task<QuotaSnapshot> FetchAsync(string apiKey, CancellationToken cancellationToken)
    {
        // The official Z.ai usage plugin sends the Coding Plan API key as is, without a Bearer prefix.
        using var request = new HttpRequestMessage(HttpMethod.Get, QuotaUrl);
        request.Headers.TryAddWithoutValidation("Authorization", apiKey);
        request.Headers.Accept.ParseAdd("application/json");

        using var response = await Http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var body = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        Log.Write($"quota response: HTTP {(int)response.StatusCode}");

        if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) throw new UnauthorizedException();
        response.EnsureSuccessStatusCode();

        return Parse(body);
    }

    private static QuotaSnapshot Parse(string body)
    {
        using var document = JsonDocument.Parse(body);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object) throw new InvalidDataException("The response is not a JSON object.");

        // Z.ai reports a rejected key either as the HTTP status or as this code inside a successful response.
        if (root.TryGetProperty("code", out var code) && code.ValueKind == JsonValueKind.Number && code.GetInt32() is 401 or 403)
        {
            throw new UnauthorizedException();
        }

        if (!root.TryGetProperty("data", out var data)
            || data.ValueKind != JsonValueKind.Object
            || !data.TryGetProperty("limits", out var limits)
            || limits.ValueKind != JsonValueKind.Array)
        {
            throw new InvalidDataException($"The response has no data.limits array: {Snippet(body)}");
        }

        // The type of a limit varies between plans (TOKENS_LIMIT, CREDIT_LIMIT), while its unit does not:
        // 3 is an hour, which with the plan's 5-hour limit gives the 5-hour limit, and 6 is a week.
        int? fiveHour = null;
        int? weekly = null;
        foreach (var limit in limits.EnumerateArray())
        {
            if (!TryReadRemaining(limit, out var remaining)) continue;
            switch (ReadUnit(limit))
            {
                case 3:
                    fiveHour ??= remaining;
                    break;
                case 6:
                    weekly ??= remaining;
                    break;
            }
        }

        return new QuotaSnapshot(fiveHour, weekly, limits.GetRawText());
    }

    // `percentage` is the share already spent, and the only field that every plan reports for these limits.
    private static bool TryReadRemaining(JsonElement limit, out int remaining)
    {
        remaining = 0;
        if (limit.ValueKind != JsonValueKind.Object
            || !limit.TryGetProperty("percentage", out var percentage)
            || !percentage.TryGetDouble(out var spent))
        {
            return false;
        }

        remaining = (int)Math.Round(Math.Clamp(100 - spent, 0, 100));
        return true;
    }

    private static int ReadUnit(JsonElement limit) => limit.TryGetProperty("unit", out var unit) && unit.TryGetInt32(out var value) ? value : 0;

    private static string Snippet(string body) => body.Length <= 300 ? body : body[..300] + "...";
}
