# MikroIDE — Windows x64 executable MVP

MikroIDE is a WPF/.NET 10 desktop IDE foundation for editing Embedded C/C++ and using Arduino-compatible boards. ESP8266 is the first-priority target. This is not a UI-only mock: Build, Upload, library operations, board-core installation, and serial communication invoke real tools and Windows COM ports.

> Delivery status: the executable MVP path is implemented, with the ESP8266 workflow prioritized. This is not yet a complete implementation of every feature in the original specification. See **Current limitations** below. WPF could not be built in this Linux environment; the Windows build and installer must be verified by running the supplied PowerShell script on Windows 10/11.

## Requirements

### Portable / Installer runtime

- Windows 10 or Windows 11, 64-bit.
- The self-contained package does not require a separate .NET Runtime installation.
- Arduino CLI and the selected board core are required for firmware compile/upload.
- The board's USB-to-serial driver must be installed for Serial Monitor and upload.

### Build from source

- .NET 10 SDK for Windows.
- Internet access for NuGet restore.
- Inno Setup 6 to generate `MikroIDE-Setup.exe`.
- Visual Studio IDE is not required; the .NET SDK and command-line build tools are sufficient.

## Quick start: ESP8266

1. Install Arduino CLI from Arduino's official distribution and note the path to `arduino-cli.exe`.
2. Launch MikroIDE and set the Arduino CLI path in **Settings**. If the CLI is in PATH, `arduino-cli.exe` can be used directly.
3. Open **Tools** to launch Toolchain Manager.
4. The ESP8266 Board Manager URL is prefilled. Click **Save URLs to Arduino CLI**.
5. Click **Update indexes**, then **Install / update ESP8266 core**. Package downloads start only after the user confirms an action.
6. Create a project and select NodeMCU ESP8266 or Wemos D1 Mini.
7. Select the board's COM port and click **Verify**.
8. After a successful build, click **Upload**. Arduino CLI invokes the uploader bundled with the board core.
9. Upload performs a fresh compile first, then flashes those exact artifacts. In Serial Monitor, select the COM port and baud rate, then click Connect.

## Library Manager

Search by library name, install the exact package name, list installed libraries, or uninstall a library after confirmation. A version can be specified where supported by Arduino CLI, for example `ArduinoJson@7.4.2`.

The window displays the real Arduino CLI output. Rich descriptions, license metadata, board compatibility analysis, duplicate detection, and a dependency graph are not yet implemented.

## Project layout

```text
MyFirstProject/
  MyFirstProject.ino
  include/
  src/
  data/
  build/
  mikroide.project.json
```

Project Explorer opens `.ino`, `.c`, `.cpp`, `.h`, and `.hpp` files. Build artifacts are written into the project's `build` directory.

Included examples:

- `ESP8266_Blink` — onboard LED and Serial output.
- `ESP8266_WebServer` — simple HTTP server; replace Wi-Fi credentials.
- `ESP8266_MQTT` — MQTT publish example; requires PubSubClient and a broker address.

## One-click build

For the simplest workflow, double-click `BUILD-MikroIDE.bat` in the repository root. It runs the PowerShell builder with a process-scoped execution-policy bypass, restores packages, builds and runs smoke tests, publishes the portable build, optionally creates the Inno Setup installer, and launches the app after a successful build. The main window opens maximized.

To launch an already-built portable version, double-click `RUN-MikroIDE.bat`.

The PowerShell alternative is:

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\Build-MikroIDE.ps1
```

Clean and rebuild:

```powershell
.\scripts\Build-MikroIDE.ps1 -Clean
```

Skip smoke tests:

```powershell
.\scripts\Build-MikroIDE.ps1 -SkipTests
```

Artifacts are written to `artifacts`. The application logo is used in the title bar, EXE, and installer (`src/MikroIDE/Assets/MikroIDE.png` and `MikroIDE.ico`):

- `framework-dependent` — smaller build; requires .NET 10 Desktop Runtime.
- `self-contained` — standalone Windows x64 build.
- `portable` — ZIP of the standalone build.
- `installer` — `MikroIDE-Setup.exe`, when Inno Setup 6 is installed.
- `SHA256SUMS.txt` — hashes of generated packages.
- `logs` and `BUILD-REPORT.txt` — build report and transcript.

## Local data

- Settings: `%APPDATA%\MikroIDE\settings.json`
- SQLite database: `%LOCALAPPDATA%\MikroIDE\mikroide.db`
- Default workspace: `Documents\MikroIDE`
- Default toolchain/library folders: `%LOCALAPPDATA%\MikroIDE`

## Current limitations

Do not treat the following as completed features:

1. Professional code completion, signature help, code folding, advanced find/replace, multi-caret, and formatter are not complete. AvalonEdit is wired for editing, line numbers, and basic syntax highlighting.
2. There is no real debugger, breakpoint support, stepping, or debug adapter.
3. Board profiles and FQBN selection are present, but full per-board Flash Size, CPU/flash frequency, partition, and advanced option editors are not.
4. Toolchain Manager can install/list Arduino cores through CLI; multiple compiler-version management, repair, and comprehensive manual tool registration are not complete.
5. Library Manager uses CLI search/install/uninstall/list. Detailed compatibility checks, duplicate detection, dependency graph, and multi-version management are not implemented.
6. Serial Monitor supports text RX/TX, connect/disconnect, and timestamps. HEX RX/TX, line-ending selection, log export, RX/TX counters, and complete auto-scroll behavior are not implemented.
7. COM ports are enumerated from Windows. The application does not identify a board model or inspect currently flashed firmware.
8. Dynamic localization is wired for the main shell, but not every dialog and tool/library-manager string is fully translated yet.
9. No ESP8266/ESP32/AVR/Pico hardware test has been performed. Smoke tests check board profiles and project creation only; they do not prove a real firmware build or upload.
10. The architecture is split into services and board profiles, but third-party plugin loading is not implemented.

## Security notes

- Opening the application does not download toolchains or upload firmware.
- Upload runs only after the user presses Upload.
- Process arguments are passed separately; the application does not use a command shell to execute tool commands.
- Projects and firmware are not automatically deleted.
- Do not commit Wi-Fi passwords or other credentials into public example repositories.

Third-party packages and licenses are listed in `licenses/THIRD-PARTY-NOTICES.md`.
