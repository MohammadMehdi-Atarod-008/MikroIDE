# Third-party notices

MikroIDE uses the following third-party packages. Package versions are pinned in `src/MikroIDE/MikroIDE.csproj`.

| Package | Version | Purpose | License / notice |
|---|---:|---|---|
| AvalonEdit | 6.3.1.120 | WPF source-code editor | MIT; copyright and license notices are provided by the package authors. |
| Microsoft.Data.Sqlite | 10.0.15 | SQLite ADO.NET provider | MIT; Microsoft .NET project. |
| System.IO.Ports | 10.0.15 | Windows serial-port access | MIT; Microsoft .NET project. |
| .NET 10 / WPF | Windows SDK/runtime | Desktop framework | Microsoft .NET license terms. |
| Arduino CLI | External tool, installed separately | Build, upload, cores, and library commands | Arduino CLI is distributed under its own open-source license; see its official distribution package. |

The application does not redistribute Arduino CLI, ESP8266/ESP32 board cores, GCC toolchains, esptool, or third-party Arduino libraries. These are installed by the user through their respective distributors or Arduino CLI. Their licenses remain the responsibility of their authors and package maintainers.

This notice is a practical dependency summary, not legal advice. Preserve upstream license and copyright files when redistributing third-party binaries.
