# ERD — CSDL Quản lý vé xem phim

Sơ đồ dưới tự hiện thành hình khi xem file này trên GitHub.
Muốn ảnh đẹp để chèn báo cáo: vào https://dbdiagram.io/d, dán đoạn **DBML** ở cuối file → Export PNG.

```mermaid
erDiagram
    TheLoai    ||--o{ Phim       : "phân loại"
    Phim       ||--o{ SuatChieu  : "được chiếu trong"
    PhongChieu ||--o{ SuatChieu  : "diễn ra tại"
    PhongChieu ||--o{ Ghe        : "gồm"
    SuatChieu  ||--o{ Ve         : "bán"
    Ghe        ||--o{ Ve         : "được đặt qua"
    HoaDon     ||--|{ Ve         : "gồm"
    KhachHang  ||--o{ HoaDon     : "lập"
    NhanVien   |o--o{ HoaDon     : "bán"
    KhachHang  |o--o| TaiKhoan   : "đăng nhập bằng"
    NhanVien   |o--o| TaiKhoan   : "đăng nhập bằng"

    TheLoai {
        int MaTheLoai PK
        varchar TenTheLoai UK
    }
    Phim {
        int MaPhim PK
        varchar TenPhim
        int MaTheLoai FK
        varchar DaoDien
        int ThoiLuong
        date NgayKhoiChieu
        enum DoTuoi
        text MoTa
        varchar Poster
        enum TrangThai
    }
    PhongChieu {
        int MaPhong PK
        varchar TenPhong UK
        enum LoaiPhong
        int SoHang
        int SoCot
    }
    SuatChieu {
        int MaSuat PK
        int MaPhim FK
        int MaPhong FK
        date NgayChieu
        time GioBatDau
        decimal GiaVe
    }
    Ghe {
        int MaGhe PK
        int MaPhong FK
        char Hang
        int So
        enum LoaiGhe
    }
    KhachHang {
        int MaKH PK
        varchar HoTen
        varchar SDT UK
        varchar Email UK
        date NgaySinh
        int DiemTichLuy
    }
    NhanVien {
        int MaNV PK
        varchar HoTen
        varchar SDT
        enum ChucVu
        date NgayVaoLam
    }
    HoaDon {
        int MaHD PK
        int MaKH FK
        int MaNV FK "NULL nếu khách tự đặt"
        datetime NgayLap
        decimal TongTien
        enum PhuongThucTT
        enum TrangThai
    }
    Ve {
        int MaVe PK
        int MaHD FK
        int MaSuat FK
        int MaGhe FK
        decimal GiaVe
        enum TrangThai
        datetime NgayDat
    }
    TaiKhoan {
        int MaTK PK
        varchar TenDangNhap UK
        varchar MatKhauHash
        enum VaiTro
        int MaNV FK
        int MaKH FK
        datetime NgayTao
    }
```

## Ràng buộc nghiệp vụ không thể hiện được trên ERD

| Ràng buộc | Cài đặt bằng |
|---|---|
| Một ghế chỉ có 1 vé `DaDat` trong mỗi suất chiếu | Trigger `trg_Ve_KiemTra` |
| Ghế của vé phải thuộc đúng phòng của suất chiếu | Trigger `trg_Ve_KiemTra` |
| Vé đã hủy không được khôi phục | Trigger `trg_Ve_KhongKhoiPhuc` |
| Một phòng không có 2 suất cùng ngày, cùng giờ bắt đầu | `UNIQUE (MaPhong, NgayChieu, GioBatDau)` |
| Giá vé = giá suất + phụ thu loại ghế (VIP +20.000đ, Đôi +40.000đ) | Function `fn_GiaVe` |
| Đặt nhiều ghế: 1 ghế lỗi thì hủy cả hóa đơn | Transaction trong `sp_DatNhieuVe` |
| Chỉ đặt / hủy vé khi suất chiếu chưa bắt đầu | `sp_DatVe`, `sp_HuyVe` |

## DBML (dán vào dbdiagram.io)

```
Table TheLoai {
  MaTheLoai int [pk, increment]
  TenTheLoai varchar(100) [not null, unique]
}

Table Phim {
  MaPhim int [pk, increment]
  TenPhim varchar(200) [not null]
  MaTheLoai int [not null, ref: > TheLoai.MaTheLoai]
  DaoDien varchar(100)
  ThoiLuong int [not null]
  NgayKhoiChieu date
  DoTuoi enum
  MoTa text
  Poster varchar(255)
  TrangThai enum
}

Table PhongChieu {
  MaPhong int [pk, increment]
  TenPhong varchar(50) [not null, unique]
  LoaiPhong enum
  SoHang int [not null]
  SoCot int [not null]
}

Table SuatChieu {
  MaSuat int [pk, increment]
  MaPhim int [not null, ref: > Phim.MaPhim]
  MaPhong int [not null, ref: > PhongChieu.MaPhong]
  NgayChieu date [not null]
  GioBatDau time [not null]
  GiaVe decimal(10,0) [not null]
  indexes {
    (MaPhong, NgayChieu, GioBatDau) [unique]
  }
}

Table Ghe {
  MaGhe int [pk, increment]
  MaPhong int [not null, ref: > PhongChieu.MaPhong]
  Hang char(1) [not null]
  So int [not null]
  LoaiGhe enum
  indexes {
    (MaPhong, Hang, So) [unique]
  }
}

Table KhachHang {
  MaKH int [pk, increment]
  HoTen varchar(100) [not null]
  SDT varchar(15) [unique]
  Email varchar(100) [unique]
  NgaySinh date
  DiemTichLuy int [default: 0]
}

Table NhanVien {
  MaNV int [pk, increment]
  HoTen varchar(100) [not null]
  SDT varchar(15)
  ChucVu enum
  NgayVaoLam date
}

Table HoaDon {
  MaHD int [pk, increment]
  MaKH int [not null, ref: > KhachHang.MaKH]
  MaNV int [null, ref: > NhanVien.MaNV]
  NgayLap datetime
  TongTien decimal(12,0)
  PhuongThucTT enum
  TrangThai enum
}

Table Ve {
  MaVe int [pk, increment]
  MaHD int [not null, ref: > HoaDon.MaHD]
  MaSuat int [not null, ref: > SuatChieu.MaSuat]
  MaGhe int [not null, ref: > Ghe.MaGhe]
  GiaVe decimal(10,0) [not null]
  TrangThai enum
  NgayDat datetime
}

Table TaiKhoan {
  MaTK int [pk, increment]
  TenDangNhap varchar(50) [not null, unique]
  MatKhauHash varchar(255) [not null]
  VaiTro enum [not null]
  MaNV int [null, ref: - NhanVien.MaNV]
  MaKH int [null, ref: - KhachHang.MaKH]
  NgayTao datetime
}
```
