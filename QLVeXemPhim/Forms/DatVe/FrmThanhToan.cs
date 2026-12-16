using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.DatVe
{
    // MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
    // Tra hóa đơn -> xem vé -> thanh toán (gọi sp_ThanhToan, có transaction trong MariaDB) / hủy vé
    public partial class FrmThanhToan : Form
    {
        public FrmThanhToan()
        {
            InitializeComponent();
        }

        /// <summary>Mở form và nạp sẵn 1 hóa đơn (dùng sau khi đặt vé xong).</summary>
        public FrmThanhToan(int maHD) : this()
        {
            numMaHD.Value = maHD;
            Shown += (s, e) => TaiHoaDon();
        }

        private void FrmThanhToan_Load(object sender, EventArgs e)
        {
            cboPhuongThuc.Items.AddRange(new object[] { "TienMat", "ChuyenKhoan", "The", "ViDienTu" });
            cboPhuongThuc.SelectedIndex = 0;
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiHoaDon();

        private void TaiHoaDon()
        {
            var maHD = (int)numMaHD.Value;
            var hd = Db.Query(
                @"SELECT h.*, k.HoTen FROM HoaDon h JOIN KhachHang k ON k.MaKH = h.MaKH WHERE h.MaHD = @hd",
                Db.P("@hd", maHD));
            if (hd.Rows.Count == 0)
            {
                lblThongTin.Text = "Không tìm thấy hóa đơn";
                dgvVe.DataSource = null;
                return;
            }

            var r = hd.Rows[0];
            lblThongTin.Text = $"Khách: {r["HoTen"]}   ·   Ngày lập: {r["NgayLap"]:dd/MM/yyyy HH:mm}   ·   " +
                               $"Trạng thái: {r["TrangThai"]}   ·   Tổng tiền: {Convert.ToDecimal(r["TongTien"]):N0}đ";
            btnThanhToan.Enabled = r["TrangThai"].ToString() == "ChoThanhToan";

            dgvVe.DataSource = Db.Query(
                @"SELECT v.MaVe, p.TenPhim, s.NgayChieu, s.GioBatDau, CONCAT(g.Hang, g.So) AS Ghe, v.GiaVe, v.TrangThai
                  FROM Ve v
                  JOIN SuatChieu s ON s.MaSuat = v.MaSuat
                  JOIN Phim p ON p.MaPhim = s.MaPhim
                  JOIN Ghe g ON g.MaGhe = v.MaGhe
                  WHERE v.MaHD = @hd",
                Db.P("@hd", maHD));
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            try
            {
                Db.Execute("CALL sp_ThanhToan(@hd, @pt)", Db.P("@hd", (int)numMaHD.Value), Db.P("@pt", cboPhuongThuc.Text));
                MessageBox.Show("Thanh toán thành công", "Thông báo");
                TaiHoaDon();
            }
            catch (MySqlException ex)
            {
                // sp_ThanhToan đã ROLLBACK trong MariaDB, ở đây chỉ báo lỗi
                MessageBox.Show("Thanh toán thất bại, đã hoàn tác:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyVe_Click(object sender, EventArgs e)
        {
            if (dgvVe.CurrentRow == null) { MessageBox.Show("Chọn vé cần hủy"); return; }
            // TODO (Thức): xác nhận, CALL sp_HuyVe(@maVe), bắt lỗi khi suất đã chiếu, rồi TaiHoaDon()
            MessageBox.Show("TODO (Thức): hủy vé " + dgvVe.CurrentRow.Cells["MaVe"].Value);
        }
    }
}
