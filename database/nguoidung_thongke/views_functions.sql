-- =====================================================================
-- MODULE NGƯỜI DÙNG & THỐNG KÊ — Nguyễn Duy Hoàng
-- View và Function tính doanh thu theo phim / ngày / tháng
-- =====================================================================
USE QLVeXemPhim;

-- Doanh thu theo phim (chỉ tính vé chưa hủy của hóa đơn đã thanh toán)
CREATE OR REPLACE VIEW v_DoanhThuTheoPhim AS
SELECT p.MaPhim, p.TenPhim, COUNT(v.MaVe) AS SoVe, COALESCE(SUM(v.GiaVe), 0) AS DoanhThu
FROM Phim p
LEFT JOIN SuatChieu s ON s.MaPhim = p.MaPhim
LEFT JOIN (Ve v JOIN HoaDon h ON h.MaHD = v.MaHD AND h.TrangThai = 'DaThanhToan')
       ON v.MaSuat = s.MaSuat AND v.TrangThai = 'DaDat'
GROUP BY p.MaPhim, p.TenPhim;

-- TODO (Hoàng): v_DoanhThuTheoNgay, v_DoanhThuTheoThang

DELIMITER //

DROP FUNCTION IF EXISTS fn_DoanhThuThang //
CREATE FUNCTION fn_DoanhThuThang(p_Thang INT, p_Nam INT) RETURNS DECIMAL(14,0)
READS SQL DATA
BEGIN
    DECLARE v_Tong DECIMAL(14,0);
    -- TODO (Hoàng): hoàn thiện / kiểm tra lại điều kiện
    SELECT COALESCE(SUM(TongTien), 0) INTO v_Tong
    FROM HoaDon
    WHERE TrangThai = 'DaThanhToan' AND MONTH(NgayLap) = p_Thang AND YEAR(NgayLap) = p_Nam;
    RETURN v_Tong;
END //

DELIMITER ;
