@echo off
setlocal
set ROOT=%~dp0
set CSC="C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\Roslyn\csc.exe"
set FW=C:\Windows\Microsoft.NET\Framework\v4.0.30319
set TOOL=%TEMP%\GenerateAppIcon.exe

%CSC% /nologo /target:exe /platform:x86 /optimize+ /out:"%TOOL%" ^
  /r:"%FW%\mscorlib.dll" /r:"%FW%\System.dll" /r:"%FW%\System.Drawing.dll" ^
  "%ROOT%tools\GenerateAppIcon.cs"
if errorlevel 1 exit /b 1

"%TOOL%" "%ROOT%src\QuickVolume\Assets\app.ico"
if errorlevel 1 exit /b 1
del /Q "%TOOL%" >nul 2>&1
echo App icon created in: %ROOT%src\QuickVolume\Assets\app.ico
endlocal
