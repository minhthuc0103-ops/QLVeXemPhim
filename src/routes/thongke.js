// MODULE THỐNG KÊ — Nguyễn Duy Hoàng
const router = require('express').Router();
const db = require('../config/db');
const { yeuCauVaiTro } = require('../middleware/auth');

router.get('/', yeuCauVaiTro('admin'), async (req, res, next) => {
  try {
    const [theoPhim] = await db.query('SELECT * FROM v_DoanhThuTheoPhim ORDER BY DoanhThu DESC');
    const now = new Date();
    const [[{ tongThang }]] = await db.query('SELECT fn_DoanhThuThang(?, ?) AS tongThang',
      [now.getMonth() + 1, now.getFullYear()]);
    res.render('thongke/dashboard', { theoPhim, tongThang });
  } catch (err) { next(err); }
});

// TODO (Hoàng): doanh thu theo ngày / tháng, vẽ biểu đồ (Chart.js)

module.exports = router;
