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

If you don't want to build from source, download `SpotifyControl-v1.0-win-x64.exe` from the [Releases](https://github.com/justrakel/SpotifyControl/releases) page and run it. No .NET runtime installation is required.

> **Security:** Checksums and VirusTotal scan results are listed on the Releases page.

## Requirements (Building from Source)

- Windows 10 / 11
- .NET 10 SDK (Windows Forms)
- NuGet package: `NAudio`

## Build & Publish

1. Clone the repository and enter the project folder:

```bash
git clone [https://github.com/justrakel/SpotifyControl.git](https://github.com/justrakel/SpotifyControl.git)
cd SpotifyControl
```

2. Build a compressed, self-contained single-file executable:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true
```

3. Find the generated executable inside:

```text
SpotifyControl/bin/Release/net10.0-windows/win-x64/publish/SpotifyControl.exe
```

### Run on Startup (Optional)

Press `Win + R`, type `shell:startup`, and place a shortcut to `SpotifyControl.exe` inside the folder that opens.
