using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.Phim
{
    // MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
    // Form MẪU đầy đủ Thêm / Sửa / Xóa / Tìm kiếm — các form khác làm theo y hệt.
    public partial class FrmPhim : Form
    {
        public FrmPhim()
        {
            InitializeComponent();
        }

        private void FrmPhim_Load(object sender, EventArgs e)
        {
            cboDoTuoi.Items.AddRange(new object[] { "P", "K", "T13", "T16", "T18" });
            cboTrangThai.Items.AddRange(new object[] { "SapChieu", "DangChieu", "NgungChieu" });

            cboTheLoai.DataSource = Db.Query("SELECT MaTheLoai, TenTheLoai FROM TheLoai ORDER BY TenTheLoai");
            cboTheLoai.DisplayMember = "TenTheLoai";
            cboTheLoai.ValueMember = "MaTheLoai";

            LamMoi();
            TaiDanhSach();
        }

        private void TaiDanhSach(string tuKhoa = "")
        {
            dgvPhim.DataSource = Db.Query(
                @"SELECT p.MaPhim, p.TenPhim, t.TenTheLoai, p.MaTheLoai, p.DaoDien, p.ThoiLuong,
                         p.NgayKhoiChieu, p.DoTuoi, p.TrangThai, p.MoTa
                  FROM Phim p JOIN TheLoai t ON t.MaTheLoai = p.MaTheLoai
                  WHERE p.TenPhim LIKE @tk
                  ORDER BY p.MaPhim DESC",
                Db.P("@tk", "%" + tuKhoa + "%"));
            dgvPhim.Columns["MaTheLoai"].Visible = false;
        }

        private void LamMoi()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtDaoDien.Text = "";
            txtMoTa.Text = "";
            numThoiLuong.Value = 90;
            dtpNgayKhoiChieu.Value = DateTime.Today;
            cboDoTuoi.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;
            if (cboTheLoai.Items.Count > 0) cboTheLoai.SelectedIndex = 0;
            txtTen.Focus();
        }

        // Bấm 1 dòng trong bảng -> đổ dữ liệu lên các ô nhập
        private void dgvPhim_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvPhim.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaPhim"].Value.ToString();
            txtTen.Text = r.Cells["TenPhim"].Value.ToString();
            cboTheLoai.SelectedValue = r.Cells["MaTheLoai"].Value;
            txtDaoDien.Text = r.Cells["DaoDien"].Value.ToString();
            numThoiLuong.Value = Convert.ToDecimal(r.Cells["ThoiLuong"].Value);
            if (r.Cells["NgayKhoiChieu"].Value is DateTime ngay) dtpNgayKhoiChieu.Value = ngay;
            cboDoTuoi.SelectedItem = r.Cells["DoTuoi"].Value.ToString();
            cboTrangThai.SelectedItem = r.Cells["TrangThai"].Value.ToString();
            txtMoTa.Text = r.Cells["MoTa"].Value.ToString();
        }

        private bool KiemTraNhap()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Nhập tên phim", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTen.Focus();
                return false;
            }
            return true;
        }

        private MySqlParameter[] ThamSo() => new[]
        {
            Db.P("@ten", txtTen.Text.Trim()),
            Db.P("@tl", cboTheLoai.SelectedValue),
            Db.P("@dd", txtDaoDien.Text.Trim()),
            Db.P("@tluong", (int)numThoiLuong.Value),
            Db.P("@ngay", dtpNgayKhoiChieu.Value.Date),
            Db.P("@tuoi", cboDoTuoi.Text),
            Db.P("@tt", cboTrangThai.Text),
            Db.P("@mota", txtMoTa.Text.Trim()),
            Db.P("@ma", txtMa.Text == "" ? 0 : int.Parse(txtMa.Text)),
        };

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;
            try
            {
                Db.Execute(@"INSERT INTO Phim (TenPhim, MaTheLoai, DaoDien, ThoiLuong, NgayKhoiChieu, DoTuoi, TrangThai, MoTa)
                             VALUES (@ten, @tl, @dd, @tluong, @ngay, @tuoi, @tt, @mota)", ThamSo());
                TaiDanhSach();
                LamMoi();
                MessageBox.Show("Đã thêm phim", "Thông báo");
            }
            catch (MySqlException ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn phim cần sửa trong bảng", "Thông báo"); return; }
            if (!KiemTraNhap()) return;
            try
            {
                Db.Execute(@"UPDATE Phim SET TenPhim = @ten, MaTheLoai = @tl, DaoDien = @dd, ThoiLuong = @tluong,
                                    NgayKhoiChieu = @ngay, DoTuoi = @tuoi, TrangThai = @tt, MoTa = @mota
                             WHERE MaPhim = @ma", ThamSo());
                TaiDanhSach();
                MessageBox.Show("Đã cập nhật", "Thông báo");
            }
            catch (MySqlException ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn phim cần xóa trong bảng", "Thông báo"); return; }
            if (MessageBox.Show($"Xóa phim \"{txtTen.Text}\"?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM Phim WHERE MaPhim = @ma", Db.P("@ma", int.Parse(txtMa.Text)));
                TaiDanhSach();
                LamMoi();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.RowIsReferenced2)
            {
                // Khóa ngoại: phim đã có suất chiếu thì không xóa được
                MessageBox.Show("Phim đã có suất chiếu, không xóa được. Hãy đổi trạng thái sang 'NgungChieu'.", "Không xóa được",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (MySqlException ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            txtTimKiem.Text = "";
            TaiDanhSach();
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiDanhSach(txtTimKiem.Text.Trim());
    }
}
