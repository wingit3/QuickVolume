; QuickVolume installer script for Inno Setup 6 (https://jrsoftware.org/isdl.php)
; Build with: build-installer.bat  (run build-portable.bat first)

#define MyAppName "QuickVolume"
#define MyAppVersion "1.0.0"
#define MyAppExeName "QuickVolume.exe"

[Setup]
AppId={{7B5A6E3C-2F14-4C8B-9A5D-1E6F0C2D8B40}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppName}
DefaultDirName={code:GetDefaultDir}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..
OutputBaseFilename=QuickVolume-Setup-v{#MyAppVersion}-win-x86
SetupIconFile=..\src\QuickVolume\Assets\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
LicenseFile=..\LICENSE
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x86compatible
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "settings_appdata"; Description: "Save settings in your Windows AppData folder ({userappdata}\QuickVolume) - recommended"; GroupDescription: "Settings location:"; Flags: exclusive
Name: "settings_exe"; Description: "Save settings in the same folder as QuickVolume.exe"; GroupDescription: "Settings location:"; Flags: exclusive
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"

[Files]
Source: "..\publish\QuickVolume.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\QuickVolume.exe.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\app.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app.ico"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\app.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName} now"; Flags: nowait postinstall skipifsilent

[Code]
function GetDefaultDir(Param: string): string;
begin
  if IsAdminInstallMode then
    Result := ExpandConstant('{commonpf}\QuickVolume')
  else
    Result := ExpandConstant('{localappdata}\QuickVolume');
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  PointerIni: string;
  AppDataIni: string;
begin
  if CurStep <> ssPostInstall then Exit;

  PointerIni := ExpandConstant('{app}\QuickVolume.ini');

  if WizardIsTaskSelected('settings_exe') then
  begin
    // QuickVolume.ini beside the EXE is the active settings file.
    if not FileExists(PointerIni) then
      SetIniString('QuickVolume', 'Skin', 'Long Light', PointerIni);
    SetIniString('QuickVolume', 'SettingsLocation', 'ExeFolder', PointerIni);
  end
  else
  begin
    // Small pointer file beside the EXE; real settings live in %AppData%\QuickVolume.
    SetIniString('QuickVolume', 'SettingsLocation', 'AppData', PointerIni);
    AppDataIni := ExpandConstant('{userappdata}\QuickVolume\QuickVolume.ini');
    ForceDirectories(ExpandConstant('{userappdata}\QuickVolume'));
    if not FileExists(AppDataIni) then
      SetIniString('QuickVolume', 'Skin', 'Long Light', AppDataIni);
  end;
end;
