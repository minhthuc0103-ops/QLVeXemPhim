-- =====================================================================
-- MODULE NGƯỜI DÙNG & THỐNG KÊ — Nguyễn Duy Hoàng
-- View và Function tính doanh thu theo phim / ngày / tháng
-- =====================================================================
USE QLVeXemPhim;

-- Doanh thu theo phim:
-- Chỉ tính vé chưa hủy của hóa đơn đã thanh toán.
CREATE OR REPLACE VIEW v_DoanhThuTheoPhim AS
SELECT
    p.MaPhim,
    p.TenPhim,
    COUNT(v.MaVe) AS SoVe,
    COALESCE(SUM(v.GiaVe), 0) AS DoanhThu
FROM Phim p
LEFT JOIN SuatChieu s ON s.MaPhim = p.MaPhim
LEFT JOIN (
    Ve v
    JOIN HoaDon h
        ON h.MaHD = v.MaHD
        AND h.TrangThai = 'DaThanhToan'
) ON v.MaSuat = s.MaSuat AND v.TrangThai = 'DaDat'
GROUP BY p.MaPhim, p.TenPhim;

-- Doanh thu theo ngày lập hóa đơn.
CREATE OR REPLACE VIEW v_DoanhThuTheoNgay AS
SELECT
    DATE(NgayLap) AS Ngay,
    COALESCE(SUM(TongTien), 0) AS DoanhThu
FROM HoaDon
WHERE TrangThai = 'DaThanhToan'
GROUP BY DATE(NgayLap);

-- Doanh thu theo tháng, phân biệt cả năm.
CREATE OR REPLACE VIEW v_DoanhThuTheoThang AS
SELECT
    YEAR(NgayLap) AS Nam,
    MONTH(NgayLap) AS Thang,
    COALESCE(SUM(TongTien), 0) AS DoanhThu
FROM HoaDon
WHERE TrangThai = 'DaThanhToan'
GROUP BY YEAR(NgayLap), MONTH(NgayLap);

DELIMITER //

-- Tổng doanh thu của một tháng trong một năm.
DROP FUNCTION IF EXISTS fn_DoanhThuThang //
CREATE FUNCTION fn_DoanhThuThang(p_Thang INT, p_Nam INT)
RETURNS DECIMAL(14,0)
READS SQL DATA
BEGIN
    DECLARE v_Tong DECIMAL(14,0);

    SELECT COALESCE(SUM(TongTien), 0)
    INTO v_Tong
    FROM HoaDon
    WHERE TrangThai = 'DaThanhToan'
      AND MONTH(NgayLap) = p_Thang
      AND YEAR(NgayLap) = p_Nam;

    RETURN v_Tong;
END //

-- Tổng doanh thu của một phim trên tất cả suất chiếu.
-- Chỉ tính vé chưa hủy của hóa đơn đã thanh toán.
DROP FUNCTION IF EXISTS fn_DoanhThuPhim //
CREATE FUNCTION fn_DoanhThuPhim(p_MaPhim INT)
RETURNS DECIMAL(14,0)
READS SQL DATA
BEGIN
    DECLARE v_Tong DECIMAL(14,0);

    SELECT COALESCE(SUM(v.GiaVe), 0)
    INTO v_Tong
    FROM Ve v
    JOIN SuatChieu s ON s.MaSuat = v.MaSuat
    JOIN HoaDon h ON h.MaHD = v.MaHD
    WHERE s.MaPhim = p_MaPhim
      AND v.TrangThai = 'DaDat'
      AND h.TrangThai = 'DaThanhToan';

    RETURN v_Tong;
END //

-- Số vé đã bán của một suất chiếu.
-- Chỉ tính vé chưa hủy của hóa đơn đã thanh toán.
DROP FUNCTION IF EXISTS fn_SoVeDaBan //
CREATE FUNCTION fn_SoVeDaBan(p_MaSuat INT)
RETURNS INT
READS SQL DATA
BEGIN
    DECLARE v_SoVe INT;

    SELECT COUNT(*)
    INTO v_SoVe
    FROM Ve v
    JOIN HoaDon h ON h.MaHD = v.MaHD
    WHERE v.MaSuat = p_MaSuat
      AND v.TrangThai = 'DaDat'
      AND h.TrangThai = 'DaThanhToan';

    RETURN v_SoVe;
END //

DELIMITER ;