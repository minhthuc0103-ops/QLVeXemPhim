-- =====================================================================
-- MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
-- Trigger kiểm tra vé trước khi thêm
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

DROP TRIGGER IF EXISTS trg_Ve_ChanTrungGhe //   -- tên cũ, đổi thành trg_Ve_KiemTra
DROP TRIGGER IF EXISTS trg_Ve_KiemTra //
CREATE TRIGGER trg_Ve_KiemTra
BEFORE INSERT ON Ve
FOR EACH ROW
BEGIN
    -- 1. Ghế phải thuộc đúng phòng của suất chiếu
    IF NOT EXISTS (SELECT 1
                   FROM Ghe g JOIN SuatChieu s ON s.MaPhong = g.MaPhong
                   WHERE g.MaGhe = NEW.MaGhe AND s.MaSuat = NEW.MaSuat) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Ghế không thuộc phòng của suất chiếu này';
    END IF;

    -- 2. Ghế chưa có vé 'DaDat' trong cùng suất
    IF EXISTS (SELECT 1 FROM Ve
               WHERE MaSuat = NEW.MaSuat AND MaGhe = NEW.MaGhe AND TrangThai = 'DaDat') THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Ghế này đã được đặt cho suất chiếu này';
    END IF;
END //

-- Không cho "khôi phục" vé đã hủy nếu ghế đó đã có người khác đặt
DROP TRIGGER IF EXISTS trg_Ve_KhongKhoiPhuc //
CREATE TRIGGER trg_Ve_KhongKhoiPhuc
BEFORE UPDATE ON Ve
FOR EACH ROW
BEGIN
    IF OLD.TrangThai = 'DaHuy' AND NEW.TrangThai = 'DaDat' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Vé đã hủy không khôi phục được, hãy đặt vé mới';
    END IF;
END //

DELIMITER ;
