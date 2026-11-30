#define MyAppName "DS Tweaks"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "DS Tweaks"
#define MyAppExeName "DSTweaks.exe"

[Setup]
AppId={{72FB3331-9F6E-4D88-ACF0-9E9C13FB6885}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://discord.gg/dstweaks
AppSupportURL=https://discord.gg/dstweaks
AppUpdatesURL=https://github.com/dstweaks/DsTweaks-App/releases
AppComments=Free, open-source Windows optimization utility.
DefaultDirName={autopf}\DS Tweaks
DefaultGroupName=DS Tweaks
DisableProgramGroupPage=yes
AllowNoIcons=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\dist\installer
OutputBaseFilename=DS-Tweaks-Setup-{#MyAppVersion}
SetupIconFile=..\assets\app.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
WizardImageFile=wizard.bmp
WizardSmallImageFile=wizard-small.bmp
SetupLogging=yes
CloseApplications=yes
RestartApplications=no
MinVersion=10.0.17763
VersionInfoVersion=1.0.0.0
VersionInfoCompany=DS Tweaks
VersionInfoDescription=DS Tweaks Setup
VersionInfoProductName=DS Tweaks
VersionInfoProductVersion=1.0.0
VersionInfoCopyright=Copyright (C) 2026 DS Tweaks

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\DSTweaks.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "README.txt"; DestDir: "{app}"; Flags: ignoreversion isreadme

[Icons]
Name: "{group}\DS Tweaks"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Comment: "Optimize Windows with DS Tweaks"
Name: "{group}\Uninstall DS Tweaks"; Filename: "{uninstallexe}"
Name: "{autodesktop}\DS Tweaks"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch DS Tweaks"; Flags: nowait postinstall skipifsilent

[Messages]
WelcomeLabel1=Welcome to [name]
WelcomeLabel2=This will install [name] [version] on your PC.%n%nFree, open-source Windows optimization. No key, no login, no telemetry. Administrator rights are required.%n%nIt is recommended to close other applications before continuing.
FinishedHeadingLabel=Ready to optimize
FinishedLabel=Setup has finished installing [name]. Use the desktop or Start Menu shortcut to launch it.

[Code]
function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsWin64 then
  begin
    MsgBox('DS Tweaks requires 64-bit Windows.', mbError, MB_OK);
    Result := False;
  end;
end;
