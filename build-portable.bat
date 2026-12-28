@echo off
setlocal
set ROOT=%~dp0
set FW=C:\Windows\Microsoft.NET\Framework\v4.0.30319
set OUT=%ROOT%publish
if not exist "%OUT%" mkdir "%OUT%"

rem Prefer Roslyn (C# 7.3); fall back to the .NET Framework compiler (C# 5).
set ROSLYN="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
set CSC=%ROSLYN%
set LANGVER=/langversion:7.3
if not exist %ROSLYN% (
  set CSC="%FW%\csc.exe"
  set LANGVER=/langversion:5
)

%CSC% /nologo /target:winexe /platform:x86 %LANGVER% /optimize+ ^
  /out:"%OUT%\QuickVolume.exe" ^
  /win32manifest:"%ROOT%src\QuickVolume\app.manifest" ^
  /win32icon:"%ROOT%src\QuickVolume\Assets\app.ico" ^
  /r:"%FW%\mscorlib.dll" /r:"%FW%\System.dll" /r:"%FW%\System.Core.dll" /r:"%FW%\System.Drawing.dll" /r:"%FW%\System.Windows.Forms.dll" ^
  "%ROOT%src\QuickVolume\Program.cs" ^
  "%ROOT%src\QuickVolume\TrayAppContext.cs" ^
  "%ROOT%src\QuickVolume\VolumePopup.cs" ^
  "%ROOT%src\QuickVolume\SettingsForm.cs" ^
  "%ROOT%src\QuickVolume\Skins.cs" ^
  "%ROOT%src\QuickVolume\AppSettings.cs" ^
  "%ROOT%src\QuickVolume\MouseWheelHook.cs" ^
  "%ROOT%src\QuickVolume\IconGenerator.cs" ^
  "%ROOT%src\QuickVolume\TrayIcons.cs" ^
  "%ROOT%src\QuickVolume\BatteryIcons.cs" ^
  "%ROOT%src\QuickVolume\CombinedIcons.cs" ^
  "%ROOT%src\QuickVolume\DarkTheme.cs" ^
  "%ROOT%src\QuickVolume\Audio\AudioEndpoint.cs" ^
  "%ROOT%src\QuickVolume\Audio\AudioDeviceInfo.cs" ^
  "%ROOT%src\QuickVolume\Properties\AssemblyInfo.cs"
if errorlevel 1 exit /b 1
if not exist "%OUT%\QuickVolume.exe" exit /b 1

copy /Y "%ROOT%src\QuickVolume\App.config" "%OUT%\QuickVolume.exe.config" >nul
if errorlevel 1 exit /b 1
copy /Y "%ROOT%src\QuickVolume\Assets\app.ico" "%OUT%\app.ico" >nul
if errorlevel 1 exit /b 1
echo Portable app built in: %OUT%
endlocal
