using System.Text.Json;
using GlmUsageBadge.Services;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Windows.Graphics;
using Windows.System;

namespace GlmUsageBadge;

public sealed partial class AuthorizeWindow : Window
{
    private const int WindowWidth = 520;
    private const int WindowHeight = 300;

    private static AuthorizeWindow? s_openWindow;

    private readonly BadgeState _state;

    private AuthorizeWindow(BadgeState state)
    {
        _state = state;
        InitializeComponent();

        // AppWindow works in physical pixels, so the window is smaller on scaled displays.
        var displayBounds = DisplayArea.GetFromWindowId(AppWindow.Id, DisplayAreaFallback.Primary).OuterBounds;
        AppWindow.MoveAndResize(new RectInt32(
            displayBounds.X + (displayBounds.Width - WindowWidth) / 2,
            displayBounds.Y + (displayBounds.Height - WindowHeight) / 2,
            WindowWidth,
            WindowHeight));
    }

    public static void Show(BadgeState state)
    {
        if (s_openWindow is not null)
        {
            s_openWindow.Activate();
            return;
        }

        s_openWindow = new AuthorizeWindow(state);
        s_openWindow.Closed += (_, _) => s_openWindow = null;
        s_openWindow.Activate();
        s_openWindow.KeyBox.Focus(FocusState.Programmatic);
    }

    private async void OnSaveClick(object sender, RoutedEventArgs e) => await SaveAsync();

    private async void OnKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter) await SaveAsync();
    }

    private void OnCancelClick(object sender, RoutedEventArgs e) => Close();

    private async Task SaveAsync()
    {
        if (!SaveButton.IsEnabled) return;

        var apiKey = KeyBox.Password.Trim();
        if (apiKey.Length == 0) return;

        SaveButton.IsEnabled = false;
        ErrorBar.IsOpen = false;
        try
        {
            // A rejected key is reported here, so that a typo does not silently leave the badge unauthorized.
            await QuotaClient.FetchAsync(apiKey, CancellationToken.None);
        }
        catch (UnauthorizedException)
        {
            ShowError("Z.ai rejected this API key.");
            return;
        }
        catch (Exception exception) when (exception is HttpRequestException or TaskCanceledException
                                              or JsonException or InvalidDataException)
        {
            ShowError("Z.ai cannot be reached. Check the connection and try again.");
            return;
        }
        finally
        {
            SaveButton.IsEnabled = true;
        }

        // The window can be closed while the key is being checked.
        if (s_openWindow != this) return;

        ApiKeyStore.Save(apiKey);
        _state.MarkAuthorized();
        Close();
    }

    private void ShowError(string message)
    {
        ErrorBar.Message = message;
        ErrorBar.IsOpen = true;
    }
}
