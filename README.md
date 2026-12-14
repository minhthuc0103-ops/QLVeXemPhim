# Đề tài 11 — Quản lý vé xem phim với MariaDB

Web quản lý rạp phim: phim, suất chiếu, đặt vé, thanh toán, thống kê doanh thu.
**MariaDB 11.8** + **Node.js (Express, EJS)**.

## Phân công

| Thành viên | Module | Thư mục SQL | File code |
|---|---|---|---|
| Phạm Thái Phong (2380601865) | Phim & Suất chiếu | `database/phim_suatchieu/` | `src/routes/phim.js`, `src/views/phim/` |
| Tô Minh Thức (2380602201) | Đặt vé & Thanh toán | `database/datve_thanhtoan/` | `src/routes/datve.js`, `src/views/datve/` |
| Nguyễn Duy Hoàng (2390600743) | Người dùng & Thống kê | `database/nguoidung_thongke/` | `src/routes/nguoidung.js`, `src/routes/thongke.js`, `src/middleware/auth.js` |

Ai làm phần nào thì tìm chữ `TODO (Tên)` trong code để biết việc còn lại.

## Cấu trúc

```
QLVeXemPhim/
├── database/
│   ├── 01_schema.sql            # 10 bảng (dùng chung)
│   ├── 02_seed.sql              # dữ liệu mẫu
│   ├── caidat.ps1               # nạp CSDL 1 lệnh
│   ├── phim_suatchieu/          # Phong: procedure tìm suất, index + EXPLAIN
│   ├── datve_thanhtoan/         # Thức: procedure đặt/hủy vé, trigger, transaction
│   └── nguoidung_thongke/       # Hoàng: view, function, phân quyền, backup
├── src/
│   ├── app.js                   # khởi động web
│   ├── config/db.js             # kết nối MariaDB
│   ├── middleware/auth.js       # phân quyền trên giao diện
│   ├── routes/                  # 1 file / module
│   └── views/                   # giao diện EJS
├── public/css/style.css
└── docs/BaoCao.md               # dàn ý báo cáo
```

## Cài đặt (mỗi máy làm 1 lần)

1. Cài **MariaDB 11.8** (nhớ tick HeidiSQL) và **Node.js LTS**.
2. Mở PowerShell ở thư mục dự án:

```powershell
npm install
```

```powershell
Copy-Item .env.example .env
```

3. Sửa `.env` cho khớp máy mình (cổng `DB_PORT`, mật khẩu `DB_PASSWORD`).
4. Nạp CSDL (đổi tham số nếu máy khác cổng / đường dẫn / có mật khẩu):

```powershell
powershell -ExecutionPolicy Bypass -File database\caidat.ps1 -Port 3307 -Password ""
```

5. Chạy web:

```powershell
npm run dev
```

Mở http://localhost:3000

## Tài khoản mẫu (mật khẩu đều là `123456`)

| Tên đăng nhập | Vai trò |
|---|---|
| `admin` | admin — xem được Quản lý phim, Thống kê |
| `nhanvien` | nhân viên — xem được Quản lý phim |
| `khach1` | khách |

## Quy ước làm nhóm

- Chỉ sửa file trong module của mình; sửa `01_schema.sql` thì báo cả nhóm.
- Sửa SQL xong chạy lại `caidat.ps1` để kiểm tra (lệnh này **xóa và tạo lại** database).
- Tên bảng / cột viết PascalCase tiếng Việt không dấu (`MaPhim`, `TenPhim`), procedure `sp_`, function `fn_`, view `v_`, trigger `trg_`.
