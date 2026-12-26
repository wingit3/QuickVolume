@echo off
setlocal
set ROOT=%~dp0

call "%ROOT%build-portable.bat"
if errorlevel 1 exit /b 1

set ISCC="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if defined ISCC_EXE set ISCC="%ISCC_EXE%"
if not exist %ISCC% set ISCC="C:\Program Files\Inno Setup 6\ISCC.exe"
if not exist %ISCC% (
  echo.
  echo Inno Setup 6 was not found. Install it from https://jrsoftware.org/isdl.php
  echo then run build-installer.bat again to create the setup EXE.
  exit /b 1
)

%ISCC% "%ROOT%installer\QuickVolume.iss"
if errorlevel 1 exit /b 1
echo Installer created in: %ROOT%
endlocal
