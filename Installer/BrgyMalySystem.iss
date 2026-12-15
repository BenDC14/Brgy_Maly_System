; Inno Setup 6 Script — Barangay Maly Information Management System
; Compile using ISCC.exe or run Installer\Build-Release.ps1

#define MyAppName "Barangay Maly Information Management System"
#define MyAppShortName "Barangay Maly System"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Barangay Maly, San Mateo, Rizal"
#define MyAppExeName "Brgy_Maly_System.exe"

[Setup]
AppId={{8D4F6A2B-1E3C-4B89-9D7A-4C5E21F09B3E}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} v{#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName=C:\BrgyMalySystem
DisableDirPage=no
DefaultGroupName={#MyAppShortName}
AllowNoIcons=yes
OutputDir=..\ReleaseOutput
OutputBaseFilename=Brgy_Maly_System_Setup_v1.0
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
UninstallDisplayName={#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesAllowed=x86compatible x64compatible

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Dirs]
; Allow standard Windows users (staff / Super Admins) to write dbconfig.dat inside install dir without elevation
Name: "{app}"; Permissions: users-modify

[Files]
; Compiled Release binaries and dependencies (excludes debug symbols, XML docs, and local dbconfig.dat)
Source: "..\Brgy_Maly_System\bin\Release\*"; DestDir: "{app}"; Excludes: "*.pdb,*.xml,dbconfig.dat,*.vshost.*"; Flags: ignoreversion recursesubdirs createallsubdirs
; Official blank import templates only (excludes internal QA test fixtures)
Source: "..\Brgy_Maly_System\Templates\HouseholdImportTemplate.xlsx"; DestDir: "{app}\Templates"; Flags: ignoreversion
Source: "..\Brgy_Maly_System\Templates\HouseholdImportTemplate.csv"; DestDir: "{app}\Templates"; Flags: ignoreversion
Source: "..\Brgy_Maly_System\Templates\ResidentImportTemplate.xlsx"; DestDir: "{app}\Templates"; Flags: ignoreversion
Source: "..\Brgy_Maly_System\Templates\ResidentImportTemplate.csv"; DestDir: "{app}\Templates"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppShortName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{group}\Uninstall {#MyAppShortName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppShortName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppShortName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function IsDotNet48Installed(): Boolean;
var
  releaseVal: Cardinal;
begin
  Result := False;
  if RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', releaseVal) then
  begin
    Result := (releaseVal >= 528040);
  end;
end;

function InitializeSetup(): Boolean;
begin
  Result := True;
  if not IsDotNet48Installed() then
  begin
    MsgBox('Microsoft .NET Framework 4.8 or later was not detected on this computer.' + #13#10 + #13#10 +
           'Windows 10 (May 2019 Update+) and Windows 11 include .NET Framework 4.8 by default.' + #13#10 +
           'Please install .NET Framework 4.8 Runtime before continuing.', mbError, MB_OK);
    Result := False;
  end;
end;
