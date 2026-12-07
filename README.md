<div align="center">

<h1><img src="docs/app_icon.png" height="36" align="absmiddle" alt="">&nbsp; GLM Usage Badge</h1>

**Your remaining Z.ai GLM Coding Plan quota, right on the Windows 11 taskbar.**

<img src="docs/badge_preview.png" width="448" alt="GLM Usage Badge in the Windows 11 taskbar, with a tooltip reading “GLM Usage: 5h - 82% · week - 54%” above two ring indicators">

[![Version](https://img.shields.io/badge/version-1.0-4099FF)](../../releases)
[![Windows 11](https://img.shields.io/badge/Windows%2011-26100%2B-6E7681)](#get-started)
[![License: MIT](https://img.shields.io/badge/license-MIT-46BF72)](LICENSE)

</div>

## Features

- Two ring indicators: the remaining share of the **5-hour limit** (blue) and the **weekly limit** (green).
- **Authorize** with a left click on the badge: paste an API key in the window that opens, and it is verified with Z.ai and stored.
- A **left click** then switches between the indicators and a compact icon. In icon mode nothing is polled, for when you are not using the model. The choice is remembered across restarts.
- A **right click** opens the menu: **Open with Windows** (start at sign-in, off by default), **Unauthorize** (deletes the stored API key) and **Exit**.
- When Z.ai cannot be reached, the last values stay and the rings turn gray.

## Get started

Requires Windows 11 build 26100 or later, with a horizontal taskbar.

1. Download `GlmUsageBadge.exe` from the [Releases](../../releases) page.
2. Run it. It is a single self-contained file: no installer, no runtime to install. The first start unpacks the runtime into `%TEMP%\.net` and takes a few seconds.
3. Click the badge and paste an API key of your GLM Coding Plan. You can create one in the [Z.ai console](https://z.ai/manage-apikey/apikey-list).

The badge sits right before the notification area. Usage is polled every 30 seconds while it is changing and every 60 seconds when it stays the same.

## Privacy

- The API key is stored in **Windows Credential Manager**.
- It is sent only to `api.z.ai`, to read the quota.
- It is never written to the log.
- Settings and the log are kept in `%LOCALAPPDATA%\GlmUsageBadge`.

## Build from source

Requires the .NET 10 SDK.

```sh
dotnet publish GlmUsageBadge -c Release -r win-x64 --self-contained -o publish
```

The result is the single file `publish\GlmUsageBadge.exe`. To run without publishing, use `dotnet run --project GlmUsageBadge`.

## Limitations

- The badge is hosted next to the notification area: Windows offers no supported way to place custom content inside it.
- The quota endpoint is not part of the public Z.ai API and may change without notice.
- A vertical taskbar is not supported.

## License

[MIT](LICENSE)
