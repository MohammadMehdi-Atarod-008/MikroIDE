@echo off
setlocal
cd /d "%~dp0"
if exist "%~dp0artifacts\self-contained\MikroIDE.exe" (
    start "MikroIDE" "%~dp0artifacts\self-contained\MikroIDE.exe"
    exit /b 0
)
echo MikroIDE has not been built yet.
echo Run BUILD-MikroIDE.bat first.
pause
exit /b 1
