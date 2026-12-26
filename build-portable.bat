@echo off
setlocal
set ROOT=%~dp0
set CSC="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
set FW=C:\Windows\Microsoft.NET\Framework\v4.0.30319
set OUT=%ROOT%publish
if not exist "%OUT%" mkdir "%OUT%"
%CSC% /nologo /target:winexe /platform:x86 /langversion:7.3 /optimize+ ^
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
  "%ROOT%src\QuickVolume\Audio\AudioEndpoint.cs" ^
  "%ROOT%src\QuickVolume\Properties\AssemblyInfo.cs"
copy /Y "%ROOT%src\QuickVolume\App.config" "%OUT%\QuickVolume.exe.config" >nul
copy /Y "%ROOT%src\QuickVolume\Assets\app.ico" "%OUT%\app.ico" >nul
echo Portable app built in: %OUT%
endlocal
