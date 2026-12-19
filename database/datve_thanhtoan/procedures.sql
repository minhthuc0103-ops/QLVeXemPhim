-- =====================================================================
-- MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
-- Function tính giá vé, procedure đặt / hủy vé, thanh toán (TRANSACTION + ROLLBACK)
-- =====================================================================
USE QLVeXemPhim;
DELIMITER //

-- ---------------------------------------------------------------------
-- Giá 1 vé = giá suất chiếu + phụ thu theo loại ghế
--   Thường: +0   ·   VIP: +20.000đ   ·   Đôi: +40.000đ
-- Form đặt vé cũng gọi function này nên giá hiển thị luôn khớp giá lưu.
-- ---------------------------------------------------------------------
DROP FUNCTION IF EXISTS fn_GiaVe //
CREATE FUNCTION fn_GiaVe(p_MaSuat INT, p_MaGhe INT) RETURNS DECIMAL(10,0)
READS SQL DATA
BEGIN
    DECLARE v_Gia DECIMAL(10,0);
    DECLARE v_Loai VARCHAR(10);

    SELECT GiaVe INTO v_Gia FROM SuatChieu WHERE MaSuat = p_MaSuat;
    SELECT LoaiGhe INTO v_Loai FROM Ghe WHERE MaGhe = p_MaGhe;

    RETURN v_Gia + CASE v_Loai WHEN 'VIP' THEN 20000 WHEN 'Doi' THEN 40000 ELSE 0 END;
END //

-- ---------------------------------------------------------------------
-- Đặt 1 vé vào hóa đơn đang 'ChoThanhToan'.
-- Trùng ghế / sai phòng do trigger trg_Ve_KiemTra chặn.
-- Procedure này KHÔNG tự mở transaction: nó được gọi bên trong sp_DatNhieuVe.
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_DatVe //
CREATE PROCEDURE sp_DatVe(IN p_MaHD INT, IN p_MaSuat INT, IN p_MaGhe INT)
BEGIN
    DECLARE v_TrangThaiHD VARCHAR(20);
    DECLARE v_GioChieu DATETIME;
    DECLARE v_Gia DECIMAL(10,0);

    SELECT TrangThai INTO v_TrangThaiHD FROM HoaDon WHERE MaHD = p_MaHD;
    IF v_TrangThaiHD IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn không tồn tại';
    END IF;
    IF v_TrangThaiHD <> 'ChoThanhToan' THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn đã thanh toán hoặc đã hủy, không thêm vé được';
    END IF;

    SELECT TIMESTAMP(NgayChieu, GioBatDau) INTO v_GioChieu FROM SuatChieu WHERE MaSuat = p_MaSuat;
    IF v_GioChieu IS NULL THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Suất chiếu không tồn tại';
    END IF;
    IF v_GioChieu <= NOW() THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Suất chiếu đã bắt đầu, không đặt vé được';
    END IF;

    SET v_Gia = fn_GiaVe(p_MaSuat, p_MaGhe);

    INSERT INTO Ve (MaHD, MaSuat, MaGhe, GiaVe) VALUES (p_MaHD, p_MaSuat, p_MaGhe, v_Gia);
    UPDATE HoaDon SET TongTien = TongTien + v_Gia WHERE MaHD = p_MaHD;
END //

-- ---------------------------------------------------------------------
-- Đặt NHIỀU ghế trong 1 TRANSACTION:
--   tạo hóa đơn -> đặt từng ghế -> COMMIT
--   chỉ cần 1 ghế lỗi (trùng ghế, sai phòng...) -> ROLLBACK toàn bộ, không còn hóa đơn "mồ côi"
-- p_DsGhe là mảng JSON mã ghế, ví dụ '[3, 4, 5]'
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_DatNhieuVe //
CREATE PROCEDURE sp_DatNhieuVe(
    IN  p_MaKH   INT,
    IN  p_MaNV   INT,            -- NULL nếu khách tự đặt
    IN  p_MaSuat INT,
    IN  p_DsGhe  JSON,
    OUT p_MaHD   INT
)
BEGIN
    DECLARE i INT DEFAULT 0;
    DECLARE v_SoGhe INT;
    DECLARE v_Khoa INT;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        SET p_MaHD = NULL;
        RESIGNAL;               -- trả nguyên thông báo lỗi về cho ứng dụng
    END;

    SET v_SoGhe = JSON_LENGTH(p_DsGhe);
    IF v_SoGhe IS NULL OR v_SoGhe = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Chưa chọn ghế nào';
    END IF;

    START TRANSACTION;

        -- Khóa dòng suất chiếu: 2 người cùng đặt 1 suất sẽ phải xếp hàng,
        -- tránh trường hợp cả 2 cùng qua được bước kiểm tra trùng ghế của trigger.
        SELECT MaSuat INTO v_Khoa FROM SuatChieu WHERE MaSuat = p_MaSuat FOR UPDATE;

        INSERT INTO HoaDon (MaKH, MaNV, TongTien, TrangThai) VALUES (p_MaKH, p_MaNV, 0, 'ChoThanhToan');
        SET p_MaHD = LAST_INSERT_ID();

        WHILE i < v_SoGhe DO
            CALL sp_DatVe(p_MaHD, p_MaSuat, JSON_VALUE(p_DsGhe, CONCAT('$[', i, ']')));
            SET i = i + 1;
        END WHILE;

    COMMIT;
END //

-- ---------------------------------------------------------------------
-- Hủy 1 vé (chỉ trước giờ chiếu):
--   vé -> 'DaHuy', trừ TongTien hóa đơn;
--   hóa đơn đã thanh toán thì trừ lại điểm tích lũy tương ứng;
--   hủy hết vé thì hóa đơn chuyển 'DaHuy'.
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_HuyVe //
CREATE PROCEDURE sp_HuyVe(IN p_MaVe INT)
BEGIN
    DECLARE v_MaHD INT;
    DECLARE v_Gia DECIMAL(10,0);
    DECLARE v_TrangThaiVe VARCHAR(10);
    DECLARE v_GioChieu DATETIME;
    DECLARE v_TrangThaiHD VARCHAR(20);
    DECLARE v_MaKH INT;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

        SELECT v.MaHD, v.GiaVe, v.TrangThai, TIMESTAMP(s.NgayChieu, s.GioBatDau)
          INTO v_MaHD, v_Gia, v_TrangThaiVe, v_GioChieu
        FROM Ve v JOIN SuatChieu s ON s.MaSuat = v.MaSuat
        WHERE v.MaVe = p_MaVe
        FOR UPDATE;

        IF v_MaHD IS NULL THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Vé không tồn tại';
        END IF;
        IF v_TrangThaiVe = 'DaHuy' THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Vé này đã hủy trước đó';
        END IF;
        IF v_GioChieu <= NOW() THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Suất chiếu đã bắt đầu, không hủy vé được';
        END IF;

        SELECT TrangThai, MaKH INTO v_TrangThaiHD, v_MaKH FROM HoaDon WHERE MaHD = v_MaHD FOR UPDATE;

        UPDATE Ve SET TrangThai = 'DaHuy' WHERE MaVe = p_MaVe;
        UPDATE HoaDon SET TongTien = TongTien - v_Gia WHERE MaHD = v_MaHD;

        IF v_TrangThaiHD = 'DaThanhToan' THEN
            UPDATE KhachHang
            SET DiemTichLuy = GREATEST(DiemTichLuy - FLOOR(v_Gia / 10000), 0)
            WHERE MaKH = v_MaKH;
        END IF;

        IF NOT EXISTS (SELECT 1 FROM Ve WHERE MaHD = v_MaHD AND TrangThai = 'DaDat') THEN
            UPDATE HoaDon SET TrangThai = 'DaHuy' WHERE MaHD = v_MaHD;
        END IF;

    COMMIT;
END //

-- ---------------------------------------------------------------------
-- Hủy cả hóa đơn CHƯA thanh toán (khách bỏ ngang) -> trả ghế lại cho người khác
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_HuyHoaDon //
CREATE PROCEDURE sp_HuyHoaDon(IN p_MaHD INT)
BEGIN
    DECLARE v_TrangThai VARCHAR(20);

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;
        SELECT TrangThai INTO v_TrangThai FROM HoaDon WHERE MaHD = p_MaHD FOR UPDATE;

        IF v_TrangThai IS NULL THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn không tồn tại';
        END IF;
        IF v_TrangThai <> 'ChoThanhToan' THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Chỉ hủy được hóa đơn đang chờ thanh toán';
        END IF;

        UPDATE Ve SET TrangThai = 'DaHuy' WHERE MaHD = p_MaHD;
        UPDATE HoaDon SET TrangThai = 'DaHuy', TongTien = 0 WHERE MaHD = p_MaHD;
    COMMIT;
END //

-- ---------------------------------------------------------------------
-- Thanh toán hóa đơn: lỗi ở bất kỳ bước nào -> ROLLBACK toàn bộ
--   cộng điểm tích lũy: 10.000đ = 1 điểm
-- ---------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_ThanhToan //
CREATE PROCEDURE sp_ThanhToan(IN p_MaHD INT, IN p_PhuongThuc VARCHAR(20))
BEGIN
    DECLARE v_TrangThai VARCHAR(20);
    DECLARE v_TongTien DECIMAL(12,0);
    DECLARE v_MaKH INT;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

        SELECT TrangThai, TongTien, MaKH INTO v_TrangThai, v_TongTien, v_MaKH
        FROM HoaDon WHERE MaHD = p_MaHD
        FOR UPDATE;

        IF v_TrangThai IS NULL THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn không tồn tại';
        END IF;
        IF v_TrangThai <> 'ChoThanhToan' THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn đã thanh toán hoặc đã hủy';
        END IF;
        IF NOT EXISTS (SELECT 1 FROM Ve WHERE MaHD = p_MaHD AND TrangThai = 'DaDat') THEN
            SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Hóa đơn không có vé nào';
        END IF;

        UPDATE HoaDon
        SET TrangThai = 'DaThanhToan', PhuongThucTT = p_PhuongThuc
        WHERE MaHD = p_MaHD;

        UPDATE KhachHang
        SET DiemTichLuy = DiemTichLuy + FLOOR(v_TongTien / 10000)
        WHERE MaKH = v_MaKH;

    COMMIT;
END //

DELIMITER ;
