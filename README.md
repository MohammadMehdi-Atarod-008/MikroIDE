# MikroIDE

A bilingual WPF/.NET 10 IDE foundation for Embedded C/C++ with an ESP8266-first workflow.

- Persian guide: [docs/README.fa.md](docs/README.fa.md)
- English guide: [docs/README.en.md](docs/README.en.md)
- Visual Studio solution: `MikroIDE.sln`
- One-click build and launch: `BUILD-MikroIDE.bat`
- Launch an already-built portable version: `RUN-MikroIDE.bat`
- Build script: `scripts/Build-MikroIDE.ps1`
- Application logo and Windows icon: `src/MikroIDE/Assets/`
- Third-party notices: `licenses/THIRD-PARTY-NOTICES.md`

This is an executable MVP, not yet a complete implementation of the full feature specification. See the limitation list in the guides. The WPF app was not built in the Linux authoring environment; run `BUILD-MikroIDE.bat` on Windows 10/11 x64 to restore, compile, smoke-test, publish, package, and automatically launch the portable build. The main window starts maximized.
