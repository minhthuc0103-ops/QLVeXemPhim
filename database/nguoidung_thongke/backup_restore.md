# Backup và restore — Nguyễn Duy Hoàng

Database ứng dụng: `QLVeXemPhim`, kết nối `127.0.0.1:3307`.
Đường dẫn MariaDB trên máy đã kiểm tra: `C:\Program Files\MariaDB 11.8\bin`.
Các script nhận mật khẩu qua lời nhắc của MariaDB client, không ghi mật khẩu vào lệnh.

## 1. Backup

Mở PowerShell và chạy từ thư mục gốc repository:

```powershell
Set-Location -LiteralPath 'D:\CSDLNC\QLVeXemPhim'
powershell -ExecutionPolicy Bypass -File '.\database\nguoidung_thongke\backup.ps1'
```

Nhập mật khẩu root. Script tạo file mới có ngày giờ trong `backup/`, sao lưu bảng,
dữ liệu, view, procedure, function, trigger và event. `--single-transaction` phù hợp
với các bảng InnoDB hiện có. Trong lúc backup, không chạy lệnh tạo/xóa/sửa cấu trúc bảng.

Kết quả phải có mã thoát 0, file không rỗng và dòng `Dump completed` cuối file.
File SQL backup nằm trong `.gitignore`; tài khoản/role MariaDB được thiết lập riêng
bằng `phanquyen.sql`, không nằm trong bản dump của riêng database ứng dụng.

Nếu cài MariaDB ở chỗ khác, truyền `-MariaDbBin 'duong-dan\bin'`.
Có thể truyền `-Port`, `-Server`, `-User`, `-OutDir` tương ứng máy demo.

## 2. Restore vào database thử

Thay đường dẫn sau bằng file backup vừa tạo:

```powershell
powershell -ExecutionPolicy Bypass -File '.\database\nguoidung_thongke\restore_demo.ps1' -BackupFile 'D:\CSDLNC\QLVeXemPhim\backup\QLVeXemPhim_20261221_102515.sql'
```

Script đọc bản gốc, tạo bản SQL riêng có database đích `QLVeXemPhim_RestoreTest`,
rồi nạp bằng `mariadb.exe --execute="source ..."`. Cách này giữ nguyên UTF-8,
không truyền nội dung SQL qua pipeline `Get-Content` của Windows PowerShell.

Chỉ dùng dump một database của dự án đã kiểm tra. Restore nạp lại toàn bộ database
thử về trạng thái trong backup. Tham số `-DatabaseTest` chỉ nhận tên database thử
đúng mẫu; script từ chối tên `QLVeXemPhim`.

## 3. Demo xóa bảng rồi phục hồi

Trong HeidiSQL, kết nối root, chạy từng câu riêng và chụp ảnh từng bước:

```sql
-- Trước khi xóa: dữ liệu mẫu có 2 vé.
SELECT * FROM QLVeXemPhim_RestoreTest.Ve;

-- Thao tác demo chỉ trên database thử.
DROP TABLE QLVeXemPhim_RestoreTest.Ve;

-- Lỗi 1146 là kết quả dự kiến sau khi xóa bảng.
SELECT * FROM QLVeXemPhim_RestoreTest.Ve;
```

Chạy lại lệnh restore ở bước 2. Sau đó kiểm tra:

```sql
USE QLVeXemPhim_RestoreTest;
SELECT COUNT(*) AS SoVe FROM Ve;
SELECT fn_DoanhThuPhim(1) AS DoanhThu, fn_SoVeDaBan(1) AS SoVeDaBan;
SELECT TRIGGER_NAME FROM information_schema.TRIGGERS
WHERE TRIGGER_SCHEMA = DATABASE() AND EVENT_OBJECT_TABLE = 've';
SELECT COUNT(*) AS SoVeDatabaseGoc FROM QLVeXemPhim.Ve;
```

Với snapshot mẫu đã demo: 2 vé, doanh thu 150000, số vé đã bán 2, hai trigger
`trg_Ve_KiemTra` và `trg_Ve_KhongKhoiPhuc`; database gốc vẫn có 2 vé.
Nếu phát sinh giao dịch mới sau backup, dữ liệu restore phản ánh thời điểm backup.

## 4. Ảnh để đưa vào thuyết trình

1. File backup và dòng hoàn tất trong PowerShell.
2. Hai vé trên database thử trước khi xóa.
3. Lỗi 1146 sau khi xóa bảng.
4. Restore thành công trong PowerShell.
5. Hai vé, function và trigger đã trở lại.

Các kết quả trên đã được người dùng xác nhận trong phiên làm việc ngày 21/12/2026.
