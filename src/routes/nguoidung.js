// MODULE NGƯỜI DÙNG — Nguyễn Duy Hoàng
const router = require('express').Router();
const bcrypt = require('bcryptjs');
const db = require('../config/db');

router.get('/dang-nhap', (req, res) => res.render('nguoidung/dangnhap', { loi: null }));

router.post('/dang-nhap', async (req, res, next) => {
  try {
    const { tenDangNhap, matKhau } = req.body;
    const [[tk]] = await db.query('SELECT * FROM TaiKhoan WHERE TenDangNhap = ?', [tenDangNhap]);
    if (!tk || !(await bcrypt.compare(matKhau || '', tk.MatKhauHash))) {
      return res.render('nguoidung/dangnhap', { loi: 'Sai tên đăng nhập hoặc mật khẩu' });
    }
    req.session.user = { MaTK: tk.MaTK, TenDangNhap: tk.TenDangNhap, VaiTro: tk.VaiTro, MaKH: tk.MaKH, MaNV: tk.MaNV };
    res.redirect('/');
  } catch (err) { next(err); }
});

router.post('/dang-xuat', (req, res) => req.session.destroy(() => res.redirect('/')));

// TODO (Hoàng): GET/POST /dang-ky -> tạo KhachHang + TaiKhoan (VaiTro = 'khach')

module.exports = router;
