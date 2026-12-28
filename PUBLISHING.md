## Release checklist (GitHub)

### 1. Confirm what will be published
- Source: `src/QuickVolume/`, `QuickVolume.sln`, `build-portable.bat`, `build-installer.bat`, `installer/QuickVolume.iss`, `README.md`, `LICENSE`
- Portable release asset (upload to GitHub Release, not to source): `QuickVolume-Portable-v2.0.0-win-x86.zip`
- Installer release asset (optional; build with Inno Setup 6 via `.\build-installer.bat`): `QuickVolume-Setup-v2.0.0-win-x86.exe`
- Do NOT publish personal files: `publish/QuickVolume.ini` (user settings), `.vs/`, `obj/`, `bin/`, `QuickVolume-Setup-*.exe`

### 2. Create repo locally
```powershell
cd "C:\Users\Admin\Documents\Just-Volume Project"
git init
git add .
git commit -m "QuickVolume v2.0.0 release"
git branch -M main
```

### 3. Create GitHub repo and push
Option A (GitHub website):
- Create a new empty repo named `QuickVolume` on GitHub (no README/license/gitignore, since you already have them).
- Then run:
```powershell
git remote add origin https://github.com/YOUR_USERNAME/QuickVolume.git
git push -u origin main
```

Option B (GitHub CLI, if installed/logged in):
```powershell
gh repo create QuickVolume --public --source . --remote origin --push
```

### 4. Create the Release with portable EXE
Option A (website, easiest):
- GitHub repo -> Releases -> "Draft a new release"
- Tag: `v2.0.0` (create new tag on `main`)
- Title: `QuickVolume v2.0.0`
- Description: short changelog/features
- Attach assets:
  - `QuickVolume-Portable-v2.0.0-win-x86.zip` (contains `QuickVolume.exe`, `QuickVolume.exe.config`, `app.ico`)
  - `QuickVolume-Setup-v2.0.0-win-x86.exe` (if built with Inno Setup 6; installer offers EXE-folder or AppData settings)
- Publish release

Option B (GitHub CLI):
```powershell
gh release create v2.0.0 .\QuickVolume-Portable-v2.0.0-win-x86.zip .\QuickVolume-Setup-v2.0.0-win-x86.exe --title "QuickVolume v2.0.0" --notes "QuickVolume v2.0.0 release."
```

### 5. Sanity check after publishing
- Download the zip from the Release page on a clean machine.
- Extract and run `QuickVolume.exe` (no install).
- Confirm tray icon, volume/balance/mute, mixer, settings, and startup toggle work.
