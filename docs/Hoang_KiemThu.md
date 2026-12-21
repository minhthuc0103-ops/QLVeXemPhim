# Kết quả kiểm thử phần Hoàng

Lần kiểm tra giao diện cuối: 12/21/2026 20:01:48

## Build và kiểm thử chức năng

- Build project WinForms .NET 8 thành công, 0 lỗi và 0 cảnh báo.
- Kiểm thử CRUD nhân viên trên database tạm đã qua: thêm, sửa, lưu NULL, hủy xóa, chặn xóa khi có khóa ngoại, chặn xóa hồ sơ phiên, xóa hồ sơ demo và từ chối SĐT sai.
- Sau khi chỉnh độ rộng cột và chiều cao biểu đồ, chạy lại kiểm tra hiển thị và truy vấn. Các kiểm tra dưới đây đều đạt.

- Đạt: Cấu hình nguồn đúng database chính
- Đạt: File import chỉ tham chiếu database thử
- Đạt: Form nhân viên tải và hiển thị dữ liệu sau chỉnh bố cục
- Đạt: Thống kê tháng/năm đọc đúng 150000 từ MariaDB
- Đạt: Tổng ngày khớp function doanh thu tháng
- Đạt: Doanh thu theo phim khớp dữ liệu mẫu
- Đạt: Tháng 2 năm nhuận có đủ 29 ngày
- Đạt: Tháng 2 thường có đủ 28 ngày
- Đạt: Năm không có dữ liệu vẫn có đủ 12 tháng
- Đạt: Kỳ không có dữ liệu trả về 0
- Đạt: Khởi tạo và render đủ ba tab biểu đồ và trạng thái trống
- Đạt: Menu chính có mục Nhân viên
- Đạt: Số bản ghi database chính giữ nguyên trước/sau kiểm thử

## Dữ liệu chính

Thứ tự: NhanVien:KhachHang:TaiKhoan:HoaDon:Ve
Trước: 2:3:5:1:2
Sau: 2:3:5:1:2

Database tạm được dọn sau kiểm thử. Database thử RestoreTest do người dùng demo trước đó được giữ lại.

## Phần người dùng đã kiểm tra trước đó

- Đăng nhập, thêm tài khoản BCrypt, đổi mật khẩu cũ/mới và chặn tự xóa.
- Đăng ký tạo KhachHang và TaiKhoan, rollback khi trùng tên đăng nhập.
- SHOW GRANTS và lỗi INSERT 1142 bằng u_khach.
- Backup 41720 byte, restore 10 bảng/3 view, xóa bảng Ve rồi phục hồi 2 vé và hai trigger.

## Ảnh kiểm tra

Ảnh trong thư mục anh_hoang được chụp từ ứng dụng chạy trên database tạm, dùng dữ liệu mẫu.

![Nhân viên](anh_hoang/nhan-vien.png)

![Doanh thu theo ngày](anh_hoang/thong-ke-0.png)

![Doanh thu theo tháng](anh_hoang/thong-ke-1.png)

![Doanh thu theo phim](anh_hoang/thong-ke-2.png)

![Kỳ không có doanh thu](anh_hoang/thong-ke-rong.png)