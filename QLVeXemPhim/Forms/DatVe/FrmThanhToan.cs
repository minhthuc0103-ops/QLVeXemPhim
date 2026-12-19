using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.DatVe
{
    // MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
    // Tra hóa đơn -> xem vé -> thanh toán / hủy vé / hủy cả hóa đơn
    // Mọi thao tác ghi đều gọi procedure có TRANSACTION trong MariaDB.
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
            dgvVe.SelectionChanged += (s, ev) => CapNhatNutHuyVe();
            TaiHoaDonCho();
        }

        // Khách chỉ được xem hóa đơn của chính mình
        private static string DieuKienKhach => Phien.VaiTro == "khach" ? " AND h.MaKH = @kh" : "";
        private static MySqlParameter ThamSoKhach => Db.P("@kh", Phien.MaKH ?? 0);

        private void TaiHoaDonCho()
        {
            var dt = Db.Query(
                @"SELECT h.MaHD, CONCAT('#', h.MaHD, ' - ', k.HoTen, ' - ', FORMAT(h.TongTien, 0), 'đ') AS HienThi
                  FROM HoaDon h JOIN KhachHang k ON k.MaKH = h.MaKH
                  WHERE h.TrangThai = 'ChoThanhToan'" + DieuKienKhach + @"
                  ORDER BY h.MaHD DESC",
                ThamSoKhach);
            cboHoaDonCho.DataSource = dt;
            cboHoaDonCho.DisplayMember = "HienThi";
            cboHoaDonCho.ValueMember = "MaHD";
            cboHoaDonCho.SelectedIndex = -1;
        }

        private void cboHoaDonCho_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboHoaDonCho.SelectedValue is int maHD)
            {
                numMaHD.Value = maHD;
                TaiHoaDon();
            }
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiHoaDon();

        private void TaiHoaDon()
        {
            var maHD = (int)numMaHD.Value;
            var hd = Db.Query(
                @"SELECT h.*, k.HoTen, k.DiemTichLuy FROM HoaDon h JOIN KhachHang k ON k.MaKH = h.MaKH
                  WHERE h.MaHD = @hd" + DieuKienKhach,
                Db.P("@hd", maHD), ThamSoKhach);

            if (hd.Rows.Count == 0)
            {
                lblThongTin.Text = "Không tìm thấy hóa đơn";
                dgvVe.DataSource = null;
                btnThanhToan.Enabled = btnHuyHoaDon.Enabled = btnHuyVe.Enabled = false;
                return;
            }

            var r = hd.Rows[0];
            var trangThai = r["TrangThai"].ToString();
            lblThongTin.Text = $"Khách: {r["HoTen"]} ({r["DiemTichLuy"]} điểm)   ·   Lập: {r["NgayLap"]:dd/MM/yyyy HH:mm}   ·   " +
                               $"{TenTrangThai(trangThai)}   ·   Tổng: {Convert.ToDecimal(r["TongTien"]):N0}đ";
            lblThongTin.ForeColor = trangThai == "DaThanhToan" ? Color.SeaGreen : trangThai == "DaHuy" ? Color.Gray : Color.Firebrick;

            var choThanhToan = trangThai == "ChoThanhToan";
            btnThanhToan.Enabled = choThanhToan;
            btnHuyHoaDon.Enabled = choThanhToan;
            cboPhuongThuc.Enabled = choThanhToan;
            if (!choThanhToan) cboPhuongThuc.SelectedItem = r["PhuongThucTT"].ToString();

            dgvVe.DataSource = Db.Query(
                @"SELECT v.MaVe, p.TenPhim AS Phim, pc.TenPhong AS Phong, s.NgayChieu AS Ngay, s.GioBatDau AS Gio,
                         CONCAT(g.Hang, g.So) AS Ghe, g.LoaiGhe AS Loai, v.GiaVe AS Gia, v.TrangThai,
                         TIMESTAMP(s.NgayChieu, s.GioBatDau) > NOW() AS ChuaChieu
                  FROM Ve v
                  JOIN SuatChieu s   ON s.MaSuat = v.MaSuat
                  JOIN Phim p        ON p.MaPhim = s.MaPhim
                  JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
                  JOIN Ghe g         ON g.MaGhe = v.MaGhe
                  WHERE v.MaHD = @hd
                  ORDER BY g.Hang, g.So",
                Db.P("@hd", maHD));
            dgvVe.Columns["ChuaChieu"].Visible = false;
            dgvVe.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvVe.Columns["Gio"].DefaultCellStyle.Format = @"hh\:mm";
            dgvVe.Columns["Gia"].DefaultCellStyle.Format = "N0";
            foreach (DataGridViewRow row in dgvVe.Rows)
                if (row.Cells["TrangThai"].Value.ToString() == "DaHuy")
                    row.DefaultCellStyle.ForeColor = Color.Gray;

            CapNhatNutHuyVe();
        }

        private static string TenTrangThai(string tt) => tt switch
        {
            "ChoThanhToan" => "Chờ thanh toán",
            "DaThanhToan" => "Đã thanh toán",
            "DaHuy" => "Đã hủy",
            _ => tt,
        };

        private void CapNhatNutHuyVe()
        {
            var row = dgvVe.CurrentRow;
            btnHuyVe.Enabled = row != null
                && row.Cells["TrangThai"].Value?.ToString() == "DaDat"
                && Convert.ToInt32(row.Cells["ChuaChieu"].Value) == 1;
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            var maHD = (int)numMaHD.Value;
            try
            {
                Db.Execute("CALL sp_ThanhToan(@hd, @pt)", Db.P("@hd", maHD), Db.P("@pt", cboPhuongThuc.Text));
                MessageBox.Show($"Thanh toán hóa đơn #{maHD} thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiHoaDon();
                TaiHoaDonCho();
            }
            catch (MySqlException ex)
            {
                // sp_ThanhToan đã ROLLBACK trong MariaDB, ở đây chỉ báo lỗi
                MessageBox.Show("Thanh toán thất bại, đã hoàn tác:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyVe_Click(object sender, EventArgs e)
        {
            var row = dgvVe.CurrentRow;
            if (row == null) { MessageBox.Show("Chọn vé cần hủy"); return; }

            var maVe = Convert.ToInt32(row.Cells["MaVe"].Value);
            var ghe = row.Cells["Ghe"].Value;
            if (MessageBox.Show($"Hủy vé ghế {ghe}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.Execute("CALL sp_HuyVe(@ve)", Db.P("@ve", maVe));
                MessageBox.Show($"Đã hủy vé ghế {ghe}", "Thông báo");
                TaiHoaDon();
                TaiHoaDonCho();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Không hủy được vé:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyHoaDon_Click(object sender, EventArgs e)
        {
            var maHD = (int)numMaHD.Value;
            if (MessageBox.Show($"Hủy toàn bộ hóa đơn #{maHD}? Các ghế sẽ được trả lại.", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                Db.Execute("CALL sp_HuyHoaDon(@hd)", Db.P("@hd", maHD));
                TaiHoaDon();
                TaiHoaDonCho();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Không hủy được hóa đơn:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
