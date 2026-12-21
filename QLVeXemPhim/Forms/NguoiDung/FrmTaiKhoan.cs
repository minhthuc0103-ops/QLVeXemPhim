using System.Text;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.NguoiDung
{
    public partial class FrmTaiKhoan : Form
    {
        private bool _dangTai;

        public FrmTaiKhoan()
        {
            InitializeComponent();
        }

        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            if (!Phien.LaAdmin)
            {
                MessageBox.Show("Chỉ admin được quản lý tài khoản.");
                Close();
                return;
            }

            try
            {
                _dangTai = true;
                cboVaiTro.Items.Clear();
                cboVaiTro.Items.AddRange(new object[] { "admin", "nhanvien", "khach" });
                cboVaiTro.SelectedIndex = 2;
                _dangTai = false;
                TaiChuTaiKhoan();
                TaiDanhSach();
                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu:\n" + ex.Message, "Lỗi");
            }
            finally
            {
                _dangTai = false;
            }
        }

        private void TaiDanhSach()
        {
            dgvTaiKhoan.DataSource = Db.Query(
                @"SELECT tk.MaTK, tk.TenDangNhap, tk.VaiTro,
                         COALESCE(nv.HoTen, kh.HoTen) AS HoTen,
                         tk.MaNV, tk.MaKH, tk.NgayTao
                  FROM TaiKhoan tk
                  LEFT JOIN NhanVien nv ON nv.MaNV = tk.MaNV
                  LEFT JOIN KhachHang kh ON kh.MaKH = tk.MaKH
                  ORDER BY tk.MaTK");

            dgvTaiKhoan.Columns["MaNV"].Visible = false;
            dgvTaiKhoan.Columns["MaKH"].Visible = false;
        }

        private void TaiChuTaiKhoan()
        {
            cboChuTaiKhoan.DataSource = null;
            var vaiTro = cboVaiTro.SelectedItem?.ToString();
            if (vaiTro == null) return;

            var danhSach = vaiTro == "khach"
                ? Db.Query(@"SELECT MaKH AS MaChu,
                                    CONCAT(MaKH, ' - ', HoTen) AS HienThi
                             FROM KhachHang ORDER BY HoTen, MaKH")
                : Db.Query(@"SELECT MaNV AS MaChu,
                                    CONCAT(MaNV, ' - ', HoTen) AS HienThi
                             FROM NhanVien ORDER BY HoTen, MaNV");

            cboChuTaiKhoan.DisplayMember = "HienThi";
            cboChuTaiKhoan.ValueMember = "MaChu";
            cboChuTaiKhoan.DataSource = danhSach;
            cboChuTaiKhoan.SelectedIndex = -1;
        }

        private void cboVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dangTai) return;
            try
            {
                TaiChuTaiKhoan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chủ tài khoản:\n" + ex.Message, "Lỗi");
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvTaiKhoan.Rows[e.RowIndex].IsNewRow) return;

            try
            {
                var r = dgvTaiKhoan.Rows[e.RowIndex];
                txtTenDangNhap.Text = Convert.ToString(r.Cells["TenDangNhap"].Value);
                txtMatKhau.Clear();

                _dangTai = true;
                cboVaiTro.SelectedItem = Convert.ToString(r.Cells["VaiTro"].Value);
                _dangTai = false;
                TaiChuTaiKhoan();

                var cotMa = cboVaiTro.SelectedItem?.ToString() == "khach" ? "MaKH" : "MaNV";
                var maChu = r.Cells[cotMa].Value;
                if (maChu != null && maChu != DBNull.Value)
                    cboChuTaiKhoan.SelectedValue = Convert.ToInt32(maChu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được tài khoản đã chọn:\n" + ex.Message, "Lỗi");
            }
            finally
            {
                _dangTai = false;
            }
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
            if (!Phien.LaAdmin)
                return BaoNhap("Chỉ admin được thêm tài khoản.", txtTenDangNhap);

            var ten = txtTenDangNhap.Text.Trim();
            if (ten.Length == 0 || ten.Length > 50)
                return BaoNhap("Tên đăng nhập phải có từ 1 đến 50 ký tự.", txtTenDangNhap);

            var matKhau = txtMatKhau.Text;
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                return BaoNhap("Mật khẩu phải có ít nhất 6 ký tự.", txtMatKhau);

            if (Encoding.UTF8.GetByteCount(matKhau) > 72)
                return BaoNhap("Mật khẩu vượt quá giới hạn 72 byte UTF-8 của BCrypt.", txtMatKhau);

            var vaiTro = cboVaiTro.SelectedItem?.ToString();
            if (vaiTro != "admin" && vaiTro != "nhanvien" && vaiTro != "khach")
                return BaoNhap("Hãy chọn vai trò hợp lệ.", cboVaiTro);

            if (cboChuTaiKhoan.SelectedIndex < 0 || cboChuTaiKhoan.SelectedValue == null)
                return BaoNhap("Hãy chọn nhân viên hoặc khách hàng làm chủ tài khoản.", cboChuTaiKhoan);

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            var ten = txtTenDangNhap.Text.Trim();
            var vaiTro = cboVaiTro.SelectedItem.ToString();
            var maChu = Convert.ToInt32(cboChuTaiKhoan.SelectedValue);

            btnThem.Enabled = false;
            try
            {
                var hash = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                Db.Execute(
                    @"INSERT INTO TaiKhoan
                        (TenDangNhap, MatKhauHash, VaiTro, MaNV, MaKH)
                      VALUES (@ten, @hash, @vaiTro, @maNV, @maKH)",
                    Db.P("@ten", ten),
                    Db.P("@hash", hash),
                    Db.P("@vaiTro", vaiTro),
                    Db.P("@maNV", vaiTro == "khach" ? null : (object)maChu),
                    Db.P("@maKH", vaiTro == "khach" ? (object)maChu : null));
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại. Hãy chọn tên khác.", "Trùng tài khoản");
                txtTenDangNhap.Focus();
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm được tài khoản:\n" + ex.Message, "Lỗi");
                return;
            }
            finally
            {
                btnThem.Enabled = true;
            }

            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboChuTaiKhoan.SelectedIndex = -1;
            MessageBox.Show("Đã thêm tài khoản " + ten + ".", "Thành công");

            try
            {
                TaiDanhSach();
                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tài khoản đã được lưu nhưng chưa tải lại được danh sách.\n"
                    + "Hãy đóng và mở lại form.\n" + ex.Message, "Thông báo");
            }

            txtTenDangNhap.Focus();
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            if (!Phien.LaAdmin)
            {
                MessageBox.Show("Chỉ admin được đổi mật khẩu tại form này.");
                return;
            }

            if (dgvTaiKhoan.SelectedRows.Count != 1)
            {
                MessageBox.Show("Hãy chọn một tài khoản trong bảng trước khi đổi mật khẩu.");
                return;
            }

            var dong = dgvTaiKhoan.SelectedRows[0];
            if (dong.IsNewRow) return;

            // Lấy tài khoản từ dòng được chọn, không dùng ô tên có thể sửa.
            var maTK = Convert.ToInt32(dong.Cells["MaTK"].Value);
            var ten = Convert.ToString(dong.Cells["TenDangNhap"].Value);
            var matKhauMoi = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(matKhauMoi) || matKhauMoi.Length < 6)
            {
                BaoNhap("Mật khẩu mới phải có ít nhất 6 ký tự.", txtMatKhau);
                return;
            }

            if (Encoding.UTF8.GetByteCount(matKhauMoi) > 72)
            {
                BaoNhap("Mật khẩu vượt quá giới hạn 72 byte UTF-8 của BCrypt.", txtMatKhau);
                return;
            }

            if (MessageBox.Show(
                $"Đổi mật khẩu cho tài khoản \"{ten}\" (MaTK = {maTK})?",
                "Xác nhận đổi mật khẩu", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            btnDoiMatKhau.Enabled = false;
            try
            {
                var hash = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);
                var soDong = Db.Execute(
                    "UPDATE TaiKhoan SET MatKhauHash = @hash WHERE MaTK = @ma",
                    Db.P("@hash", hash), Db.P("@ma", maTK));

                if (soDong != 1)
                {
                    MessageBox.Show("Tài khoản không còn tồn tại. Hãy đóng và mở lại form.");
                    return;
                }

                txtMatKhau.Clear();
                MessageBox.Show("Đã đổi mật khẩu cho tài khoản " + ten + ".", "Thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đổi được mật khẩu:\n" + ex.Message, "Lỗi");
            }
            finally
            {
                btnDoiMatKhau.Enabled = true;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!Phien.LaAdmin)
            {
                MessageBox.Show("Chỉ admin được xóa tài khoản.");
                return;
            }

            if (dgvTaiKhoan.SelectedRows.Count != 1)
            {
                MessageBox.Show("Hãy chọn một tài khoản trong bảng trước khi xóa.");
                return;
            }

            var dong = dgvTaiKhoan.SelectedRows[0];
            if (dong.IsNewRow) return;

            // Xác định tài khoản bằng dòng được chọn, không lấy từ ô nhập tên.
            var maTK = Convert.ToInt32(dong.Cells["MaTK"].Value);
            var ten = Convert.ToString(dong.Cells["TenDangNhap"].Value);

            if (maTK == Phien.MaTK)
            {
                MessageBox.Show("Không được xóa tài khoản đang đăng nhập.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(
                $"Xóa tài khoản \"{ten}\" (MaTK = {maTK})?",
                "Xác nhận xóa tài khoản", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            int soDong;
            btnXoa.Enabled = false;
            try
            {
                // Điều kiện thứ hai tiếp tục bảo vệ tài khoản đang đăng nhập.
                soDong = Db.Execute(
                    "DELETE FROM TaiKhoan WHERE MaTK = @ma AND MaTK <> @maDangNhap",
                    Db.P("@ma", maTK), Db.P("@maDangNhap", Phien.MaTK));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được tài khoản:\n" + ex.Message, "Lỗi");
                return;
            }
            finally
            {
                btnXoa.Enabled = true;
            }

            if (soDong == 1)
                MessageBox.Show("Đã xóa tài khoản " + ten + ".", "Thành công");
            else
                MessageBox.Show("Không có tài khoản nào bị xóa. Tài khoản có thể đã được xóa ở phiên khác.");

            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboChuTaiKhoan.SelectedIndex = -1;

            try
            {
                TaiDanhSach();
                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải lại được danh sách tài khoản.\n"
                    + "Hãy đóng và mở lại form.\n" + ex.Message, "Thông báo");
            }

            txtTenDangNhap.Focus();
        }
    }
}
