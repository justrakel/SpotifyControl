<img width="1280" height="640" alt="SpotifyControl" src="https://github.com/user-attachments/assets/ef2f13c1-b7db-454a-9b55-d5eeaaa07d2b" />


# SpotifyControl

A lightweight Windows system tray utility written in C# to control Spotify's volume and playback using keyboard hotkeys.

## Features

- **Per-app volume control** using [NAudio](https://github.com/naudio/NAudio) directly through Windows Audio Sessions.
- **Global hotkeys**, automatically registered **only while Spotify is running**.
- **Media controls** (play/pause, next, previous track).
- **Volume OSD overlay**: minimal, click-through, non-activating bar in the top-right corner that auto-hides after 800ms.<img width="360" alt="loading_bar_25" src="https://github.com/user-attachments/assets/007b9470-6924-4805-b5c5-6408053a40b0" />

- **Dynamic system tray icon**: green when hotkeys are active, gray when paused or Spotify is closed.<table>
<tr>
<td><img width="120" alt="tray_icon_active" src="https://github.com/user-attachments/assets/6b0e8009-ab76-445d-aa9d-7870019513be"/><br><sub>Active</sub></td>
<td><img width="120" alt="tray_icon_paused" src="https://github.com/user-attachments/assets/0f9d7bbc-c395-4d61-8996-9285aaba890c"/><br/><sub>Paused / Idle </sub></td>
</tr>
</table>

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

If you don't want to build from source, download `SpotifyControl-v1.0.1-win-x64.exe` from the [Releases](https://github.com/justrakel/SpotifyControl/releases) page and run it.

> **Security:** Checksums and VirusTotal scan results are listed on the Releases page.

## Requirements (Building from Source)

- Windows 10 / 11
- .NET 10 SDK (Windows Forms)
- NuGet package: `NAudio`

## Build & Publish

1. Clone the repository and enter the project folder:

```bash
git clone https://github.com/justrakel/SpotifyControl.git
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
