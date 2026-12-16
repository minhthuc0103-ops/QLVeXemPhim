using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.NguoiDung
{
    // MODULE NGƯỜI DÙNG — Nguyễn Duy Hoàng
    // KHUNG: danh sách tài khoản. Thêm / Đổi mật khẩu / Khóa: TODO.
    public partial class FrmTaiKhoan : Form
    {
        public FrmTaiKhoan()
        {
            InitializeComponent();
        }

        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            cboVaiTro.Items.AddRange(new object[] { "admin", "nhanvien", "khach" });
            cboVaiTro.SelectedIndex = 2;
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            dgvTaiKhoan.DataSource = Db.Query(
                @"SELECT tk.MaTK, tk.TenDangNhap, tk.VaiTro,
                         COALESCE(nv.HoTen, kh.HoTen) AS HoTen, tk.NgayTao
                  FROM TaiKhoan tk
                  LEFT JOIN NhanVien nv ON nv.MaNV = tk.MaNV
                  LEFT JOIN KhachHang kh ON kh.MaKH = tk.MaKH
                  ORDER BY tk.MaTK");
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvTaiKhoan.Rows[e.RowIndex];
            txtTenDangNhap.Text = r.Cells["TenDangNhap"].Value.ToString();
            cboVaiTro.SelectedItem = r.Cells["VaiTro"].Value.ToString();
            txtMatKhau.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // TODO (Hoàng): băm mật khẩu bằng BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text)
            //   rồi INSERT TaiKhoan (TenDangNhap, MatKhauHash, VaiTro, MaNV/MaKH)
            MessageBox.Show("TODO (Hoàng): thêm tài khoản");
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // TODO (Hoàng): UPDATE TaiKhoan SET MatKhauHash = @hash WHERE TenDangNhap = @ten
            MessageBox.Show("TODO (Hoàng): đổi mật khẩu");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // TODO (Hoàng): không cho xóa chính tài khoản đang đăng nhập (Phien.TenDangNhap)
            MessageBox.Show("TODO (Hoàng): xóa tài khoản");
        }
    }
}
