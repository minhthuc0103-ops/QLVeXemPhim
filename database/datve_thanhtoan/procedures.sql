-- =====================================================================
-- MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
-- Procedure đặt vé, hủy vé, thanh toán (có TRANSACTION + ROLLBACK)
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

-- Đặt 1 vé: tạo vé gắn vào hóa đơn đang 'ChoThanhToan'
DROP PROCEDURE IF EXISTS sp_DatVe //
CREATE PROCEDURE sp_DatVe(IN p_MaHD INT, IN p_MaSuat INT, IN p_MaGhe INT)
BEGIN
    DECLARE v_Gia DECIMAL(10,0);

    -- TODO (Thức): ghế VIP cộng thêm tiền, kiểm tra hóa đơn còn 'ChoThanhToan'
    SELECT GiaVe INTO v_Gia FROM SuatChieu WHERE MaSuat = p_MaSuat;

    INSERT INTO Ve (MaHD, MaSuat, MaGhe, GiaVe) VALUES (p_MaHD, p_MaSuat, p_MaGhe, v_Gia);
    UPDATE HoaDon SET TongTien = TongTien + v_Gia WHERE MaHD = p_MaHD;
END //

-- Hủy vé
DROP PROCEDURE IF EXISTS sp_HuyVe //
CREATE PROCEDURE sp_HuyVe(IN p_MaVe INT)
BEGIN
    -- TODO (Thức): chỉ cho hủy trước giờ chiếu, trừ lại TongTien của hóa đơn
    UPDATE Ve SET TrangThai = 'DaHuy' WHERE MaVe = p_MaVe;
END //

-- Thanh toán hóa đơn: lỗi ở bất kỳ bước nào -> ROLLBACK toàn bộ
DROP PROCEDURE IF EXISTS sp_ThanhToan //
CREATE PROCEDURE sp_ThanhToan(IN p_MaHD INT, IN p_PhuongThuc VARCHAR(20))
BEGIN
    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;
        -- TODO (Thức): kiểm tra hóa đơn có vé, cộng điểm tích lũy cho khách...
        UPDATE HoaDon
        SET TrangThai = 'DaThanhToan', PhuongThucTT = p_PhuongThuc
        WHERE MaHD = p_MaHD AND TrangThai = 'ChoThanhToan';
    COMMIT;
END //

DELIMITER ;
