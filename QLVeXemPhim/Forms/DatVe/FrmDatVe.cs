using System.Data;
using MySqlConnector;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.DatVe
{
    // MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
    // Luồng: chọn phim -> chọn suất -> bấm ghế trên sơ đồ -> chọn khách -> Đặt vé -> Thanh toán
    public partial class FrmDatVe : Form
    {
        private int _maSuat;
        private readonly HashSet<int> _gheDangChon = new();
        private readonly HashSet<int> _gheVip = new();
        private readonly Dictionary<int, decimal> _giaGhe = new();   // giá từng ghế (đã gồm phụ thu) lấy từ fn_GiaVe
        private readonly ToolTip _tip = new();

        private static readonly Color MauTrong = Color.Gainsboro;
        private static readonly Color MauVip = Color.NavajoWhite;
        private static readonly Color MauDaDat = Color.DimGray;
        private static readonly Color MauDangChon = Color.Firebrick;

        public FrmDatVe()
        {
            InitializeComponent();
        }

        private void FrmDatVe_Load(object sender, EventArgs e)
        {
            cboPhim.DataSource = Db.Query("SELECT MaPhim, TenPhim FROM Phim WHERE TrangThai = 'DangChieu' ORDER BY TenPhim");
            cboPhim.DisplayMember = "TenPhim";
            cboPhim.ValueMember = "MaPhim";
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;

            TaiKhachHang();
            // Khách tự đặt: khóa ô chọn khách, ẩn nút thêm khách
            if (Phien.VaiTro == "khach")
            {
                cboKhachHang.SelectedValue = Phien.MaKH ?? 0;
                cboKhachHang.Enabled = false;
                btnThemKhach.Visible = false;
            }

            TaiSuatChieu();
        }

        private void TaiKhachHang(int? chonMaKH = null)
        {
            cboKhachHang.DataSource = Db.Query("SELECT MaKH, CONCAT(HoTen, ' - ', COALESCE(SDT, '')) AS HienThi FROM KhachHang ORDER BY HoTen");
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
            if (chonMaKH.HasValue) cboKhachHang.SelectedValue = chonMaKH.Value;
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e) => TaiSuatChieu();

        private void TaiSuatChieu()
        {
            _maSuat = 0;
            pnlGhe.Controls.Clear();
            _gheDangChon.Clear();
            CapNhatTongTien();
            if (cboPhim.SelectedValue is not int maPhim) return;

            // Chỉ hiện suất chưa chiếu
            var suat = Db.Query(
                @"SELECT s.MaSuat, pc.TenPhong AS Phong, s.NgayChieu AS Ngay, s.GioBatDau AS Gio, s.GiaVe AS Gia,
                         pc.SoHang * pc.SoCot
                           - (SELECT COUNT(*) FROM Ve v WHERE v.MaSuat = s.MaSuat AND v.TrangThai = 'DaDat') AS ConTrong
                  FROM SuatChieu s JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong
                  WHERE s.MaPhim = @phim AND TIMESTAMP(s.NgayChieu, s.GioBatDau) > NOW()
                  ORDER BY s.NgayChieu, s.GioBatDau",
                Db.P("@phim", maPhim));
            dgvSuat.DataSource = suat;
            dgvSuat.Columns["MaSuat"].Visible = false;
            dgvSuat.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM";
            dgvSuat.Columns["Gio"].DefaultCellStyle.Format = @"hh\:mm";
            dgvSuat.Columns["Gia"].DefaultCellStyle.Format = "N0";
            dgvSuat.Columns["ConTrong"].HeaderText = "Trống";

            if (suat.Rows.Count > 0) ChonSuat(0);
        }

        private void dgvSuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) ChonSuat(e.RowIndex);
        }

        private void ChonSuat(int dong)
        {
            dgvSuat.ClearSelection();
            dgvSuat.Rows[dong].Selected = true;
            _maSuat = Convert.ToInt32(dgvSuat.Rows[dong].Cells["MaSuat"].Value);
            VeSoDoGhe();
        }

        /// <summary>Sinh nút ghế theo dữ liệu bảng Ghe + Ve của suất đang chọn.</summary>
        private void VeSoDoGhe()
        {
            _gheDangChon.Clear();
            _gheVip.Clear();
            _giaGhe.Clear();
            pnlGhe.SuspendLayout();
            pnlGhe.Controls.Clear();

            var ghe = Db.Query(
                @"SELECT g.MaGhe, g.Hang, g.So, g.LoaiGhe, fn_GiaVe(@suat, g.MaGhe) AS Gia,
                         EXISTS(SELECT 1 FROM Ve v WHERE v.MaSuat = @suat AND v.MaGhe = g.MaGhe AND v.TrangThai = 'DaDat') AS DaDat
                  FROM Ghe g
                  WHERE g.MaPhong = (SELECT MaPhong FROM SuatChieu WHERE MaSuat = @suat)
                  ORDER BY g.Hang, g.So",
                Db.P("@suat", _maSuat));

            const int kichThuoc = 38, khoangCach = 4, lePhai = 30;
            foreach (DataRow r in ghe.Rows)
            {
                var maGhe = Convert.ToInt32(r["MaGhe"]);
                var hang = r["Hang"].ToString()[0];
                var so = Convert.ToInt32(r["So"]);
                var daDat = Convert.ToInt32(r["DaDat"]) == 1;
                var loai = r["LoaiGhe"].ToString();
                var vip = loai != "Thuong";
                var gia = Convert.ToDecimal(r["Gia"]);
                _giaGhe[maGhe] = gia;
                if (vip) _gheVip.Add(maGhe);

                var btn = new Button
                {
                    Text = $"{hang}{so}",
                    Tag = maGhe,
                    Size = new Size(kichThuoc, kichThuoc - 6),
                    Location = new Point(lePhai + (so - 1) * (kichThuoc + khoangCach), 10 + (hang - 'A') * (kichThuoc + khoangCach)),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 7F),
                    BackColor = daDat ? MauDaDat : (vip ? MauVip : MauTrong),
                    ForeColor = daDat ? Color.White : Color.Black,
                    Enabled = !daDat,
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += Ghe_Click;
                _tip.SetToolTip(btn, daDat ? $"{btn.Text} - đã có người đặt" : $"{btn.Text} - ghế {loai} - {gia:N0}đ");
                pnlGhe.Controls.Add(btn);
            }

            pnlGhe.ResumeLayout();
            CapNhatTongTien();
        }

        private void Ghe_Click(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            var maGhe = (int)btn.Tag;
            if (_gheDangChon.Remove(maGhe))
            {
                btn.BackColor = _gheVip.Contains(maGhe) ? MauVip : MauTrong;
                btn.ForeColor = Color.Black;
            }
            else
            {
                _gheDangChon.Add(maGhe);
                btn.BackColor = MauDangChon;
                btn.ForeColor = Color.White;
            }
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            var tenGhe = pnlGhe.Controls.OfType<Button>().Where(b => _gheDangChon.Contains((int)b.Tag)).Select(b => b.Text);
            lblGheChon.Text = "Ghế đã chọn: " + (_gheDangChon.Count == 0 ? "(chưa chọn)" : string.Join(", ", tenGhe));
            var tong = _gheDangChon.Sum(g => _giaGhe.TryGetValue(g, out var gia) ? gia : 0);
            lblTongTien.Text = $"Tổng tiền: {tong:N0}đ";
        }

        private void btnThemKhach_Click(object sender, EventArgs e)
        {
            using var f = new FrmKhachHang(cheDoChon: true);
            if (f.ShowDialog(this) == DialogResult.OK && f.MaKHDaChon.HasValue)
                TaiKhachHang(f.MaKHDaChon.Value);
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            if (_maSuat == 0 || _gheDangChon.Count == 0)
            {
                MessageBox.Show("Chọn suất chiếu và ít nhất 1 ghế", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboKhachHang.SelectedValue is not int maKH)
            {
                MessageBox.Show("Chọn khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Toàn bộ việc đặt vé nằm trong 1 TRANSACTION của procedure sp_DatNhieuVe:
                // 1 ghế lỗi -> MariaDB ROLLBACK cả hóa đơn, không ghế nào bị giữ.
                using var conn = Db.MoKetNoi();
                using var cmd = new MySqlCommand("sp_DatNhieuVe", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("p_MaKH", maKH);
                cmd.Parameters.AddWithValue("p_MaNV", (object)Phien.MaNV ?? DBNull.Value);
                cmd.Parameters.AddWithValue("p_MaSuat", _maSuat);
                cmd.Parameters.AddWithValue("p_DsGhe", "[" + string.Join(",", _gheDangChon) + "]");
                var outMaHD = new MySqlParameter("p_MaHD", MySqlDbType.Int32) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outMaHD);
                cmd.ExecuteNonQuery();

                var maHD = Convert.ToInt32(outMaHD.Value);
                MessageBox.Show($"Đặt vé thành công!\nMã hóa đơn: {maHD}\n{lblTongTien.Text}", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                VeSoDoGhe();
                MoThanhToan(maHD);
            }
            catch (MySqlException ex)
            {
                // Lỗi do trigger / procedure (SQLSTATE 45000) -> thông báo tiếng Việt đã viết sẵn trong SQL
                MessageBox.Show("Đặt vé thất bại, toàn bộ giao dịch đã được hoàn tác.\n\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                VeSoDoGhe();   // vẽ lại vì có thể ghế vừa bị người khác đặt
            }
        }

        private void MoThanhToan(int maHD)
        {
            var f = new FrmThanhToan(maHD);
            if (MdiParent != null)
            {
                f.MdiParent = MdiParent;
                f.WindowState = FormWindowState.Maximized;
                f.Show();
            }
            else
            {
                f.ShowDialog(this);
            }
        }
    }
}
