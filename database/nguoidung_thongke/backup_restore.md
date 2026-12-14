# Backup / Restore — Nguyễn Duy Hoàng

Chạy trong PowerShell, thư mục gốc dự án. Đổi `-P 3307` nếu máy bạn dùng cổng khác.

## Backup (sao lưu cả dữ liệu, procedure, trigger, function)

```powershell
D:\MariaDB\bin\mariadb-dump.exe -u root -P 3307 --routines --triggers --databases QLVeXemPhim --result-file=backup\QLVeXemPhim.sql
```

## Restore

```powershell
Get-Content backup\QLVeXemPhim.sql -Raw | D:\MariaDB\bin\mariadb.exe -u root -P 3307
```

## TODO (Hoàng)
- Demo: xóa 1 bảng → restore → dữ liệu trở lại
- Tìm hiểu thêm `mariadb-backup` (sao lưu nóng, riêng của MariaDB) để đưa vào báo cáo
