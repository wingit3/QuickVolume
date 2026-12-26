# QuickVolume

A small Windows tray app for master volume and left/center/right speaker balance. Available as a portable build and an installer. No background services, no network access.

## Features

- **Left-click** the tray icon: popup with master volume, L/C/R balance sliders, Mute, and Mixer.
- **Middle-click**: mute / unmute.
- **Double-click**: open Windows Volume Mixer (`sndvol.exe`).
- **Right-click**: quick L/C/R balance presets, Sound settings, Volume Control Options, Settings, Run at startup, About, Exit.
- **Mouse wheel** over the taskbar/tray: adjust volume (optional, enabled by default).
- **Settings...** opens a separate window so you can preview skins and tray icons live before applying.
- **9 popup skins** (default: **Long Light**) and **48 tray icon styles**, all drawn from scratch with GDI+.
- Single instance; saves your choices to `QuickVolume.ini` either beside the EXE or in `%AppData%\QuickVolume` (your choice during installation; portable builds and read-only install folders use AppData automatically).

## Run

- **Portable:** download `QuickVolume-Portable-v1.0.0-win-x86.zip` from Releases, extract it, and run `QuickVolume.exe`.
- **Installed:** run `QuickVolume-Setup-v1.0.0-win-x86.exe`. The installer asks where to save `QuickVolume.ini`:
  - **AppData folder** (`%AppData%\QuickVolume`, recommended when installed under `Program Files`) — the usual Windows location for app settings.
  - **Same folder as `QuickVolume.exe`** — portable-style settings beside the app (if that folder later becomes read-only, the app automatically uses AppData instead).
  - You can also create a desktop shortcut. Your settings are kept when uninstalling.

Requirements: Windows 7 or newer, .NET Framework 4.8 (included with Windows 10/11).

## Build from source

In Visual Studio: open `QuickVolume.sln` and press F5 (x86, .NET Framework 4.8).

Or from a Developer Command Prompt / PowerShell:

```powershell
.\build-portable.bat        # portable EXE in publish\
.\build-installer.bat       # setup EXE in project root (needs Inno Setup 6)
.\build-icon.bat            # regenerate src\QuickVolume\Assets\app.ico (multi-size GDI+ icon)
```

The app file icon (blue tile with white speaker and sound waves) is drawn by `tools\GenerateAppIcon.cs` and embedded in `QuickVolume.exe`, the setup EXE, and shortcuts. The installer script is `installer\QuickVolume.iss`. Install [Inno Setup 6](https://jrsoftware.org/isdl.php) (free) to compile the setup EXE; `build-installer.bat` builds the portable app first and then runs Inno Setup.

## Project layout

| Path | Purpose |
| --- | --- |
| `src\QuickVolume\Program.cs` | Entry point, single-instance mutex |
| `src\QuickVolume\TrayAppContext.cs` | Tray icon, menu, settings/startup registry |
| `src\QuickVolume\VolumePopup.cs` | Compact volume + L/C/R balance popup |
| `src\QuickVolume\SettingsForm.cs` | Skins / tray icon / wheel / startup settings |
| `src\QuickVolume\AppSettings.cs` | Portable/AppData INI settings loader/saver |
| `src\QuickVolume\Skins.cs` | Popup skin catalog and palettes |
| `src\QuickVolume\TrayIcons.cs` | Tray icon style catalog |
| `src\QuickVolume\IconGenerator.cs` | Original GDI+ tray icon drawing |
| `src\QuickVolume\Assets\app.ico` | Multi-size application file icon |
| `tools\GenerateAppIcon.cs` | Original GDI+ generator for `app.ico` |
| `src\QuickVolume\Audio\AudioEndpoint.cs` | Windows Core Audio COM interop |
| `src\QuickVolume\MouseWheelHook.cs` | Taskbar mouse-wheel hook |
| `installer\QuickVolume.iss` | Inno Setup 6 installer script |

To add a skin or tray icon, add one entry to `Skins.cs` or `TrayIcons.cs` plus its drawing case; the Settings dropdowns update automatically.

## License

MIT — see [LICENSE](LICENSE). All icons and skins are original GDI+ drawings; no third-party artwork is bundled.
