// MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
const router = require('express').Router();
const db = require('../config/db');
const { yeuCauVaiTro } = require('../middleware/auth');

// Danh sách phim (quản lý)
router.get('/', yeuCauVaiTro('admin', 'nhanvien'), async (req, res, next) => {
  try {
    const [phim] = await db.query(
      `SELECT p.*, t.TenTheLoai FROM Phim p JOIN TheLoai t ON t.MaTheLoai = p.MaTheLoai ORDER BY p.MaPhim DESC`
    );
    res.render('phim/danhsach', { phim });
  } catch (err) { next(err); }
});

// Suất chiếu theo ngày (gọi procedure)
router.get('/suat-chieu', async (req, res, next) => {
  try {
    const ngay = req.query.ngay || new Date().toISOString().slice(0, 10);
    const [rows] = await db.query('CALL sp_TimSuatChieuTheoNgay(?)', [ngay]);
    res.render('phim/suatchieu', { ngay, suat: rows[0] });
  } catch (err) { next(err); }
});

// TODO (Phong):
//  - GET/POST /them, /sua/:id, POST /xoa/:id   -> thêm/sửa/xóa phim
//  - CRUD thể loại      (/phim/the-loai)
//  - CRUD phòng chiếu   (/phim/phong-chieu)
//  - CRUD suất chiếu    (/phim/suat-chieu/them ...)

module.exports = router;
