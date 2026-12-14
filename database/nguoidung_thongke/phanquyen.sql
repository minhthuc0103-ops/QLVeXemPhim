-- =====================================================================
-- MODULE NGƯỜI DÙNG & THỐNG KÊ — Nguyễn Duy Hoàng
-- Phân quyền user trong MariaDB bằng ROLE (admin, nhân viên, khách)
-- Chạy bằng tài khoản root.
-- =====================================================================

CREATE ROLE IF NOT EXISTS r_admin, r_nhanvien, r_khach;

-- Admin: toàn quyền trên CSDL
GRANT ALL PRIVILEGES ON QLVeXemPhim.* TO r_admin;

-- Nhân viên: xem phim/suất chiếu, bán vé, lập hóa đơn
GRANT SELECT ON QLVeXemPhim.* TO r_nhanvien;
GRANT INSERT, UPDATE ON QLVeXemPhim.Ve       TO r_nhanvien;
GRANT INSERT, UPDATE ON QLVeXemPhim.HoaDon   TO r_nhanvien;
GRANT INSERT, UPDATE ON QLVeXemPhim.KhachHang TO r_nhanvien;

-- Khách: chỉ xem phim và suất chiếu
GRANT SELECT ON QLVeXemPhim.Phim      TO r_khach;
GRANT SELECT ON QLVeXemPhim.TheLoai   TO r_khach;
GRANT SELECT ON QLVeXemPhim.SuatChieu TO r_khach;

-- Tạo user và gán role
-- TODO (Hoàng): đổi mật khẩu khi demo, chụp lại kết quả SHOW GRANTS
CREATE USER IF NOT EXISTS 'u_admin'@'localhost'    IDENTIFIED BY 'Admin@123';
CREATE USER IF NOT EXISTS 'u_nhanvien'@'localhost' IDENTIFIED BY 'NhanVien@123';
CREATE USER IF NOT EXISTS 'u_khach'@'localhost'    IDENTIFIED BY 'Khach@123';

GRANT r_admin    TO 'u_admin'@'localhost';
GRANT r_nhanvien TO 'u_nhanvien'@'localhost';
GRANT r_khach    TO 'u_khach'@'localhost';

SET DEFAULT ROLE r_admin    FOR 'u_admin'@'localhost';
SET DEFAULT ROLE r_nhanvien FOR 'u_nhanvien'@'localhost';
SET DEFAULT ROLE r_khach    FOR 'u_khach'@'localhost';

-- Kiểm tra: SHOW GRANTS FOR 'u_nhanvien'@'localhost';
