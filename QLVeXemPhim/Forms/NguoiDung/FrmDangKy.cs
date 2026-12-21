using System.Text;
using System.Text.RegularExpressions;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.NguoiDung
{
    public partial class FrmDangKy : Form
    {
        public string TenDangNhapDaDangKy { get; private set; } = "";

        public FrmDangKy()
        {
            InitializeComponent();
        }

        private bool BaoNhap(string thongBao, Control oNhap)
        {
            MessageBox.Show(thongBao, "Kiểm tra dữ liệu",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            oNhap.Focus();
            return false;
        }

        private bool KiemTraNhap()
        {
            var hoTen = txtHoTen.Text.Trim();
            if (hoTen.Length == 0 || hoTen.Length > 100)
                return BaoNhap("Họ tên phải có từ 1 đến 100 ký tự.", txtHoTen);

            if (!Regex.IsMatch(txtSDT.Text.Trim(), @"^0[0-9]{9}$"))
                return BaoNhap("Số điện thoại phải có 10 chữ số, bắt đầu bằng 0.", txtSDT);

            var email = txtEmail.Text.Trim();
            if (email.Length > 100 ||
                (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")))
                return BaoNhap("Email không hợp lệ hoặc dài quá 100 ký tự.", txtEmail);

            if (dtpNgaySinh.Checked && dtpNgaySinh.Value.Date > DateTime.Today)
                return BaoNhap("Ngày sinh không được sau ngày hôm nay.", dtpNgaySinh);

            var ten = txtTenDangNhap.Text.Trim();
            if (ten.Length == 0 || ten.Length > 50)
                return BaoNhap("Tên đăng nhập phải có từ 1 đến 50 ký tự.", txtTenDangNhap);

            var matKhau = txtMatKhau.Text;
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                return BaoNhap("Mật khẩu phải có ít nhất 6 ký tự.", txtMatKhau);

            if (Encoding.UTF8.GetByteCount(matKhau) > 72)
                return BaoNhap("Mật khẩu vượt quá giới hạn 72 byte UTF-8 của BCrypt.", txtMatKhau);

            if (matKhau != txtXacNhanMatKhau.Text)
                return BaoNhap("Mật khẩu xác nhận chưa khớp.", txtXacNhanMatKhau);

            return true;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            var tenDangNhap = txtTenDangNhap.Text.Trim();
            var email = txtEmail.Text.Trim();
            btnDangKy.Enabled = false;
            UseWaitCursor = true;

            try
            {
                var hash = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                // Hai INSERT phải dùng chung kết nối và transaction.
                using var ketNoi = Db.MoKetNoi();
                using var giaoDich = ketNoi.BeginTransaction();

                using var lenhKhachHang = new MySqlCommand(
                    @"INSERT INTO KhachHang (HoTen, SDT, Email, NgaySinh)
                      VALUES (@hoTen, @sdt, @email, @ngaySinh)", ketNoi, giaoDich);

                lenhKhachHang.Parameters.AddRange(new[]
                {
                    Db.P("@hoTen", txtHoTen.Text.Trim()),
                    Db.P("@sdt", txtSDT.Text.Trim()),
                    Db.P("@email", email == "" ? null : email),
                    Db.P("@ngaySinh", dtpNgaySinh.Checked ? (object)dtpNgaySinh.Value.Date : null)
                });
                lenhKhachHang.ExecuteNonQuery();

                // ID thuộc bản ghi vừa tạo, trên đúng kết nối này.
                var maKH = lenhKhachHang.LastInsertedId;

                using var lenhTaiKhoan = new MySqlCommand(
                    @"INSERT INTO TaiKhoan
                        (TenDangNhap, MatKhauHash, VaiTro, MaNV, MaKH)
                      VALUES (@ten, @hash, 'khach', NULL, @maKH)", ketNoi, giaoDich);

                lenhTaiKhoan.Parameters.AddRange(new[]
                {
                    Db.P("@ten", tenDangNhap),
                    Db.P("@hash", hash),
                    Db.P("@maKH", maKH)
                });
                lenhTaiKhoan.ExecuteNonQuery();

                // Chỉ xác nhận khi cả hai INSERT đều thành công.
                // Nếu có lỗi trước Commit, using Dispose transaction sẽ Rollback.
                giaoDich.Commit();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                if (ex.Message.Contains("TenDangNhap", StringComparison.OrdinalIgnoreCase))
                    BaoNhap("Tên đăng nhập đã được sử dụng. Hãy chọn tên khác.", txtTenDangNhap);
                else if (ex.Message.Contains("SDT", StringComparison.OrdinalIgnoreCase))
                    BaoNhap("Số điện thoại đã được sử dụng.", txtSDT);
                else if (ex.Message.Contains("Email", StringComparison.OrdinalIgnoreCase))
                    BaoNhap("Email đã được sử dụng.", txtEmail);
                else
                    MessageBox.Show("Tên đăng nhập, số điện thoại hoặc email đã được sử dụng.",
                        "Trùng dữ liệu");
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đăng ký được:\n" + ex.Message, "Lỗi");
                return;
            }
            finally
            {
                btnDangKy.Enabled = true;
                UseWaitCursor = false;
            }

            TenDangNhapDaDangKy = tenDangNhap;
            txtMatKhau.Clear();
            txtXacNhanMatKhau.Clear();
            MessageBox.Show("Đăng ký thành công. Bạn có thể đăng nhập bằng tài khoản vừa tạo.",
                "Thành công");
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
