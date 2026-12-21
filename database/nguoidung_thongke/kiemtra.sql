-- Chay bang root trong HeidiSQL. File nay chi doc du lieu.
SELECT VERSION() AS PhienBan, @@port AS Cong, CURRENT_USER() AS TaiKhoan;
USE QLVeXemPhim;

SELECT TABLE_TYPE, COUNT(*) AS SoLuong
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = DATABASE()
GROUP BY TABLE_TYPE;

SELECT Ngay, DoanhThu FROM v_DoanhThuTheoNgay ORDER BY Ngay;
SELECT Nam, Thang, DoanhThu, fn_DoanhThuThang(Thang, Nam) AS DoanhThuFunction
FROM v_DoanhThuTheoThang ORDER BY Nam, Thang;

SELECT MaPhim, TenPhim, DoanhThu, fn_DoanhThuPhim(MaPhim) AS DoanhThuFunction
FROM v_DoanhThuTheoPhim ORDER BY MaPhim;
SELECT MaSuat, fn_SoVeDaBan(MaSuat) AS SoVeDaBan FROM SuatChieu ORDER BY MaSuat;

SELECT
    (SELECT COALESCE(SUM(TongTien),0) FROM HoaDon WHERE TrangThai='DaThanhToan') AS TongHoaDon,
    (SELECT COALESCE(SUM(DoanhThu),0) FROM v_DoanhThuTheoNgay) AS TongNgay,
    (SELECT COALESCE(SUM(DoanhThu),0) FROM v_DoanhThuTheoThang) AS TongThang,
    (SELECT COALESCE(SUM(DoanhThu),0) FROM v_DoanhThuTheoPhim) AS TongPhim;

SHOW GRANTS FOR r_admin;
SHOW GRANTS FOR r_nhanvien;
SHOW GRANTS FOR r_khach;
SHOW GRANTS FOR 'u_khach'@'localhost';
