namespace QLVeXemPhim.Data
{
    /// <summary>Lưu người đang đăng nhập (dùng để phân quyền trên giao diện).</summary>
    public static class Phien
    {
        public static int MaTK { get; set; }
        public static string TenDangNhap { get; set; }
        public static string VaiTro { get; set; }   // admin | nhanvien | khach
        public static int? MaNV { get; set; }
        public static int? MaKH { get; set; }

        public static bool LaAdmin => VaiTro == "admin";
        public static bool LaNhanVien => VaiTro == "nhanvien";

        public static void DangXuat()
        {
            MaTK = 0; TenDangNhap = null; VaiTro = null; MaNV = null; MaKH = null;
        }
    }
}
