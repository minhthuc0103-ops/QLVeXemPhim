-- =====================================================================
-- MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
-- Trigger chặn đặt trùng ghế trong cùng một suất chiếu
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

DROP TRIGGER IF EXISTS trg_Ve_ChanTrungGhe //
CREATE TRIGGER trg_Ve_ChanTrungGhe
BEFORE INSERT ON Ve
FOR EACH ROW
BEGIN
    -- Ghế đã có vé 'DaDat' trong cùng suất -> báo lỗi
    IF EXISTS (SELECT 1 FROM Ve
               WHERE MaSuat = NEW.MaSuat AND MaGhe = NEW.MaGhe AND TrangThai = 'DaDat') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Ghế này đã được đặt cho suất chiếu này';
    END IF;

    -- TODO (Thức): kiểm tra ghế có thuộc đúng phòng của suất chiếu không
END //

DELIMITER ;
