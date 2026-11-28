#define BuildDir "..\src\ASCOM.HUBOI.Telescope\bin\Release"
#define AppExeName "ASCOM.HuboiFix.exe"
#define AppVersion GetVersionNumbersString(BuildDir + "\" + AppExeName)
#define AppTitle "Hubo-i (fixed) ASCOM Telescope Driver"

[Setup]
AppId={{E60AE6AF-729F-4A95-B9B7-2DDE85A17034}
AppName={#AppTitle}
AppVersion={#AppVersion}
AppVerName={#AppTitle} {#AppVersion}
VersionInfoVersion={#AppVersion}
DefaultDirName={commoncf32}\ASCOM\Telescope\HuboiFix
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=admin
OutputDir=..\dist
OutputBaseFilename=HuboiFix-Setup-{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName={#AppTitle}
UninstallDisplayIcon={app}\{#AppExeName}

[Files]
Source: "{#BuildDir}\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\{#AppExeName}.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#BuildDir}\ASCOM.HuboiFix.Telescope.dll"; DestDir: "{app}"; Flags: ignoreversion

[Run]
Filename: "{app}\{#AppExeName}"; Parameters: "/register"; Flags: runhidden waituntilterminated

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM {#AppExeName}"; Flags: runhidden waituntilterminated; RunOnceId: "StopDriver"
Filename: "{app}\{#AppExeName}"; Parameters: "/unregister"; Flags: runhidden waituntilterminated; RunOnceId: "UnregisterDriver"

[Code]
function InitializeSetup(): Boolean;
var
  Util: Variant;
begin
  Result := False;
  try
    Util := CreateOleObject('ASCOM.Utilities.Util');
  except
    MsgBox('The ASCOM Platform was not found. Install ASCOM Platform 6.5 or later, then run this setup again.', mbCriticalError, MB_OK);
    Exit;
  end;
  if not Util.IsMinimumRequiredVersion(6, 5) then
  begin
    MsgBox('ASCOM Platform 6.5 or later is required.', mbCriticalError, MB_OK);
    Exit;
  end;
  Result := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#AppExeName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Result := '';
end;
