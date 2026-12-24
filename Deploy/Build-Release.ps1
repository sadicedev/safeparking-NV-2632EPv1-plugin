# Đóng gói plugin barrier NV-2632EPv1 thành bộ cài nhỏ (chép vào thư mục cài SafeParking, KHÔNG cần tắt SPL khi cài lần đầu).
# Chạy trên máy dev có .NET 10 SDK:  powershell -ExecutionPolicy Bypass -File Deploy\Build-Release.ps1
# Có Inno Setup 6/7 (ISCC.exe) thì tạo luôn Deploy\out\NV-2632EPv1-Plugin-Setup.exe. CHƯA chạy thử.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$proj = Join-Path $root 'src\SafeParking.Barrier.NV2632EPv1\SafeParking.Barrier.NV2632EPv1.csproj'
$out  = Join-Path $PSScriptRoot 'out\plugin'
if (Test-Path $out) { Remove-Item $out -Recurse -Force }
New-Item -ItemType Directory -Path $out | Out-Null

# Build thường (giống SPL làm với các plugin khác), KHÔNG publish: lấy cả thư mục runtimes\win (System.IO.Ports bản Windows nằm đó).
dotnet build $proj -c Release
if ($LASTEXITCODE -ne 0) { throw 'dotnet build thất bại' }
$bin = Join-Path $root 'src\SafeParking.Barrier.NV2632EPv1\bin\Release\net10.0'
# Contract do SPL cung cấp lúc chạy: không đưa vào thư mục plugin.
Get-ChildItem $bin -Recurse -File | Where-Object { $_.Name -ne 'SafeParking.Hardware.Contracts.dll' -and $_.Name -ne 'SafeParking.Hardware.Contracts.pdb' } | ForEach-Object {
    $rel = $_.FullName.Substring($bin.Length).TrimStart('\')
    $dst = Join-Path $out $rel
    New-Item -ItemType Directory -Path (Split-Path $dst) -Force | Out-Null
    Copy-Item $_.FullName $dst
}
foreach ($n in @('SafeParking.Barrier.NV2632EPv1.dll')) { if (-not (Test-Path (Join-Path $out $n))) { throw "Thiếu $n trong $out" } }
Write-Host "Plugin: $out"

$iscc = @("$env:ProgramFiles\Inno Setup 7\ISCC.exe","${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe","$env:ProgramFiles\Inno Setup 6\ISCC.exe","${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe") | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue; if ($cmd) { $iscc = $cmd.Source } }
if ($iscc) { & $iscc (Join-Path $PSScriptRoot 'NV2632EPv1-Plugin.iss'); Write-Host 'Setup: Deploy\out\NV-2632EPv1-Plugin-Setup.exe' }
else { Write-Host 'Chưa tìm thấy Inno Setup (ISCC.exe) -> bỏ qua tạo Setup.exe. Thư mục plugin vẫn dùng được: chép Deploy\out\plugin vào <thư mục cài SafeParking>\Plugins\Barrier\NV2632EPv1.' }
