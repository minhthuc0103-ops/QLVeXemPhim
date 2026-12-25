-- =====================================================================
-- MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
-- Procedure: sp_SinhGhe, tìm suất chiếu theo ngày / theo phim
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

-- ---------------------------------------------------------------------
-- sp_SinhGhe(MaPhong): tự sinh ghế khi thêm phòng chiếu mới
-- Mỗi hàng A, B, C... có SoCot ghế; số hàng = SoHang của phòng (tối đa 26 hàng x 30 cột).
-- Dùng bảng ảo seq_1_to_26 / seq_1_to_30 của MariaDB nên không cần vòng lặp.
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_SinhGhe //
CREATE PROCEDURE sp_SinhGhe(IN p_MaPhong INT)
BEGIN
    DECLARE v_hang INT;
    DECLARE v_cot  INT;

    SELECT SoHang, SoCot INTO v_hang, v_cot
    FROM PhongChieu WHERE MaPhong = p_MaPhong;

    IF v_hang IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Phong chieu khong ton tai';
    END IF;
    IF v_hang NOT BETWEEN 1 AND 26 OR v_cot NOT BETWEEN 1 AND 30 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'So hang tu 1 den 26, so cot tu 1 den 30';
    END IF;
    IF EXISTS (SELECT 1 FROM Ghe WHERE MaPhong = p_MaPhong) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Phong nay da co ghe';
    END IF;

    INSERT INTO Ghe (MaPhong, Hang, So, LoaiGhe)
    SELECT p_MaPhong, CHAR(64 + h.seq), c.seq, 'Thuong'
    FROM seq_1_to_26 h
    JOIN seq_1_to_30 c ON c.seq <= v_cot
    WHERE h.seq <= v_hang;
END //

-- ---------------------------------------------------------------------
-- Tìm suất chiếu theo ngày (có cột số ghế còn trống)
-- Số ghế còn trống = tổng ghế của phòng - số vé đã bán của suất
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_TimSuatChieuTheoNgay //
CREATE PROCEDURE sp_TimSuatChieuTheoNgay(IN p_Ngay DATE)
BEGIN
    SELECT s.MaSuat, p.TenPhim, pc.TenPhong, pc.LoaiPhong,
           s.NgayChieu, s.GioBatDau,
           DATE_ADD(TIMESTAMP(s.NgayChieu, s.GioBatDau), INTERVAL p.ThoiLuong MINUTE) AS KetThuc,
           s.GiaVe,
           (SELECT COUNT(*) FROM Ghe g WHERE g.MaPhong = s.MaPhong)
             - (SELECT COUNT(*) FROM Ve v WHERE v.MaSuat = s.MaSuat) AS SoGheConTrong
    FROM SuatChieu s
    JOIN Phim p        ON p.MaPhim = s.MaPhim
    JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
    WHERE s.NgayChieu = p_Ngay
    ORDER BY s.GioBatDau;
END //

-- ---------------------------------------------------------------------
-- Tìm các suất chiếu sắp tới của một phim (có cột số ghế còn trống)
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_TimSuatChieuTheoPhim //
CREATE PROCEDURE sp_TimSuatChieuTheoPhim(IN p_MaPhim INT)
BEGIN
    SELECT s.MaSuat, p.TenPhim, pc.TenPhong, pc.LoaiPhong,
           s.NgayChieu, s.GioBatDau,
           DATE_ADD(TIMESTAMP(s.NgayChieu, s.GioBatDau), INTERVAL p.ThoiLuong MINUTE) AS KetThuc,
           s.GiaVe,
           (SELECT COUNT(*) FROM Ghe g WHERE g.MaPhong = s.MaPhong)
             - (SELECT COUNT(*) FROM Ve v WHERE v.MaSuat = s.MaSuat) AS SoGheConTrong
    FROM SuatChieu s
    JOIN Phim p        ON p.MaPhim = s.MaPhim
    JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
    WHERE s.MaPhim = p_MaPhim
      AND s.NgayChieu >= CURDATE()
    ORDER BY s.NgayChieu, s.GioBatDau
    LIMIT 200;
END //

DELIMITER ;