#define AppVersion "1.1"
#define AppName "ECV - Elite Company Vendas"
#define AppExe "SuperMarketManager.UI.exe"

[Setup]
AppId={{8D15B027-F52A-4982-9C92-9927A7713BA9}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Elite Company
AppPublisherURL=https://elitecompany.co.mz
AppSupportURL=https://elitecompany.co.mz/suporte
AppUpdatesURL=https://elitecompany.co.mz
AppCopyright=Copyright (C) 2025 Elite Company
UninstallDisplayName={#AppName} v{#AppVersion}
UninstallDisplayIcon={app}\{#AppExe}

DefaultDirName={autopf}\ECVendas
DefaultGroupName=Elite Company Vendas

OutputDir=.\Installer
OutputBaseFilename=Instalar_ECVendas_v{#AppVersion}
SetupIconFile=icone_ecv1.ico

Compression=lzma2
SolidCompression=yes
WizardStyle=modern

PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64
MinVersion=10.0

; Fecha processos da app antes de instalar/desinstalar
CloseApplications=yes
CloseApplicationsFilter=*.exe

LanguageDetectionMethod=uilanguage
ShowLanguageDialog=auto

[Languages]
Name: "portuguese"; MessagesFile: "compiler:Languages\Portuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar um ícone no Ambiente de Trabalho"; GroupDescription: "Ícones Adicionais:"

[Files]
; Ficheiros da aplicação (exclui debug e configuração de desenvolvimento)
Source: "PublishOutput_Corrigido\*"; DestDir: "{app}"; \
  Excludes: "*.pdb,*.xml,appsettings.Development.json"; \
  Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
; Pasta de dados persistente — não é removida ao desinstalar
Name: "{commonappdata}\ECVendas\Data"; Flags: uninsneveruninstall

[Icons]
Name: "{group}\{#AppName}";         Filename: "{app}\{#AppExe}"
Name: "{group}\Desinstalar ECVendas"; Filename: "{uninstallexe}"
Name: "{group}\Suporte Elite Company"; Filename: "https://elitecompany.co.mz"
Name: "{autodesktop}\{#AppName}";    Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; \
  Description: "Iniciar {#AppName}"; \
  Flags: nowait postinstall skipifsilent

[Code]

// ----------------------------------------------------------------
// Verificação do .NET 8 Runtime
// ----------------------------------------------------------------
function IsDotNet8Installed: Boolean;
var
  KeyPath: String;
  Value:   String;
begin
  Result := False;
  KeyPath := 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedhost';
  if RegQueryStringValue(HKLM, KeyPath, 'Version', Value) then
    Result := Pos('8.', Value) = 1;
end;

function InitializeSetup(): Boolean;
var
  ErrorCode: Integer;
begin
  Result := True;
  if not IsDotNet8Installed then begin
    if MsgBox(
      '.NET 8 Runtime não foi encontrado neste computador.' + #13#10 + #13#10 +
      'O ECV - Elite Company Vendas requer o .NET 8 Runtime para funcionar.' + #13#10 +
      'Deseja abrir a página de download da Microsoft?',
      mbConfirmation, MB_YESNO) = IDYES then
    begin
      ShellExec('open',
        'https://dotnet.microsoft.com/download/dotnet/8.0',
        '', '', SW_SHOW, ewNoWait, ErrorCode);
    end;
    Result := False;
  end;
end;

// ----------------------------------------------------------------
// Gestão da base de dados SQLite
// Copia o DB inicial para {commonappdata} apenas se não existir,
// preservando dados de versões anteriores em upgrades.
// ----------------------------------------------------------------
procedure InitializeDatabase;
var
  SrcDB:  String;
  DestDB: String;
begin
  SrcDB  := ExpandConstant('{app}\ecv.db');
  DestDB := ExpandConstant('{commonappdata}\ECVendas\Data\ecv.db');

  if not FileExists(DestDB) then
  begin
    if FileExists(SrcDB) then
      FileCopy(SrcDB, DestDB, False)
    else
      MsgBox(
        'Aviso: ficheiro de base de dados inicial não encontrado em:' + #13#10 +
        SrcDB + #13#10 + #13#10 +
        'A aplicação criará uma nova base de dados ao iniciar.',
        mbInformation, MB_OK);
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    InitializeDatabase;
end;
