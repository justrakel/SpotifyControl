# SpotifyControl

A lightweight Windows system tray utility written in C# to control Spotify's volume and playback using keyboard hotkeys.

## Features

- **Per-app volume control** using [NAudio](https://github.com/naudio/NAudio) directly through Windows Audio Sessions.
- **Global hotkeys**, automatically registered **only while Spotify is running**.
- **Media controls** (play/pause, next, previous track).
- **Volume OSD overlay**: minimal, click-through, non-activating bar in the top-right corner that auto-hides after 800 ms.
- **Dynamic system tray icon**: green when hotkeys are active, gray when paused or Spotify is closed.
- **Tray menu**: `Pause` / `Resume`, `Reload`, and `Exit`.

## Hotkeys

Active only when Spotify is running and the app is not paused:

| Shortcut | Action |
| --- | --- |
| `Shift + Numpad +` | Increase Spotify volume by 5% |
| `Shift + Numpad -` | Decrease Spotify volume by 5% |
| `Numpad 6` | Next track |
| `Numpad 4` | Previous track |
| `Numpad 5` | Play / Pause |

## Download

If you don't want to build from source, download the latest `SpotifyControl.exe` from the [Releases](https://github.com/justrakel/SpotifyControl/releases) page and run it.

> **Note:** If you download the framework-dependent build, make sure you have the [.NET Desktop Runtime](https://dotnet.microsoft.com/download/dotnet) installed on Windows.

## Requirements

- Windows 10 / 11
- .NET SDK (Windows Forms)
- NuGet package: `NAudio`

## Build & Publish

1. Clone the repository and enter the project folder:

```bash
git clone [https://github.com/justrakel/SpotifyControl.git](https://github.com/justrakel/SpotifyControl.git)
cd SpotifyControl
```

2. Build a single-file executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

3. Find the generated executable inside:

```text
SpotifyControl/bin/Release/<target-framework>/win-x64/publish/SpotifyControl.exe
```

*(Replace `<target-framework>` with your installed .NET version, e.g. `net8.0-windows` or `net9.0-windows`.)*

### Run on Startup (Optional)

Press `Win + R`, type `shell:startup`, and place a shortcut to `SpotifyControl.exe` inside the folder that opens.
