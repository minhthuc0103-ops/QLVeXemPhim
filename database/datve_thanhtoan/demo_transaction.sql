-- =====================================================================
-- MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
-- KỊCH BẢN DEMO trigger + transaction (chạy từng khối trong HeidiSQL, chụp kết quả)
-- Chạy SAU khi đã nạp CSDL bằng caidat.ps1
-- =====================================================================
USE QLVeXemPhim;

-- ---------- DEMO 1: Trigger chặn đặt trùng ghế ----------
-- Ghế 1 (A1) của suất 1 đã có vé trong dữ liệu mẫu
INSERT INTO Ve (MaHD, MaSuat, MaGhe, GiaVe) VALUES (1, 1, 1, 75000);
-- => ERROR 1644 (45000): Ghế này đã được đặt cho suất chiếu này

-- ---------- DEMO 2: Trigger chặn ghế sai phòng ----------
-- Suất 1 chiếu ở Phòng 1, ghế 61 thuộc Phòng 2
INSERT INTO Ve (MaHD, MaSuat, MaGhe, GiaVe) VALUES (1, 1, 61, 75000);
-- => ERROR 1644 (45000): Ghế không thuộc phòng của suất chiếu này

-- ---------- DEMO 3: Đặt nhiều ghế thành công (COMMIT) ----------
SELECT COUNT(*) AS SoHoaDon_Truoc FROM HoaDon;
CALL sp_DatNhieuVe(2, NULL, 1, '[3, 4, 55]', @hd);      -- A3, A4 thường + F5 VIP
SELECT @hd AS MaHD_MoiTao;
SELECT * FROM HoaDon WHERE MaHD = @hd;                   -- TongTien = 75.000*2 + 95.000 = 245.000
SELECT * FROM Ve WHERE MaHD = @hd;

-- ---------- DEMO 4: ROLLBACK — 1 ghế lỗi thì hủy cả giao dịch ----------
SELECT COUNT(*) AS SoHoaDon_Truoc FROM HoaDon;
SELECT COUNT(*) AS SoVe_Truoc FROM Ve;
CALL sp_DatNhieuVe(2, NULL, 1, '[5, 6, 1]', @hd2);      -- ghế 1 (A1) đã có người đặt
-- => ERROR: Ghế này đã được đặt cho suất chiếu này
SELECT COUNT(*) AS SoHoaDon_Sau FROM HoaDon;              -- KHÔNG đổi: hóa đơn vừa tạo đã bị ROLLBACK
SELECT COUNT(*) AS SoVe_Sau FROM Ve;                      -- KHÔNG đổi: ghế 5, 6 cũng không bị giữ

-- ---------- DEMO 5: Thanh toán + cộng điểm ----------
SELECT DiemTichLuy AS Diem_Truoc FROM KhachHang WHERE MaKH = 2;
CALL sp_ThanhToan(@hd, 'ChuyenKhoan');
SELECT MaHD, TrangThai, PhuongThucTT, TongTien FROM HoaDon WHERE MaHD = @hd;
SELECT DiemTichLuy AS Diem_Sau FROM KhachHang WHERE MaKH = 2;   -- +24 điểm

CALL sp_ThanhToan(@hd, 'TienMat');
-- => ERROR: Hóa đơn đã thanh toán hoặc đã hủy (không thanh toán 2 lần được)

-- ---------- DEMO 6: Hủy vé ----------
SET @ve = (SELECT MaVe FROM Ve WHERE MaHD = @hd AND MaGhe = 55);
CALL sp_HuyVe(@ve);
SELECT MaVe, MaGhe, GiaVe, TrangThai FROM Ve WHERE MaHD = @hd;
SELECT TongTien FROM HoaDon WHERE MaHD = @hd;                     -- còn 150.000
SELECT DiemTichLuy FROM KhachHang WHERE MaKH = 2;                 -- trừ lại 9 điểm
-- Ghế F5 giờ đặt lại được:
CALL sp_DatNhieuVe(1, NULL, 1, '[55]', @hd3);
SELECT @hd3;
