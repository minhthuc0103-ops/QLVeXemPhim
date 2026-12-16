using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.Phim
{
    // MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
    // KHUNG: lọc suất chiếu theo ngày (gọi procedure sp_TimSuatChieuTheoNgay). Thêm/Sửa/Xóa: TODO.
    public partial class FrmSuatChieu : Form
    {
        public FrmSuatChieu()
        {
            InitializeComponent();
        }

        private void FrmSuatChieu_Load(object sender, EventArgs e)
        {
            cboPhim.DataSource = Db.Query("SELECT MaPhim, TenPhim FROM Phim WHERE TrangThai <> 'NgungChieu' ORDER BY TenPhim");
            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";

            cboPhong.DataSource = Db.Query("SELECT MaPhong, TenPhong FROM PhongChieu ORDER BY MaPhong");
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";

            dtpLoc.Value = new DateTime(2026, 12, 20);   // ngày có dữ liệu mẫu; đổi thành DateTime.Today khi chạy thật
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            // Gọi stored procedure của MariaDB
            dgvSuat.DataSource = Db.Query("CALL sp_TimSuatChieuTheoNgay(@ngay)", Db.P("@ngay", dtpLoc.Value.Date));
        }

        private void btnXem_Click(object sender, EventArgs e) => TaiDanhSach();

        private void dgvSuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvSuat.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaSuat"].Value.ToString();
            cboPhim.Text = r.Cells["TenPhim"].Value.ToString();
            cboPhong.Text = r.Cells["TenPhong"].Value.ToString();
            dtpNgay.Value = (DateTime)r.Cells["NgayChieu"].Value;
            dtpGio.Value = DateTime.Today + (TimeSpan)r.Cells["GioBatDau"].Value;
            numGia.Value = Convert.ToDecimal(r.Cells["GiaVe"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // TODO (Phong): INSERT SuatChieu (MaPhim, MaPhong, NgayChieu, GioBatDau, GiaVe)
            //   - kiểm tra trùng phòng + giờ (bảng đã có UNIQUE -> bắt MySqlErrorCode.DuplicateKeyEntry)
            //   - nâng cao: chặn suất chồng giờ dựa vào ThoiLuong của phim
            MessageBox.Show("TODO (Phong): thêm suất chiếu");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // TODO (Phong): UPDATE SuatChieu (suất đã bán vé thì không cho đổi phòng)
            MessageBox.Show("TODO (Phong): sửa suất chiếu");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // TODO (Phong): DELETE SuatChieu (suất đã có vé thì báo không xóa được)
            MessageBox.Show("TODO (Phong): xóa suất chiếu");
        }
    }
}
