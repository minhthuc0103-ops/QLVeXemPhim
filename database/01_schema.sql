-- =====================================================================
-- ĐỀ TÀI 11: QUẢN LÝ VÉ XEM PHIM VỚI MARIADB
-- File 01: Tạo CSDL và 10 bảng
-- Chạy: mariadb -u root -P 3307 < database/01_schema.sql
-- =====================================================================

DROP DATABASE IF EXISTS QLVeXemPhim;
CREATE DATABASE QLVeXemPhim CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE QLVeXemPhim;

-- ---------------------------------------------------------------------
-- MODULE 1: PHIM & SUẤT CHIẾU (Phạm Thái Phong)
-- ---------------------------------------------------------------------
CREATE TABLE TheLoai (
    MaTheLoai   INT AUTO_INCREMENT PRIMARY KEY,
    TenTheLoai  VARCHAR(100) NOT NULL UNIQUE
) ENGINE = InnoDB;

CREATE TABLE Phim (
    MaPhim          INT AUTO_INCREMENT PRIMARY KEY,
    TenPhim         VARCHAR(200) NOT NULL,
    MaTheLoai       INT NOT NULL,
    DaoDien         VARCHAR(100),
    ThoiLuong       INT NOT NULL CHECK (ThoiLuong > 0),          -- phút
    NgayKhoiChieu   DATE,
    DoTuoi          ENUM('P','K','T13','T16','T18') DEFAULT 'P',
    MoTa            TEXT,
    Poster          VARCHAR(255),
    TrangThai       ENUM('SapChieu','DangChieu','NgungChieu') DEFAULT 'SapChieu',
    CONSTRAINT fk_phim_theloai FOREIGN KEY (MaTheLoai) REFERENCES TheLoai(MaTheLoai)
) ENGINE = InnoDB;

CREATE TABLE PhongChieu (
    MaPhong     INT AUTO_INCREMENT PRIMARY KEY,
    TenPhong    VARCHAR(50) NOT NULL UNIQUE,
    LoaiPhong   ENUM('2D','3D','IMAX') DEFAULT '2D',
    SoHang      INT NOT NULL CHECK (SoHang > 0),
    SoCot       INT NOT NULL CHECK (SoCot > 0)
) ENGINE = InnoDB;

CREATE TABLE SuatChieu (
    MaSuat      INT AUTO_INCREMENT PRIMARY KEY,
    MaPhim      INT NOT NULL,
    MaPhong     INT NOT NULL,
    NgayChieu   DATE NOT NULL,
    GioBatDau   TIME NOT NULL,
    GiaVe       DECIMAL(10,0) NOT NULL CHECK (GiaVe >= 0),
    CONSTRAINT fk_suat_phim  FOREIGN KEY (MaPhim)  REFERENCES Phim(MaPhim),
    CONSTRAINT fk_suat_phong FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong),
    CONSTRAINT uq_suat UNIQUE (MaPhong, NgayChieu, GioBatDau)
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
-- MODULE 3 (tạo trước vì bảng HoaDon tham chiếu): NGƯỜI DÙNG (Nguyễn Duy Hoàng)
-- ---------------------------------------------------------------------
CREATE TABLE NhanVien (
    MaNV        INT AUTO_INCREMENT PRIMARY KEY,
    HoTen       VARCHAR(100) NOT NULL,
    SDT         VARCHAR(15),
    ChucVu      ENUM('QuanLy','BanVe','KiemVe') DEFAULT 'BanVe',
    NgayVaoLam  DATE
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
-- MODULE 2: ĐẶT VÉ & THANH TOÁN (Tô Minh Thức)
-- ---------------------------------------------------------------------
CREATE TABLE Ghe (
    MaGhe       INT AUTO_INCREMENT PRIMARY KEY,
    MaPhong     INT NOT NULL,
    Hang        CHAR(1) NOT NULL,                 -- A, B, C...
    So          INT NOT NULL,                     -- 1, 2, 3...
    LoaiGhe     ENUM('Thuong','VIP','Doi') DEFAULT 'Thuong',
    CONSTRAINT fk_ghe_phong FOREIGN KEY (MaPhong) REFERENCES PhongChieu(MaPhong),
    CONSTRAINT uq_ghe UNIQUE (MaPhong, Hang, So)
) ENGINE = InnoDB;

CREATE TABLE KhachHang (
    MaKH        INT AUTO_INCREMENT PRIMARY KEY,
    HoTen       VARCHAR(100) NOT NULL,
    SDT         VARCHAR(15) UNIQUE,
    Email       VARCHAR(100) UNIQUE,
    NgaySinh    DATE,
    DiemTichLuy INT DEFAULT 0
) ENGINE = InnoDB;

CREATE TABLE HoaDon (
    MaHD            INT AUTO_INCREMENT PRIMARY KEY,
    MaKH            INT NOT NULL,
    MaNV            INT NULL,                       -- NULL nếu khách tự đặt online
    NgayLap         DATETIME DEFAULT CURRENT_TIMESTAMP,
    TongTien        DECIMAL(12,0) DEFAULT 0,
    PhuongThucTT    ENUM('TienMat','ChuyenKhoan','The','ViDienTu') DEFAULT 'TienMat',
    TrangThai       ENUM('ChoThanhToan','DaThanhToan','DaHuy') DEFAULT 'ChoThanhToan',
    CONSTRAINT fk_hd_kh FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT fk_hd_nv FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
) ENGINE = InnoDB;

CREATE TABLE Ve (
    MaVe        INT AUTO_INCREMENT PRIMARY KEY,
    MaHD        INT NOT NULL,
    MaSuat      INT NOT NULL,
    MaGhe       INT NOT NULL,
    GiaVe       DECIMAL(10,0) NOT NULL,
    TrangThai   ENUM('DaDat','DaHuy') DEFAULT 'DaDat',
    NgayDat     DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_ve_hd   FOREIGN KEY (MaHD)   REFERENCES HoaDon(MaHD),
    CONSTRAINT fk_ve_suat FOREIGN KEY (MaSuat) REFERENCES SuatChieu(MaSuat),
    CONSTRAINT fk_ve_ghe  FOREIGN KEY (MaGhe)  REFERENCES Ghe(MaGhe)
    -- Không dùng UNIQUE(MaSuat, MaGhe) vì vé đã hủy vẫn giữ lại lịch sử.
    -- Việc chặn đặt trùng ghế do TRIGGER đảm nhận (database/datve_thanhtoan/triggers.sql).
) ENGINE = InnoDB;

-- ---------------------------------------------------------------------
-- MODULE 3: TÀI KHOẢN (Nguyễn Duy Hoàng)
-- ---------------------------------------------------------------------
CREATE TABLE TaiKhoan (
    MaTK            INT AUTO_INCREMENT PRIMARY KEY,
    TenDangNhap     VARCHAR(50) NOT NULL UNIQUE,
    MatKhauHash     VARCHAR(255) NOT NULL,
    VaiTro          ENUM('admin','nhanvien','khach') NOT NULL DEFAULT 'khach',
    MaNV            INT NULL,
    MaKH            INT NULL,
    NgayTao         DATETIME DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_tk_nv FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT fk_tk_kh FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
) ENGINE = InnoDB;
