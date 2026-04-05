#define MyAppName "EasyScreenshot"
#define MyAppVersion "1.1.0"
#define MyAppPublisher "Purrty77"
#define MyAppURL "https://github.com/Purrty77/EasyScreenshot"
#define MyAppExeName "EasyScreenshot.exe"
#define MyInstallerName "EasyScreenshot.Setup"

#ifndef SourceDir
  #define SourceDir "artifacts\publish"
#endif

#ifndef OutputDir
  #define OutputDir "artifacts\installer"
#endif

[Setup]
AppId={{8E456BBC-4C7A-4E11-BB11-5BC57198F117}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
DisableProgramGroupPage=yes
LicenseFile=
OutputDir={#OutputDir}
OutputBaseFilename={#MyInstallerName}
SetupIconFile=EasyScreenshot\Assets\EasyScreenshot.ico
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern
UsePreviousAppDir=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
Source: "{#SourceDir}\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\EasyScreenshot"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall EasyScreenshot"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch EasyScreenshot"; Flags: nowait postinstall skipifsilent
