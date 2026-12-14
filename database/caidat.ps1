# Nạp toàn bộ CSDL theo đúng thứ tự (XÓA và tạo lại database QLVeXemPhim)
# Chạy: powershell -ExecutionPolicy Bypass -File database\caidat.ps1
# Đổi đường dẫn / cổng / mật khẩu cho khớp máy mình
param(
  [string]$Mariadb = "D:\MariaDB\bin\mariadb.exe",
  [int]$Port = 3307,
  [string]$User = "root",
  [string]$Password = ""
)

$ErrorActionPreference = "Stop"
$thuMuc = $PSScriptRoot
$files = @(
  "01_schema.sql",
  "02_seed.sql",
  "phim_suatchieu\procedures.sql",
  "datve_thanhtoan\triggers.sql",
  "datve_thanhtoan\procedures.sql",
  "nguoidung_thongke\views_functions.sql"
  # "nguoidung_thongke\phanquyen.sql"   # bật khi làm phần phân quyền
  # "phim_suatchieu\indexes_explain.sql" # chạy tay để chụp EXPLAIN
)

$thamSo = @("-u", $User, "-P", $Port, "--default-character-set=utf8mb4")
if ($Password) { $thamSo += "-p$Password" }

foreach ($f in $files) {
  Write-Host ">> $f"
  # Dùng lệnh source để client tự đọc file (giữ đúng tiếng Việt UTF-8)
  $duongDan = (Join-Path $thuMuc $f) -replace '\\', '/'
  & $Mariadb @thamSo -e "source $duongDan"
  if ($LASTEXITCODE -ne 0) { throw "Lỗi khi chạy $f" }
}
Write-Host "Xong! Database QLVeXemPhim đã sẵn sàng."
