; Inno Setup script for Classroom Booking 1.0.0
#define MyAppName "Classroom Booking"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Учебный проект"
#define MyAppExeName "ClassroomBooking.exe"

; Папки указаны относительно расположения этого .iss-файла.
#define ProjectReleaseDir "..\ClassroomBooking\ClassroomBooking\bin\Release"
#define ReleaseOutputDir "."

[Setup]
AppId={{8F4B2C1A-9D3E-4A7B-B6C5-1E2F3A4B5C6D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\ClassroomBooking
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
PrivilegesRequired=admin
OutputDir={#ReleaseOutputDir}
OutputBaseFilename=ClassroomBooking_Setup_1.0.0
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "Создать ярлык на рабочем столе"; GroupDescription: "Дополнительные значки:"; Flags: unchecked

[Files]
Source: "{#ProjectReleaseDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb,*.xml"
Source: "README.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "RELEASE_NOTES.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Удалить {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Запустить Classroom Booking"; Flags: nowait postinstall skipifsilent
