# Hướng dẫn demo phần Nguyễn Duy Hoàng

MSSV: 2390600743. Công nghệ hiện tại: C# WinForms .NET 8, MariaDB 11.8, cổng 3307.

## Chạy ứng dụng

Mở `QLVeXemPhim.sln` bằng Visual Studio, build và nhấn F5.
Kết nối được đọc từ `QLVeXemPhim/appsettings.json` của máy demo.
Tài khoản mẫu của ứng dụng: `admin / 123456`, nếu chưa thay mật khẩu.
Không commit mật khẩu root thực tế trong file cấu hình.

## 1. Đăng ký khách hàng

Từ cửa sổ đăng nhập, chọn Đăng ký. Nhập họ tên, SĐT mới, tên đăng nhập mới,
mật khẩu và xác nhận. Email/ngày sinh có thể để trống. Tài khoản luôn có vai trò `khach`.

Hai INSERT dùng một kết nối và một transaction. Lấy `MaKH` bằng LastInsertedId
của lệnh INSERT KhachHang. Chỉ Commit khi đã tạo cả TaiKhoan.
Transaction chưa commit được Dispose và Rollback nếu có lỗi.

Demo lỗi: giữ trùng tên đăng nhập đã có, dùng SĐT mới. Sau khi báo trùng tên,
SELECT KhachHang theo SĐT mới phải không có dòng nào. Không dùng MAX(MaKH) để liên kết.

## 2. Tài khoản

Admin mở Quản trị → Tài khoản. Vai trò admin/nhanvien chọn hồ sơ NhanVien;
vai trò khach chọn hồ sơ KhachHang.

- Thêm: BCrypt.HashPassword trước INSERT. Unique TenDangNhap chặn trùng tên.
- Đổi mật khẩu: chọn dòng, nhập mật khẩu mới, xác nhận. Mật khẩu cũ bị từ chối,
  mật khẩu mới đăng nhập được bằng BCrypt.Verify.
- Xóa: chọn dòng và xác nhận. Lấy MaTK từ dòng bảng, không lấy từ ô tên đang sửa.
  So sánh Phien.MaTK và thêm điều kiện MaTK khác tài khoản phiên trong DELETE.
- Demo bảo vệ: đang đăng nhập admin, chọn chính admin rồi Xóa, hệ thống phải chặn.

Hash thường có tiền tố `$2a$`/`$2b$` và dài 60 ký tự. Không hiển thị mật khẩu gốc.
Giới hạn mật khẩu trong các form: tối thiểu 6 ký tự, tối đa 72 byte UTF-8 để phù hợp BCrypt.

## 3. Nhân viên

Admin mở Quản trị → Nhân viên. Dùng hồ sơ demo riêng để thử thêm/sửa/xóa.

1. Làm mới, thêm họ tên và chức vụ BanVe. SĐT và ngày vào làm cho phép NULL.
2. Chọn dòng vừa thêm, đổi họ tên/chức vụ thành KiemVe, nhấn Sửa.
3. Xóa → No giữ nguyên dữ liệu. Xóa → Yes xóa hồ sơ chưa có liên kết.
4. Nhân viên đang có TaiKhoan hoặc HoaDon bị khóa ngoại chặn xóa.
5. Hồ sơ nhân viên đang đăng nhập được chặn riêng trước thao tác DELETE.

Form không tự tạo tài khoản đăng nhập. Nếu cần, tạo ở form Tài khoản với MaNV tương ứng.

## 4. Thống kê

Admin mở Quản trị → Thống kê doanh thu, chọn tháng/năm và nhấn Xem thống kê.

- Theo ngày: đủ các ngày trong tháng, ngày không có doanh thu là 0.
- Theo tháng: đủ 12 tháng trong năm chọn, tháng trống là 0.
- Theo phim: tất cả thời gian theo view có sẵn. Phạm vi này được ghi rõ trên tab.
- Mỗi tab có bảng và biểu đồ cột. Di chuột xem số tiền chính xác, kéo thanh cuộn nếu cần.
- Ngày/tháng dựa vào HoaDon.NgayLap và trạng thái DaThanhToan. Schema chưa có ngày thanh toán riêng.
- Function doanh thu phim và số vé chỉ tính vé DaDat thuộc hóa đơn DaThanhToan.

Các SELECT thống kê dùng chung transaction RepeatableRead để giữ cùng snapshot.
Tổng ngày và tháng được đối chiếu với fn_DoanhThuThang.
Trên dữ liệu mẫu, tháng 12/2026 và cả năm 2026 là 150000 đồng, phim 1 có 2 vé.
Chọn năm 2000 để demo kỳ trống; bảng ngày/tháng vẫn đủ dòng và biểu đồ báo chưa có doanh thu.

## 5. Phân quyền MariaDB

Chạy phanquyen.sql bằng root nếu máy demo chưa thiết lập, rồi SHOW GRANTS cho role/user.
File dùng CREATE USER IF NOT EXISTS, nên chạy lại không đổi mật khẩu user đã tồn tại.

Tạo kết nối HeidiSQL riêng: 127.0.0.1, cổng 3307, user u_khach.
Mật khẩu trong script mẫu là Khach@123, áp dụng khi user vừa được tạo và chưa đổi.

```sql
SELECT CURRENT_USER(), CURRENT_ROLE(), @@port;
SELECT MaTheLoai, TenTheLoai FROM QLVeXemPhim.TheLoai;
-- Chạy riêng sau khi xác nhận đúng u_khach và r_khach:
INSERT INTO QLVeXemPhim.TheLoai(TenTheLoai) VALUES ('DEMO_HOANG_KHONG_CO_QUYEN');
```

Kết quả INSERT phải là lỗi 1142. SELECT COUNT theo tên demo phải bằng 0.

Phân biệt hai lớp quyền: TaiKhoan.VaiTro điều khiển giao diện WinForms;
các role MariaDB áp dụng cho user kết nối MariaDB. Ứng dụng hiện dùng một kết nối
DB chung lấy từ appsettings.json; ẩn menu không thay thế phân quyền ở server.

## 6. Backup/restore

Xem `database/nguoidung_thongke/backup_restore.md` và hai script backup.ps1,
restore_demo.ps1. Demo xóa bảng trên QLVeXemPhim_RestoreTest.
`database/caidat.ps1` xóa và tạo lại database chính, không dùng để cập nhật riêng phần Hoàng.

## Câu hỏi thường gặp

- Vì sao cộng giá vé cho từng phim? Một hóa đơn có thể chứa vé của nhiều suất/phim,
  nên cộng toàn bộ TongTien sau khi JOIN từng vé sẽ đếm lặp.
- Vì sao ngày/tháng dùng NgayLap? Đây là cột ngày hiện có trong schema; muốn ghi nhận
  theo lúc thanh toán cần cả nhóm thống nhất bổ sung cột và cập nhật luồng thanh toán.
- Vì sao số AUTO_INCREMENT có thể nhảy? INSERT đã cấp số rồi Rollback có thể để khoảng trống.
- Vì sao không xóa nhân viên đã bán vé? Khóa ngoại HoaDon.MaNV giữ lịch sử người lập hóa đơn.
- Backup có chứa user MariaDB không? Dump riêng QLVeXemPhim không bao gồm user/role của server.

## Trạng thái kiểm tra

Các luồng tài khoản, đăng ký, role u_khach và backup/restore đã được người dùng xác nhận.
Kiểm thử tự động bổ sung trên database tạm đã kiểm tra CRUD nhân viên, khóa ngoại,
thống kê 150000 đồng, kỳ trống, tháng 2 nhuận và render các biểu đồ.
Database tạm được dọn sau kiểm thử. Số bản ghi database chính giữ nguyên trước/sau.
