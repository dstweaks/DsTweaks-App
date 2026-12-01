#define MyAppName "DS Tweaks Free Version"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "DS Tweaks"
#define MyAppExeName "DSTweaks.exe"

[Setup]
AppId={{2904DA4A-FC57-4DBE-A239-A766ADE34F5F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://discord.gg/dstweaks
AppSupportURL=https://discord.gg/dstweaks
AppUpdatesURL=https://github.com/dstweaks/DsTweaks-App/releases
AppComments=Free, open-source Windows optimization utility.
DefaultDirName={autopf}\DS Tweaks Free Version
DefaultGroupName=DS Tweaks Free Version
DisableProgramGroupPage=yes
AllowNoIcons=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\dist\installer
OutputBaseFilename=DS-Tweaks-Free-Version-Setup-{#MyAppVersion}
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
VersionInfoDescription=DS Tweaks Free Version Setup
VersionInfoProductName=DS Tweaks Free Version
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
Name: "{group}\DS Tweaks Free Version"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Comment: "Optimize Windows with DS Tweaks Free Version"
Name: "{group}\Uninstall DS Tweaks Free Version"; Filename: "{uninstallexe}"
Name: "{autodesktop}\DS Tweaks Free Version"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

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
    MsgBox('DS Tweaks Free Version requires 64-bit Windows.', mbError, MB_OK);
    Result := False;
  end;
end;
