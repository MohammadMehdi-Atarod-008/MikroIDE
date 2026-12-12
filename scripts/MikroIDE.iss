#define MyAppName "MikroIDE"
#define MyAppVersion "1.0.3"
#define MyAppPublisher "MikroIDE Project"
#define MyAppExeName "MikroIDE.exe"

[Setup]
AppId={{89E2D43B-5BB8-4B84-9D6C-7C8D85CC60B1}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\MikroIDE
DefaultGroupName=MikroIDE
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\artifacts\installer
OutputBaseFilename=MikroIDE-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
SetupIconFile=..\src\MikroIDE\Assets\MikroIDE.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\artifacts\self-contained\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\MikroIDE"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\MikroIDE"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch MikroIDE"; Flags: postinstall nowait skipifsilent

[UninstallDelete]
; Keep user settings, projects, and installed board packages in AppData.
