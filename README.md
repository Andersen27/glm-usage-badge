# GLM Usage Badge

A badge for the Windows 11 taskbar that shows how much of a Z.ai GLM Coding Plan is still available: the 5-hour limit and the weekly limit.

The badge sits right before the notification area and behaves like a system indicator.

## Features

- Two ring indicators with the remaining share of the 5-hour limit (blue) and the weekly limit (green).
- A left click switches between the indicators and the badge icon. The mode is remembered across restarts.
- When Z.ai cannot be reached, the last values stay and the rings turn gray.
- A right click opens the menu with **Open with Windows**, **Unauthorize**, which deletes the stored API key, and **Exit**.
- **Open with Windows** makes the badge start at sign-in. It is off by default, and the menu shows its current state. Task Manager shows the same switch, so the badge can be disabled there as well.

## Requirements

- Windows 11, build 26100 or later, with a horizontal taskbar (at the bottom or top).
- .NET 10 SDK to build.

## Usage

On the first start the badge shows the badge icon. Click it and paste an API key of your GLM Coding Plan. You can create one in the [Z.ai console](https://z.ai/manage-apikey/apikey-list). The key is stored in Windows Credential Manager.

Usage is polled every 30 seconds while it is changing, and every 60 seconds when it stays the same. Nothing is polled while the badge shows the badge icon.

## Build and run

```
dotnet run --project GlmUsageBadge
```

## Publish

The published app is a single `GlmUsageBadge.exe`. It needs neither the .NET runtime nor the Windows App SDK runtime to be installed and can be placed anywhere.

```
dotnet publish GlmUsageBadge -c Release -r win-x64 --self-contained -o publish
```

The result is the single file `publish\GlmUsageBadge.exe`. The first start unpacks the runtime into `%TEMP%\.net`, which takes a few seconds.

## Limitations

- The badge is hosted next to the notification area. Windows offers no supported way to place custom content inside the notification area itself.
- The quota endpoint is not part of the public Z.ai API and may change without notice.
- A vertical taskbar is not supported.

## Files

The app keeps its state in `%LOCALAPPDATA%\GlmUsageBadge`: `mode.txt` with the selected mode and `log.txt` with the trace of the network requests.

## License

MIT
