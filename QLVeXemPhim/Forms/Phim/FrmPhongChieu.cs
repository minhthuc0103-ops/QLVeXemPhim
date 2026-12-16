using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.Phim
{
    // MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
    // KHUNG: đã có giao diện + tải danh sách. Thêm/Sửa/Xóa làm theo mẫu FrmPhim.
    public partial class FrmPhongChieu : Form
    {
        public FrmPhongChieu()
        {
            InitializeComponent();
        }

        private void FrmPhongChieu_Load(object sender, EventArgs e)
        {
            cboLoaiPhong.Items.AddRange(new object[] { "2D", "3D", "IMAX" });
            cboLoaiPhong.SelectedIndex = 0;
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            dgvPhong.DataSource = Db.Query(
                @"SELECT pc.MaPhong, pc.TenPhong, pc.LoaiPhong, pc.SoHang, pc.SoCot, COUNT(g.MaGhe) AS SoGhe
                  FROM PhongChieu pc LEFT JOIN Ghe g ON g.MaPhong = pc.MaPhong
                  GROUP BY pc.MaPhong ORDER BY pc.MaPhong");
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvPhong.Rows[e.RowIndex];
            txtMa.Text = r.Cells["MaPhong"].Value.ToString();
            txtTen.Text = r.Cells["TenPhong"].Value.ToString();
            cboLoaiPhong.SelectedItem = r.Cells["LoaiPhong"].Value.ToString();
            numSoHang.Value = Convert.ToDecimal(r.Cells["SoHang"].Value);
            numSoCot.Value = Convert.ToDecimal(r.Cells["SoCot"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // TODO (Phong): INSERT PhongChieu, sau đó SINH GHẾ cho phòng mới
            //   (gợi ý: viết procedure sp_SinhGhe(MaPhong) dùng WITH RECURSIVE như trong 02_seed.sql)
            MessageBox.Show("TODO (Phong): thêm phòng chiếu");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // TODO (Phong): UPDATE PhongChieu (đổi số hàng/cột thì phải sinh lại ghế)
            MessageBox.Show("TODO (Phong): sửa phòng chiếu");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // TODO (Phong): DELETE PhongChieu (phòng đã có suất chiếu thì báo không xóa được)
            MessageBox.Show("TODO (Phong): xóa phòng chiếu");
        }
    }
}
