using System.Text.RegularExpressions;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.DatVe
{
    // MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
    // Quản lý khách hàng. Mở từ form Đặt vé ở "chế độ chọn" để thêm nhanh khách mới rồi chọn luôn.
    public partial class FrmKhachHang : Form
    {
        private readonly bool _cheDoChon;

        /// <summary>Mã khách được chọn khi mở ở chế độ chọn.</summary>
        public int? MaKHDaChon { get; private set; }

        public FrmKhachHang() : this(false) { }

        public FrmKhachHang(bool cheDoChon)
        {
            InitializeComponent();
            _cheDoChon = cheDoChon;
            btnChon.Visible = cheDoChon;
            if (cheDoChon)
            {
                Text = "Chọn / thêm khách hàng";
                StartPosition = FormStartPosition.CenterParent;
            }
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            LamMoi();
            TaiDanhSach();
        }

        private void TaiDanhSach(string tuKhoa = "")
        {
            dgvKhachHang.DataSource = Db.Query(
                @"SELECT k.MaKH, k.HoTen, k.SDT, k.Email, k.NgaySinh, k.DiemTichLuy,
                         (SELECT COUNT(*) FROM HoaDon h WHERE h.MaKH = k.MaKH AND h.TrangThai = 'DaThanhToan') AS SoLanMua
                  FROM KhachHang k
                  WHERE k.HoTen LIKE @tk OR k.SDT LIKE @tk
                  ORDER BY k.MaKH DESC",
                Db.P("@tk", "%" + tuKhoa + "%"));
            dgvKhachHang.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void LamMoi()
        {
            txtMa.Text = "";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtEmail.Text = "";
            txtDiem.Text = "0";
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgaySinh.Checked = false;
            txtHoTen.Focus();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvKhachHang.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaKH"].Value.ToString();
            txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
            txtSDT.Text = r.Cells["SDT"].Value.ToString();
            txtEmail.Text = r.Cells["Email"].Value.ToString();
            txtDiem.Text = r.Cells["DiemTichLuy"].Value.ToString();
            if (r.Cells["NgaySinh"].Value is DateTime ns)
            {
                dtpNgaySinh.Value = ns;
                dtpNgaySinh.Checked = true;
            }
            else
            {
                dtpNgaySinh.Checked = false;
            }
        }

        private void dgvKhachHang_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_cheDoChon && e.RowIndex >= 0) btnChon_Click(sender, e);
        }

        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Nhập họ tên", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (!Regex.IsMatch(txtSDT.Text.Trim(), @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }
            var email = txtEmail.Text.Trim();
            if (email != "" && !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Email không hợp lệ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }
            return true;
        }

        private MySqlParameter[] ThamSo() => new[]
        {
            Db.P("@ten", txtHoTen.Text.Trim()),
            Db.P("@sdt", txtSDT.Text.Trim()),
            Db.P("@email", txtEmail.Text.Trim() == "" ? null : txtEmail.Text.Trim()),
            Db.P("@ns", dtpNgaySinh.Checked ? (object)dtpNgaySinh.Value.Date : null),
            Db.P("@ma", txtMa.Text == "" ? 0 : int.Parse(txtMa.Text)),
        };

        private static void BaoLoiTrung(MySqlException ex)
        {
            var truong = ex.Message.Contains("Email") ? "Email" : "Số điện thoại";
            MessageBox.Show($"{truong} này đã có khách hàng khác dùng", "Trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                Db.Execute("INSERT INTO KhachHang (HoTen, SDT, Email, NgaySinh) VALUES (@ten, @sdt, @email, @ns)", ThamSo());
                var maMoi = Convert.ToInt32(Db.Scalar("SELECT MaKH FROM KhachHang WHERE SDT = @sdt", Db.P("@sdt", txtSDT.Text.Trim())));
                TaiDanhSach();
                txtMa.Text = maMoi.ToString();
                if (_cheDoChon)
                {
                    MaKHDaChon = maMoi;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                MessageBox.Show("Đã thêm khách hàng", "Thông báo");
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) { BaoLoiTrung(ex); }
            catch (MySqlException ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn khách hàng cần sửa trong bảng", "Thông báo"); return; }
            if (!KiemTraNhap()) return;
            try
            {
                Db.Execute("UPDATE KhachHang SET HoTen = @ten, SDT = @sdt, Email = @email, NgaySinh = @ns WHERE MaKH = @ma", ThamSo());
                TaiDanhSach();
                MessageBox.Show("Đã cập nhật", "Thông báo");
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) { BaoLoiTrung(ex); }
            catch (MySqlException ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn khách hàng cần xóa trong bảng", "Thông báo"); return; }
            if (MessageBox.Show($"Xóa khách hàng \"{txtHoTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM KhachHang WHERE MaKH = @ma", Db.P("@ma", int.Parse(txtMa.Text)));
                TaiDanhSach();
                LamMoi();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.RowIsReferenced2)
            {
                MessageBox.Show("Khách hàng đã có hóa đơn hoặc tài khoản, không xóa được", "Không xóa được",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            txtTimKiem.Text = "";
            TaiDanhSach();
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiDanhSach(txtTimKiem.Text.Trim());

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn 1 khách trong bảng hoặc thêm khách mới", "Thông báo"); return; }
            MaKHDaChon = int.Parse(txtMa.Text);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
