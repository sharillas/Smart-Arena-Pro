; ============================================================
; Smart Arena Pro - Inno Setup installer
; Self-contained .NET EXE (sem dependencias) + FFmpeg nativo
; ============================================================
#define MyAppName "Smart Arena Pro"
#define MyAppVersion "2.7.0"
#define MyAppPublisher "SmartChoice"
#define MyAppExeName "SmartArenaPro.exe"

[Setup]
AppId={{8F1D7B6A-9C2E-4E3A-B5D0-6E7A1F2C3D44}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\Smart Arena Pro
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=SmartArenaPro-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}
SetupIconFile=..\src\SmartArenaPro.App\Assets\app-icon.ico
LicenseFile=..\LICENSE
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\Portuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\SmartArenaPro.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\publish\FFmpeg\*.dll"; DestDir: "{app}\FFmpeg"; Flags: ignoreversion
; VC++ Redistributable (runtime para as DLLs FFmpeg/MSVC)
Source: "..\installer\redist\vc_redist.x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall skipifsourcedoesntexist; Check: NeedsVcRedist

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
function NeedsVcRedist: Boolean;
var
  vcMajor: Cardinal;
begin
  Result := True;
  if RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\x64', 'Major', vcMajor) then
    if vcMajor >= 14 then
      Result := False;
end;







