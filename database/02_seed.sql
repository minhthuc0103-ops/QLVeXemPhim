-- =====================================================================
-- File 02: Dữ liệu mẫu để chạy thử
-- =====================================================================
USE QLVeXemPhim;

INSERT INTO TheLoai (TenTheLoai) VALUES
('Hành động'), ('Hoạt hình'), ('Kinh dị'), ('Tình cảm'), ('Khoa học viễn tưởng');

INSERT INTO Phim (TenPhim, MaTheLoai, DaoDien, ThoiLuong, NgayKhoiChieu, DoTuoi, MoTa, TrangThai) VALUES
('Biệt Đội Bão Lửa',     1, 'Nguyễn Văn A', 125, '2026-12-01', 'T13', 'Phim hành động mẫu.', 'DangChieu'),
('Chú Mèo Phiêu Lưu',    2, 'Trần Thị B',    95, '2026-12-05', 'P',   'Phim hoạt hình mẫu.', 'DangChieu'),
('Căn Nhà Cuối Phố',     3, 'Lê Văn C',     110, '2026-12-10', 'T18', 'Phim kinh dị mẫu.',   'DangChieu'),
('Mùa Hạ Năm Ấy',        4, 'Phạm Thị D',   105, '2026-12-25', 'T13', 'Phim tình cảm mẫu.',  'SapChieu');

INSERT INTO PhongChieu (TenPhong, LoaiPhong, SoHang, SoCot) VALUES
('Phòng 1', '2D', 6, 10),
('Phòng 2', '3D', 6, 10);

-- Sinh ghế tự động cho mọi phòng: hàng A..F, số 1..10; 2 hàng cuối là VIP
INSERT INTO Ghe (MaPhong, Hang, So, LoaiGhe)
WITH RECURSIVE h AS (SELECT 1 AS i UNION ALL SELECT i + 1 FROM h WHERE i < 26),
               c AS (SELECT 1 AS j UNION ALL SELECT j + 1 FROM c WHERE j < 50)
SELECT p.MaPhong, CHAR(64 + h.i), c.j,
       IF(h.i > p.SoHang - 2, 'VIP', 'Thuong')
FROM PhongChieu p
JOIN h ON h.i <= p.SoHang
JOIN c ON c.j <= p.SoCot
ORDER BY p.MaPhong, h.i, c.j;

-- Ngày chiếu tính theo ngày nạp dữ liệu (2-3 ngày tới) để lúc demo suất chiếu chưa bắt đầu,
-- vì procedure đặt / hủy vé không cho thao tác với suất đã chiếu.
INSERT INTO SuatChieu (MaPhim, MaPhong, NgayChieu, GioBatDau, GiaVe) VALUES
(1, 1, CURDATE() + INTERVAL 2 DAY, '09:00', 75000),
(1, 1, CURDATE() + INTERVAL 2 DAY, '19:30', 90000),
(2, 2, CURDATE() + INTERVAL 2 DAY, '10:00', 70000),
(3, 2, CURDATE() + INTERVAL 2 DAY, '21:00', 95000),
(2, 1, CURDATE() + INTERVAL 3 DAY, '14:00', 70000);

INSERT INTO NhanVien (HoTen, SDT, ChucVu, NgayVaoLam) VALUES
('Quản Lý Mẫu', '0900000001', 'QuanLy', '2025-01-01'),
('Nhân Viên Bán Vé', '0900000002', 'BanVe', '2025-06-01');

INSERT INTO KhachHang (HoTen, SDT, Email, NgaySinh) VALUES
('Khách Hàng Một', '0911111111', 'kh1@example.com', '2003-05-10'),
('Khách Hàng Hai', '0922222222', 'kh2@example.com', '2004-08-20');

-- Tài khoản mẫu: mật khẩu của cả 3 đều là 123456 (đã băm bằng bcrypt)
INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV, MaKH) VALUES
('admin',    '$2a$10$W9TBJocv9.AOuPFSrZkTCey8k9D9mKncixOYYzKXulYirMXx46pQy', 'admin',    1,    NULL),
('nhanvien', '$2a$10$W9TBJocv9.AOuPFSrZkTCey8k9D9mKncixOYYzKXulYirMXx46pQy', 'nhanvien', 2,    NULL),
('khach1',   '$2a$10$W9TBJocv9.AOuPFSrZkTCey8k9D9mKncixOYYzKXulYirMXx46pQy', 'khach',    NULL, 1);

-- Một hóa đơn + 2 vé mẫu
INSERT INTO HoaDon (MaKH, MaNV, TongTien, PhuongThucTT, TrangThai) VALUES (1, 2, 150000, 'TienMat', 'DaThanhToan');
INSERT INTO Ve (MaHD, MaSuat, MaGhe, GiaVe) VALUES (1, 1, 1, 75000), (1, 1, 2, 75000);
