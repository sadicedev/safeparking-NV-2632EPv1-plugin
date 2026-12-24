; Bộ cài nhỏ cho plugin barrier NV-2632EPv1 (Inno Setup 6/7). CHƯA biên dịch/chạy thử.
; Chỉ chép plugin vào <thư mục cài SafeParking>\Plugins\Barrier\NV2632EPv1. Không đụng file nào khác, không tạo mục gỡ cài đặt riêng.
; Cài lần đầu khi SPL đang chạy: được (thư mục chưa được nạp). SPL chỉ nạp plugin lúc khởi động -> xong thì tắt và mở lại SPL.
; Cài ĐÈ phiên bản mới khi SPL đang chạy: file DLL đang bị khóa -> phải tắt SPL trước.
[Setup]
AppId={{BF96892A-19F6-43A3-A7C9-F3F53F2CE9EA}
AppName=SafeParking - Plugin barrier NV-2632EPv1
AppVersion=1.0.0
DefaultDirName={code:GetSafeParkingDir}
OutputDir=out
OutputBaseFilename=NV-2632EPv1-Plugin-Setup
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
Uninstallable=no
CreateUninstallRegKey=no
DisableProgramGroupPage=yes
DisableReadyPage=yes
DirExistsWarning=no
AppendDefaultDirName=no
Compression=lzma2

[Files]
Source: "out\plugin\*"; DestDir: "{app}\Plugins\Barrier\NV2632EPv1"; Flags: recursesubdirs createallsubdirs ignoreversion

[Code]
// Thư mục cài của SafeParking: đọc từ mục gỡ cài đặt của bộ cài chính (Inno: "Inno Setup: App Path"), thiếu thì mặc định Program Files\SafeParking. Người dùng chọn lại được.
function GetSafeParkingDir(Param: String): String;
var P: String;
begin
  Result := ExpandConstant('{autopf}\SafeParking');
  if RegQueryStringValue(HKLM64, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\SafeParking_is1', 'Inno Setup: App Path', P) and (P <> '') then Result := P
  else if RegQueryStringValue(HKLM32, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\SafeParking_is1', 'Inno Setup: App Path', P) and (P <> '') then Result := P;
end;

// Không cho chép nhầm vào thư mục không phải SafeParking.
function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if CurPageID = wpSelectDir then
    if not FileExists(AddBackslash(WizardDirValue) + 'SafeParking.LegacyFast.exe') then
    begin
      MsgBox('Không thấy SafeParking.LegacyFast.exe trong thư mục này. Hãy chọn đúng thư mục cài SafeParking.', mbError, MB_OK);
      Result := False;
    end;
end;
