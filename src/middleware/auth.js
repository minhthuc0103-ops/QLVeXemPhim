// Phân quyền trên giao diện (Hoàng)
// Dùng: router.get('/...', yeuCauVaiTro('admin', 'nhanvien'), handler)

function yeuCauDangNhap(req, res, next) {
  if (!req.session.user) return res.redirect('/dang-nhap');
  next();
}

function yeuCauVaiTro(...vaiTro) {
  return (req, res, next) => {
    if (!req.session.user) return res.redirect('/dang-nhap');
    if (!vaiTro.includes(req.session.user.VaiTro)) {
      return res.status(403).render('loi', { thongBao: 'Bạn không có quyền vào trang này' });
    }
    next();
  };
}

module.exports = { yeuCauDangNhap, yeuCauVaiTro };
