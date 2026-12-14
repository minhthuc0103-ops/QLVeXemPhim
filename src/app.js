require('dotenv').config();
const path = require('path');
const express = require('express');
const session = require('express-session');
const db = require('./config/db');

const app = express();

app.set('view engine', 'ejs');
app.set('views', path.join(__dirname, 'views'));
app.use(express.urlencoded({ extended: true }));
app.use(express.json());
app.use(express.static(path.join(__dirname, '..', 'public')));
app.use(session({
  secret: process.env.SESSION_SECRET || 'dev-secret',
  resave: false,
  saveUninitialized: false,
}));

// Cho mọi view biết ai đang đăng nhập
app.use((req, res, next) => {
  res.locals.user = req.session.user || null;
  next();
});

// Trang chủ: danh sách phim đang chiếu
app.get('/', async (req, res, next) => {
  try {
    const [phim] = await db.query(
      `SELECT p.*, t.TenTheLoai FROM Phim p JOIN TheLoai t ON t.MaTheLoai = p.MaTheLoai
       WHERE p.TrangThai <> 'NgungChieu' ORDER BY p.NgayKhoiChieu`
    );
    res.render('index', { phim });
  } catch (err) { next(err); }
});

// ---- 3 module của nhóm ----
app.use('/', require('./routes/nguoidung'));      // Hoàng: đăng nhập / đăng ký
app.use('/phim', require('./routes/phim'));       // Phong: phim, thể loại, phòng, suất chiếu
app.use('/dat-ve', require('./routes/datve'));    // Thức: chọn suất, sơ đồ ghế, đặt vé, thanh toán
app.use('/thong-ke', require('./routes/thongke'));// Hoàng: dashboard doanh thu

// Lỗi
app.use((req, res) => res.status(404).render('loi', { thongBao: 'Không tìm thấy trang' }));
app.use((err, req, res, next) => {
  console.error(err);
  res.status(500).render('loi', { thongBao: err.sqlMessage || err.message });
});

const PORT = process.env.PORT || 3000;
app.listen(PORT, () => console.log(`Chạy tại http://localhost:${PORT}`));
