-- =====================================================================
-- MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
-- Tạo index và so sánh tốc độ TRƯỚC / SAU bằng EXPLAIN
-- =====================================================================
USE QLVeXemPhim;

-- Bước 1: TRƯỚC khi có index -> chụp kết quả (cột type = ALL, rows lớn)
EXPLAIN SELECT * FROM SuatChieu WHERE NgayChieu = '2026-12-20';
EXPLAIN SELECT * FROM Phim WHERE TenPhim LIKE 'Biệt%';

-- Bước 2: tạo index
-- TODO (Phong): cân nhắc thêm index khác, giải thích lý do chọn cột
CREATE INDEX idx_suatchieu_ngay ON SuatChieu (NgayChieu, GioBatDau);
CREATE INDEX idx_phim_ten       ON Phim (TenPhim);

-- Bước 3: SAU khi có index -> chụp lại để so sánh (type = ref/range, rows nhỏ)
EXPLAIN SELECT * FROM SuatChieu WHERE NgayChieu = '2026-12-20';
EXPLAIN SELECT * FROM Phim WHERE TenPhim LIKE 'Biệt%';

-- Gợi ý: muốn thấy khác biệt rõ thì sinh thêm ~100.000 dòng SuatChieu giả,
-- và dùng ANALYZE FORMAT=JSON SELECT ... (tính năng riêng của MariaDB) để đo thời gian thật.
