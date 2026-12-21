# Ghi chú thuyết trình — Nguyễn Duy Hoàng

Bộ slide có 11 trang, gồm trang bìa và nội dung module Người dùng, Thống kê, Phân quyền, Backup/Restore.
Bản PowerPoint 11 slide, có ghi chú thuyết trình và biểu đồ chỉnh sửa được: [Mở bộ slide](QLVeXemPhim_NguyenDuyHoang.pptx).

Bản online: page://page_da497cf37610819180c4b931f8c1824d

## 1. Quản lý vé xem phim

Người dùng và thống kê

### Gợi ý trình bày

Em trình bày phần Người dùng và Thống kê, cùng demo phân quyền MariaDB và sao lưu, phục hồi.

### Nguồn

Phân công Nguyễn Duy Hoàng, MSSV 2390600743, tài liệu người dùng cung cấp.

## 2. Phạm vi phần việc của Hoàng

Các chức năng cùng sử dụng schema và lớp kết nối hiện có

### Gợi ý trình bày

Em tận dụng Db và Phien, cùng các form đã có trong repository. Phần đặt vé và phim vẫn do các thành viên phụ trách.

### Nguồn

README.md: phân công nhóm.
Forms/NguoiDung, Forms/ThongKe và database/nguoidung_thongke.

## 3. Đăng ký lưu hai bảng trong một transaction

Một lần đăng ký tạo hồ sơ khách hàng và tài khoản liên kết

### Gợi ý trình bày

Hai MySqlCommand dùng chung MySqlConnection và MySqlTransaction. ID lấy từ lệnh INSERT vừa chạy, tránh tìm bằng MAX.
Khi chưa Commit mà có lỗi, Dispose transaction thực hiện rollback. Demo dùng tên đăng nhập trùng và số điện thoại mới.

### Nguồn

Forms/NguoiDung/FrmDangKy.cs: btnDangKy_Click.
Người dùng xác nhận đăng ký thành công, liên kết đúng và kiểm tra rollback bằng 0.

## 4. Tài khoản dùng BCrypt và kiểm tra phiên

Mật khẩu lưu dưới dạng hash và được kiểm tra khi đăng nhập

### Gợi ý trình bày

Tên đăng nhập có thể sửa trên ô nhập nhưng thao tác đổi mật khẩu và xóa lấy khóa chính từ dòng trong bảng.
Xóa tài khoản đang đăng nhập bị chặn trước hộp xác nhận, và câu DELETE cũng có điều kiện MaTK khác tài khoản trong phiên.

### Nguồn

Forms/NguoiDung/FrmTaiKhoan.cs.
Forms/FrmDangNhap.cs và Data/Phien.cs.
Kết quả đổi mật khẩu và xóa do người dùng xác nhận trong phiên làm việc.

## 5. Quản lý nhân viên giữ ràng buộc dữ liệu

Admin thao tác trên hồ sơ NhanVien từ menu Quản trị

### Gợi ý trình bày

Số điện thoại và ngày vào làm cho phép để trống theo schema. Chức vụ có QuanLy, BanVe và KiemVe.
Form không tự xóa tài khoản hoặc hóa đơn khi xóa nhân viên. Tạo hồ sơ nhân viên và tạo tài khoản đăng nhập là hai chức năng riêng.

### Nguồn

database/01_schema.sql: NhanVien, fk_hd_nv và fk_tk_nv.
Forms/NguoiDung/FrmNhanVien.cs và Forms/FrmMain.cs.

## 6. Thống kê theo ngày lập hóa đơn

Bảng ngày và tháng dùng kỳ được chọn, bảng phim dùng toàn bộ thời gian

### Gợi ý trình bày

Dữ liệu ngày và tháng lấy từ v_DoanhThuTheoNgay và v_DoanhThuTheoThang. Function fn_DoanhThuThang cung cấp tổng để đối chiếu.
Các truy vấn trong form dùng cùng transaction RepeatableRead. Biểu đồ GDI+ không cần thêm gói thư viện.
NgayLap là ngày lập hóa đơn. Schema hiện chưa có cột thời điểm thanh toán riêng.

### Nguồn

Forms/ThongKe/ThongKeDuLieu.cs, FrmThongKe.cs và BieuDoDoanhThu.cs.
database/nguoidung_thongke/views_functions.sql.

## 7. Dữ liệu mẫu cho doanh thu 150.000 đồng

Hai vé giá 75.000 đồng thuộc hóa đơn đã thanh toán

### Gợi ý trình bày

Đây là dữ liệu mẫu để kiểm tra chức năng, không phải doanh thu vận hành thực tế của rạp.
Tổng hóa đơn đã thanh toán, tổng ngày, tổng tháng và tổng theo phim đều đã được kiểm tra bằng 150000.
fn_DoanhThuPhim(1) trả về 150000 và fn_SoVeDaBan(1) trả về 2.

### Nguồn

database/02_seed.sql: bốn phim, một hóa đơn 150000 và hai vé 75000.
Người dùng xác nhận bốn tổng bằng 150000 và các function đúng.
Kiểm thử tích hợp database tạm: ThongKeDuLieu.Doc trả về 150000.

## 8. Role giới hạn quyền trong MariaDB

Tài khoản u_khach đọc được thể loại và bị chặn khi thêm dữ liệu

### Gợi ý trình bày

SHOW GRANTS cho user xác nhận role được gán. SHOW GRANTS cho role cho thấy quyền trên bảng.
Mở kết nối riêng bằng u_khach, xác nhận CURRENT_USER, CURRENT_ROLE và cổng 3307 trước khi chạy INSERT.
Lỗi 1142 là kết quả mong đợi của demo. SELECT COUNT theo tên thể loại thử bằng 0.

### Nguồn

database/nguoidung_thongke/phanquyen.sql.
Ảnh HeidiSQL do người dùng cung cấp: SELECT thành công và INSERT command denied, lỗi 1142.

## 9. Backup và restore trên database thử

Bản sao lưu giữ dữ liệu, view, routine và trigger của database

### Gợi ý trình bày

Bản backup đã có kích thước 41720 byte và dòng Dump completed. Restore thử có 10 bảng, 3 view, doanh thu 150000 và 2 vé.
Dump có lệnh USE nên phải chuyển database đích trong bản sao SQL trước khi nạp. Chọn database khác trong giao diện HeidiSQL chưa đủ.
Sau demo, database gốc vẫn có 2 vé. Script restore_demo.ps1 từ chối tên database ứng dụng. User/role MariaDB được thiết lập riêng bằng phanquyen.sql.

### Nguồn

database/nguoidung_thongke/backup_restore.md, backup.ps1 và restore_demo.ps1.
Người dùng xác nhận kết quả backup, restore thử và demo xóa bảng trong phiên làm việc.

## 10. Phân biệt quyền giao diện và quyền database

Kết quả demo cần được giải thích đúng theo kiến trúc hiện tại

### Gợi ý trình bày

Ứng dụng hiện sử dụng tài khoản DB chung trong appsettings.json. Vai trò ứng dụng không tự chuyển tài khoản kết nối sang u_khach hoặc u_nhanvien.
Đây là giới hạn cần nói rõ khi giảng viên hỏi về bảo mật. Hướng phát triển là tách dịch vụ trung gian và cấp quyền DB phù hợp.
Một giới hạn thống kê khác là chưa có ngày thanh toán riêng, nên doanh thu ngày/tháng hiện theo NgayLap.

### Nguồn

Data/Db.cs, Data/Phien.cs, Forms/FrmMain.cs và phanquyen.sql.
Chuỗi kết nối trên máy dùng cùng user DB cho các vai trò ứng dụng. Không đưa mật khẩu vào slide.

## 11. Trình tự demo trước giảng viên

Mỗi bước có thao tác và kết quả quan sát được

### Gợi ý trình bày

Trước giờ trình bày, mở sẵn Visual Studio, HeidiSQL hai kết nối root/u_khach và PowerShell ở thư mục repository.
Dùng hồ sơ thử riêng khi tạo/xóa tài khoản và nhân viên. Chuẩn bị file backup đã kiểm tra và database RestoreTest.
Nếu dữ liệu có giao dịch mới, đọc số liệu thực tế từ form và câu kiểm tra, không cố ép về số liệu mẫu bằng caidat.ps1.

### Nguồn

docs/Hoang_Demo.md.
database/nguoidung_thongke/kiemtra.sql và backup_restore.md.
