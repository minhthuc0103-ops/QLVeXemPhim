using System.Text.RegularExpressions;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.NguoiDung
{
    public partial class FrmNhanVien : Form
    {
        private bool _dangTai;

        public FrmNhanVien()
        {
            InitializeComponent();
        }

        private bool CoQuyen()
        {
            if (Phien.LaAdmin) return true;
            MessageBox.Show("Chỉ admin được quản lý nhân viên.", "Không có quyền");
            return false;
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            if (!CoQuyen())
            {
                Close();
                return;
            }

            cboChucVu.Items.AddRange(new object[] { "QuanLy", "BanVe", "KiemVe" });
            LamMoi();
            try
            {
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách nhân viên:\n" + ex.Message, "Lỗi");
            }
        }

        private void TaiDanhSach()
        {
            _dangTai = true;
            try
            {
                dgvNhanVien.DataSource = Db.Query(
                    "SELECT MaNV, HoTen, SDT, ChucVu, NgayVaoLam FROM NhanVien ORDER BY MaNV");
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["MaNV"].FillWeight = 10;
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
                dgvNhanVien.Columns["HoTen"].FillWeight = 38;
                dgvNhanVien.Columns["SDT"].HeaderText = "Số điện thoại";
                dgvNhanVien.Columns["SDT"].FillWeight = 20;
                dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức vụ";
                dgvNhanVien.Columns["ChucVu"].FillWeight = 16;
                dgvNhanVien.Columns["NgayVaoLam"].HeaderText = "Ngày vào làm";
                dgvNhanVien.Columns["NgayVaoLam"].FillWeight = 20;
                dgvNhanVien.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvNhanVien.ClearSelection();
            }
            finally
            {
                _dangTai = false;
            }
        }

        private void LamMoi()
        {
            _dangTai = true;
            try
            {
                dgvNhanVien.ClearSelection();
                txtMa.Clear();
                txtHoTen.Clear();
                txtSDT.Clear();
                cboChucVu.SelectedItem = "BanVe";
                dtpNgayVaoLam.Value = DateTime.Today;
                dtpNgayVaoLam.Checked = true;
                btnThem.Enabled = true;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
            }
            finally
            {
                _dangTai = false;
            }
            txtHoTen.Focus();
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangTai) return;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            if (dgvNhanVien.SelectedRows.Count != 1) return;

            var dong = dgvNhanVien.SelectedRows[0];
            if (dong.IsNewRow) return;

            try
            {
                txtMa.Text = Convert.ToString(dong.Cells["MaNV"].Value);
                txtHoTen.Text = Convert.ToString(dong.Cells["HoTen"].Value);
                txtSDT.Text = Convert.ToString(dong.Cells["SDT"].Value);
                cboChucVu.SelectedIndex = -1;
                cboChucVu.SelectedItem = Convert.ToString(dong.Cells["ChucVu"].Value);

                if (dong.Cells["NgayVaoLam"].Value is DateTime ngay)
                {
                    dtpNgayVaoLam.Value = ngay;
                    dtpNgayVaoLam.Checked = true;
                }
                else
                {
                    dtpNgayVaoLam.Value = DateTime.Today;
                    dtpNgayVaoLam.Checked = false;
                }

                btnThem.Enabled = false;
                btnSua.Enabled = true;
                btnXoa.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không đọc được nhân viên đã chọn:\n" + ex.Message, "Lỗi");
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
            var hoTen = txtHoTen.Text.Trim();
            if (hoTen.Length == 0 || hoTen.Length > 100)
                return BaoNhap("Họ tên phải có từ 1 đến 100 ký tự.", txtHoTen);

            var sdt = txtSDT.Text.Trim();
            if (sdt != "" && !Regex.IsMatch(sdt, @"^0[0-9]{9}$"))
                return BaoNhap("Số điện thoại gồm 10 chữ số, bắt đầu bằng 0; có thể để trống.", txtSDT);

            var chucVu = cboChucVu.SelectedItem?.ToString();
            if (chucVu != "QuanLy" && chucVu != "BanVe" && chucVu != "KiemVe")
                return BaoNhap("Hãy chọn chức vụ hợp lệ.", cboChucVu);

            return true;
        }

        private MySqlParameter[] ThamSo(int maNV = 0) => new[]
        {
            Db.P("@ma", maNV),
            Db.P("@hoTen", txtHoTen.Text.Trim()),
            Db.P("@sdt", txtSDT.Text.Trim() == "" ? null : txtSDT.Text.Trim()),
            Db.P("@chucVu", cboChucVu.SelectedItem?.ToString()),
            Db.P("@ngay", dtpNgayVaoLam.Checked ? (object)dtpNgayVaoLam.Value.Date : null)
        };

        private bool LayNhanVienDaChon(out int maNV, out string hoTen)
        {
            maNV = 0;
            hoTen = "";
            if (dgvNhanVien.SelectedRows.Count != 1)
            {
                MessageBox.Show("Hãy chọn một nhân viên trong bảng.");
                return false;
            }

            var dong = dgvNhanVien.SelectedRows[0];
            if (dong.IsNewRow) return false;
            maNV = Convert.ToInt32(dong.Cells["MaNV"].Value);
            hoTen = Convert.ToString(dong.Cells["HoTen"].Value);
            return true;
        }

        private void SauKhiLuu(string thongBao)
        {
            LamMoi();
            MessageBox.Show(thongBao, "Thành công");
            try
            {
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thao tác đã hoàn tất nhưng chưa tải lại được danh sách.\n"
                    + "Hãy đóng và mở lại form.\n" + ex.Message, "Thông báo");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) return;
            if (dgvNhanVien.SelectedRows.Count != 0)
            {
                MessageBox.Show("Nhấn Làm mới trước khi thêm nhân viên.");
                return;
            }
            if (!KiemTraNhap()) return;

            try
            {
                Db.Execute(@"INSERT INTO NhanVien (HoTen, SDT, ChucVu, NgayVaoLam)
                             VALUES (@hoTen, @sdt, @chucVu, @ngay)", ThamSo());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm được nhân viên:\n" + ex.Message, "Lỗi");
                return;
            }
            SauKhiLuu("Đã thêm nhân viên.");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) return;
            if (!LayNhanVienDaChon(out var maNV, out _)) return;
            if (!KiemTraNhap()) return;

            try
            {
                var soDong = Db.Execute(
                    @"UPDATE NhanVien
                      SET HoTen = @hoTen, SDT = @sdt, ChucVu = @chucVu, NgayVaoLam = @ngay
                      WHERE MaNV = @ma", ThamSo(maNV));

                if (soDong != 1)
                {
                    MessageBox.Show("Không có dữ liệu thay đổi hoặc nhân viên không còn tồn tại. Hãy nhấn Làm mới.");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không sửa được nhân viên:\n" + ex.Message, "Lỗi");
                return;
            }
            SauKhiLuu("Đã cập nhật nhân viên.");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) return;
            if (!LayNhanVienDaChon(out var maNV, out var hoTen)) return;

            if (Phien.MaNV == maNV)
            {
                MessageBox.Show("Không thể xóa hồ sơ nhân viên đang đăng nhập.", "Không thể xóa");
                return;
            }

            if (MessageBox.Show(
                $"Xóa nhân viên \"{hoTen}\" (MaNV = {maNV})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            try
            {
                var soDong = Db.Execute("DELETE FROM NhanVien WHERE MaNV = @ma", Db.P("@ma", maNV));
                if (soDong != 1)
                {
                    MessageBox.Show("Nhân viên không còn tồn tại. Hãy nhấn Làm mới.");
                    return;
                }
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.RowIsReferenced2)
            {
                MessageBox.Show("Nhân viên đã được liên kết với tài khoản hoặc hóa đơn nên không thể xóa.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xóa được nhân viên:\n" + ex.Message, "Lỗi");
                return;
            }
            SauKhiLuu("Đã xóa nhân viên.");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!CoQuyen()) return;
            LamMoi();
            try
            {
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải lại được danh sách nhân viên:\n" + ex.Message, "Lỗi");
            }
        }
    }
}
