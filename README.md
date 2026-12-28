# QuickVolume

A small Windows tray app for master volume and left/center/right speaker balance. Available as a portable build and an installer. No background services, no network access.

## Features

- **Left-click** the tray icon: popup with active-device battery level at the top (when Windows reports one), master volume, L/C/R balance sliders, Mute, and Mixer.
- **Middle-click**: mute / unmute.
- **Double-click**: open Windows Volume Mixer (`sndvol.exe`).
- **Right-click**: active device + battery readout, quick L/C/R balance presets, Sound settings, Volume Control Options, Settings, About, Exit (with version number).
- **Mouse wheel** over the taskbar/tray/popup: adjust volume (always on).
- **Settings...** opens a separate window so you can preview skins and tray icons live before applying.
- **9 popup skins** (default: **Classic**) and **48 tray icon styles**, all drawn from scratch with GDI+.
- **Active device & battery readout:** hovering the tray icon shows the current playback device and its battery level (for Bluetooth/LE headsets when Windows reports it); the right-click menu shows the same information in a header at the top.
- **Tray icon mode:** tick **Volume tray icon** (48 styles, default **White Speaker**), **Battery icon** (13 styles, default **Battery Ring Mint**: 9 rings with the percentage number in the middle and 4 rings with a headphone glyph), or **Both at once** (21 combined styles showing volume and battery together, default **White Mint Corner Dial + Left Battery**). Your choice is saved in `QuickVolume.ini`: when a headset with a battery disconnects, the icon temporarily shows Volume level, and when the headset connects again it automatically returns to your chosen mode.
- **Dark theme:** optional Windows 11 style dark menu and Settings window.
- Single instance; saves your choices to `QuickVolume.ini` either beside the EXE or in `%AppData%\QuickVolume` (your choice during installation; portable builds and read-only install folders use AppData automatically).

## Run

- **Portable:** download `QuickVolume-Portable-v2.0.0-win-x86.zip` from Releases, extract it, and run `QuickVolume.exe`.
- **Installed:** run `QuickVolume-Setup-v2.0.0-win-x86.exe`. The installer asks where to save `QuickVolume.ini`:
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

The app file icon (dark slate tile with a white speaker, bold sound waves and a mint battery badge) is drawn by `tools\GenerateAppIcon.cs` and embedded in `QuickVolume.exe`, the setup EXE, and shortcuts. The installer script is `installer\QuickVolume.iss`. Install [Inno Setup 6](https://jrsoftware.org/isdl.php) (free) to compile the setup EXE; `build-installer.bat` builds the portable app first and then runs Inno Setup.

## Project layout

| Path | Purpose |
| --- | --- |
| `src\QuickVolume\Program.cs` | Entry point, single-instance mutex |
| `src\QuickVolume\TrayAppContext.cs` | Tray icon, menu, settings/startup registry |
| `src\QuickVolume\VolumePopup.cs` | Compact volume + L/C/R balance popup |
| `src\QuickVolume\SettingsForm.cs` | Skins / tray icon / battery icon / mode / startup settings |
| `src\QuickVolume\AppSettings.cs` | Portable/AppData INI settings loader/saver |
| `src\QuickVolume\Skins.cs` | Popup skin catalog and palettes |
| `src\QuickVolume\TrayIcons.cs` | Tray icon style catalog |
| `src\QuickVolume\IconGenerator.cs` | Original GDI+ tray icon drawing |
| `src\QuickVolume\BatteryIcons.cs` | Original GDI+ battery ring tray icons |
| `src\QuickVolume\CombinedIcons.cs` | Original GDI+ combined volume + battery tray icons |
| `src\QuickVolume\DarkTheme.cs` | Windows 11 style dark menu and Settings palette |
| `src\QuickVolume\Assets\app.ico` | Multi-size application file icon |
| `tools\GenerateAppIcon.cs` | Original GDI+ generator for `app.ico` |
| `src\QuickVolume\Audio\AudioEndpoint.cs` | Windows Core Audio COM interop |
| `src\QuickVolume\Audio\AudioDeviceInfo.cs` | Active device name and Windows battery property reader |
| `src\QuickVolume\MouseWheelHook.cs` | Taskbar mouse-wheel hook |
| `installer\QuickVolume.iss` | Inno Setup 6 installer script |

To add a skin or tray icon, add one entry to `Skins.cs`, `TrayIcons.cs`, `BatteryIcons.cs` or `CombinedIcons.cs` plus its drawing case; the Settings dropdowns update automatically.

## License

MIT — see [LICENSE](LICENSE). All icons and skins are original GDI+ drawings; no third-party artwork is bundled.
