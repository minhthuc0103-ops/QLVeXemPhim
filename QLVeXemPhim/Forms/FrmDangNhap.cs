using QLVeXemPhim.Data;
using QLVeXemPhim.Forms.NguoiDung;

namespace QLVeXemPhim.Forms
{
    // MODULE NGƯỜI DÙNG — Nguyễn Duy Hoàng
    public partial class FrmDangNhap : Form
    {
        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            var ten = txtTenDangNhap.Text.Trim();
            var matKhau = txtMatKhau.Text;
            if (ten == "" || matKhau == "")
            {
                MessageBox.Show("Nhập tên đăng nhập và mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dt = Db.Query("SELECT * FROM TaiKhoan WHERE TenDangNhap = @ten", Db.P("@ten", ten));
                if (dt.Rows.Count == 0 || !BCrypt.Net.BCrypt.Verify(matKhau, dt.Rows[0]["MatKhauHash"].ToString()))
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var r = dt.Rows[0];
                Phien.MaTK = Convert.ToInt32(r["MaTK"]);
                Phien.TenDangNhap = r["TenDangNhap"].ToString();
                Phien.VaiTro = r["VaiTro"].ToString();
                Phien.MaNV = r["MaNV"] == DBNull.Value ? null : Convert.ToInt32(r["MaNV"]);
                Phien.MaKH = r["MaKH"] == DBNull.Value ? null : Convert.ToInt32(r["MaKH"]);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được CSDL:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            using var form = new FrmDangKy();
            if (form.ShowDialog(this) != DialogResult.OK) return;

            txtTenDangNhap.Text = form.TenDangNhapDaDangKy;
            txtMatKhau.Clear();
            txtMatKhau.Focus();
        }
    }
}
