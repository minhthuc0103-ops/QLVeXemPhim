# Đề tài 11 — Quản lý vé xem phim với MariaDB

Ứng dụng Windows Forms quản lý rạp phim: phim, suất chiếu, đặt vé, thanh toán, thống kê doanh thu.
**MariaDB 11.8** + **C# Windows Forms (.NET 8)** trên **Visual Studio**.

## Phân công

| Thành viên | Module | Thư mục SQL | Form |
|---|---|---|---|
| Phạm Thái Phong (2380601865) | Phim & Suất chiếu | `database/phim_suatchieu/` | `Forms/Phim/` — FrmPhim, FrmTheLoai, FrmPhongChieu, FrmSuatChieu |
| Tô Minh Thức (2380602201) | Đặt vé & Thanh toán | `database/datve_thanhtoan/` | `Forms/DatVe/` — FrmDatVe, FrmThanhToan |
| Nguyễn Duy Hoàng (2390600743) | Người dùng & Thống kê | `database/nguoidung_thongke/` | `Forms/FrmDangNhap`, `Forms/FrmMain`, `Forms/NguoiDung/`, `Forms/ThongKe/` |

Ai làm phần nào thì tìm chữ `TODO (Tên)` trong code (Visual Studio: **View → Task List**) để biết việc còn lại.
**FrmPhim** và **FrmTheLoai** đã làm đầy đủ Thêm/Sửa/Xóa/Tìm — các form khác làm theo mẫu đó.

## Cấu trúc

```
QLVeXemPhim/
├── QLVeXemPhim.sln              # mở file này bằng Visual Studio
├── QLVeXemPhim/                 # project WinForms
│   ├── appsettings.json         # chuỗi kết nối MariaDB (sửa Port/Password theo máy)
│   ├── Program.cs               # Đăng nhập -> Form chính
│   ├── Data/Db.cs               # hàm dùng chung: Query, Execute, Scalar
│   ├── Data/Phien.cs            # người đang đăng nhập (phân quyền)
│   └── Forms/                   # các form, chia thư mục theo module
├── database/
│   ├── 01_schema.sql            # 10 bảng (dùng chung)
│   ├── 02_seed.sql              # dữ liệu mẫu
│   ├── caidat.ps1               # nạp CSDL 1 lệnh
│   ├── phim_suatchieu/          # Phong: procedure tìm suất, index + EXPLAIN
│   ├── datve_thanhtoan/         # Thức: procedure đặt/hủy vé, trigger, transaction
│   └── nguoidung_thongke/       # Hoàng: view, function, phân quyền, backup
└── docs/BaoCao.md               # dàn ý báo cáo
```

## Cài đặt (mỗi máy làm 1 lần)

1. Cài **MariaDB 11.8** (nhớ tick HeidiSQL) và **Visual Studio** có workload **.NET desktop development**.
2. Nạp CSDL (đổi `-Port` / `-Password` / `-Mariadb` cho khớp máy mình):

```powershell
powershell -ExecutionPolicy Bypass -File database\caidat.ps1 -Port 3307 -Password ""
```

3. Mở `QLVeXemPhim/appsettings.json`, sửa `Port` và `Password` cho khớp máy mình.
4. Mở `QLVeXemPhim.sln` bằng Visual Studio, bấm **F5**.

## Tài khoản mẫu (mật khẩu đều là `123456`)

| Tên đăng nhập | Vai trò | Thấy menu |
|---|---|---|
| `admin` | admin | tất cả |
| `nhanvien` | nhân viên | Phim & Suất chiếu, Bán vé |
| `khach1` | khách | Bán vé |

## Gọi MariaDB trong form

```csharp
// Lấy bảng đổ vào DataGridView
dgv.DataSource = Db.Query("SELECT * FROM Phim WHERE MaTheLoai = @tl", Db.P("@tl", 1));

// Thêm / sửa / xóa / gọi procedure
Db.Execute("CALL sp_ThanhToan(@hd, @pt)", Db.P("@hd", 1), Db.P("@pt", "TienMat"));

// Lấy 1 giá trị (function, COUNT...)
var tong = Db.Scalar("SELECT fn_DoanhThuThang(@t, @n)", Db.P("@t", 12), Db.P("@n", 2026));
```

Luôn dùng tham số `@...`, **không** cộng chuỗi SQL (tránh SQL Injection).

## Quy ước làm nhóm

- Chỉ sửa file trong module của mình; sửa `01_schema.sql` hoặc `Data/Db.cs` thì báo cả nhóm.
- Sửa SQL xong chạy lại `caidat.ps1` để kiểm tra (lệnh này **xóa và tạo lại** database).
- Đặt tên: bảng/cột PascalCase không dấu (`MaPhim`), procedure `sp_`, function `fn_`, view `v_`, trigger `trg_`; control trong form `txt`, `cbo`, `btn`, `dgv`, `num`, `dtp`, `lbl`.
- Đổi `appsettings.json` cho máy mình thì **đừng commit** file đó (bỏ tick khi commit).
