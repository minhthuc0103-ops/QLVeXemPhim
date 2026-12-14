// MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
const router = require('express').Router();
const db = require('../config/db');
const { yeuCauDangNhap } = require('../middleware/auth');

// Bước 1: chọn suất chiếu của một phim
router.get('/phim/:maPhim', async (req, res, next) => {
  try {
    const [[phim]] = await db.query('SELECT * FROM Phim WHERE MaPhim = ?', [req.params.maPhim]);
    if (!phim) return res.status(404).render('loi', { thongBao: 'Không có phim này' });
    const [rows] = await db.query('CALL sp_TimSuatChieuTheoPhim(?)', [req.params.maPhim]);
    res.render('datve/chonsuat', { phim, suat: rows[0] });
  } catch (err) { next(err); }
});

// Bước 2: sơ đồ chọn ghế của một suất
router.get('/suat/:maSuat', async (req, res, next) => {
  try {
    const maSuat = req.params.maSuat;
    const [[suat]] = await db.query(
      `SELECT s.*, p.TenPhim, pc.TenPhong FROM SuatChieu s
       JOIN Phim p ON p.MaPhim = s.MaPhim JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
       WHERE s.MaSuat = ?`, [maSuat]);
    if (!suat) return res.status(404).render('loi', { thongBao: 'Không có suất chiếu này' });

    const [ghe] = await db.query(
      `SELECT g.*, EXISTS(SELECT 1 FROM Ve v WHERE v.MaSuat = ? AND v.MaGhe = g.MaGhe AND v.TrangThai = 'DaDat') AS DaDat
       FROM Ghe g WHERE g.MaPhong = ? ORDER BY g.Hang, g.So`, [maSuat, suat.MaPhong]);
    res.render('datve/sodoghe', { suat, ghe });
  } catch (err) { next(err); }
});

// Bước 3: đặt vé (tạo hóa đơn + gọi sp_DatVe cho từng ghế)
router.post('/suat/:maSuat', yeuCauDangNhap, async (req, res, next) => {
  // TODO (Thức):
  //  - lấy danh sách ghế đã chọn từ req.body.ghe
  //  - mở transaction: INSERT HoaDon -> CALL sp_DatVe(...) cho từng ghế -> COMMIT
  //  - nếu trigger báo trùng ghế -> ROLLBACK và báo lỗi cho người dùng
  //  - chuyển sang trang thanh toán
  res.render('loi', { thongBao: 'Chức năng đặt vé đang làm (TODO Thức)' });
});

// Bước 4: thanh toán (gọi sp_ThanhToan)
// TODO (Thức): GET/POST /thanh-toan/:maHD

module.exports = router;
