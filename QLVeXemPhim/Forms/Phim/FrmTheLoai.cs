using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.Phim
{
    // MODULE PHIM & SUẤT CHIẾU — Phạm Thái Phong
    public partial class FrmTheLoai : Form
    {
        public FrmTheLoai()
        {
            InitializeComponent();
        }

        private void FrmTheLoai_Load(object sender, EventArgs e) => TaiDanhSach();

        private void TaiDanhSach()
        {
            dgvTheLoai.DataSource = Db.Query(
                @"SELECT t.MaTheLoai, t.TenTheLoai, COUNT(p.MaPhim) AS SoPhim
                  FROM TheLoai t LEFT JOIN Phim p ON p.MaTheLoai = t.MaTheLoai
                  GROUP BY t.MaTheLoai, t.TenTheLoai ORDER BY t.MaTheLoai");
            txtMa.Text = "";
            txtTen.Text = "";
        }

        private void dgvTheLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtMa.Text = dgvTheLoai.Rows[e.RowIndex].Cells["MaTheLoai"].Value.ToString();
            txtTen.Text = dgvTheLoai.Rows[e.RowIndex].Cells["TenTheLoai"].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtTen.Text.Trim() == "") { MessageBox.Show("Nhập tên thể loại"); return; }
            try
            {
                Db.Execute("INSERT INTO TheLoai (TenTheLoai) VALUES (@ten)", Db.P("@ten", txtTen.Text.Trim()));
                TaiDanhSach();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
            {
                MessageBox.Show("Thể loại này đã có", "Trùng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn thể loại cần sửa"); return; }
            Db.Execute("UPDATE TheLoai SET TenTheLoai = @ten WHERE MaTheLoai = @ma",
                Db.P("@ten", txtTen.Text.Trim()), Db.P("@ma", int.Parse(txtMa.Text)));
            TaiDanhSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "") { MessageBox.Show("Chọn thể loại cần xóa"); return; }
            if (MessageBox.Show("Xóa thể loại này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            try
            {
                Db.Execute("DELETE FROM TheLoai WHERE MaTheLoai = @ma", Db.P("@ma", int.Parse(txtMa.Text)));
                TaiDanhSach();
            }
            catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.RowIsReferenced2)
            {
                MessageBox.Show("Thể loại đang có phim, không xóa được", "Không xóa được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
