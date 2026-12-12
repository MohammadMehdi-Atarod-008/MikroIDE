@echo off
setlocal
chcp 65001 >nul
title MikroIDE - Build Windows x64
cd /d "%~dp0"

echo ================================================
echo           MikroIDE - Windows x64 Builder
echo ================================================
echo.

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: .NET SDK was not found.
    echo Install the .NET 10 SDK, then run this file again.
    echo.
    pause
    exit /b 1
)

powershell.exe -NoLogo -NoProfile -ExecutionPolicy Bypass -File "%~dp0scripts\Build-MikroIDE.ps1" %*
set "BUILD_EXIT=%ERRORLEVEL%"
if not "%BUILD_EXIT%"=="0" (
    echo.
    echo BUILD FAILED. Review the log in artifacts\logs.
    pause
    exit /b %BUILD_EXIT%
)

if not exist "%~dp0artifacts\self-contained\MikroIDE.exe" (
    echo.
    echo ERROR: Build script finished but MikroIDE.exe was not found.
    pause
    exit /b 2
)

echo.
echo BUILD SUCCEEDED.
echo Starting MikroIDE...
start "MikroIDE" "%~dp0artifacts\self-contained\MikroIDE.exe"
exit /b 0
