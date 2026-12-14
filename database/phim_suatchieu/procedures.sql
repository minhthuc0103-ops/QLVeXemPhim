-- =====================================================================
-- MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
-- Procedure tìm suất chiếu theo ngày / theo phim
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

DROP PROCEDURE IF EXISTS sp_TimSuatChieuTheoNgay //
CREATE PROCEDURE sp_TimSuatChieuTheoNgay(IN p_Ngay DATE)
BEGIN
    -- TODO (Phong): hoàn thiện, ví dụ thêm số ghế còn trống của từng suất
    SELECT s.MaSuat, p.TenPhim, pc.TenPhong, s.NgayChieu, s.GioBatDau, s.GiaVe
    FROM SuatChieu s
    JOIN Phim p        ON p.MaPhim = s.MaPhim
    JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
    WHERE s.NgayChieu = p_Ngay
    ORDER BY s.GioBatDau;
END //

DROP PROCEDURE IF EXISTS sp_TimSuatChieuTheoPhim //
CREATE PROCEDURE sp_TimSuatChieuTheoPhim(IN p_MaPhim INT)
BEGIN
    -- TODO (Phong): hoàn thiện
    SELECT s.MaSuat, pc.TenPhong, s.NgayChieu, s.GioBatDau, s.GiaVe
    FROM SuatChieu s
    JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
    WHERE s.MaPhim = p_MaPhim
    ORDER BY s.NgayChieu, s.GioBatDau;
END //

DELIMITER ;
