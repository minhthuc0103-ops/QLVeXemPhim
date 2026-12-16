using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.DatVe
{
    // MODULE ĐẶT VÉ & THANH TOÁN — Tô Minh Thức
    // Luồng: chọn phim -> chọn suất -> bấm ghế trên sơ đồ -> chọn khách -> Đặt vé
    public partial class FrmDatVe : Form
    {
        private int _maSuat;
        private decimal _giaVe;
        private readonly HashSet<int> _gheDangChon = new();
        private readonly HashSet<int> _gheVip = new();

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

            cboKhachHang.DataSource = Db.Query("SELECT MaKH, CONCAT(HoTen, ' - ', SDT) AS HienThi FROM KhachHang ORDER BY HoTen");
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
            // Khách tự đặt thì khóa ô chọn khách
            if (Phien.VaiTro == "khach" && Phien.MaKH.HasValue)
            {
                cboKhachHang.SelectedValue = Phien.MaKH.Value;
                cboKhachHang.Enabled = false;
            }

            TaiSuatChieu();
        }

        private void cboPhim_SelectedIndexChanged(object sender, EventArgs e) => TaiSuatChieu();

        private void TaiSuatChieu()
        {
            if (cboPhim.SelectedValue is not int maPhim) return;
            dgvSuat.DataSource = Db.Query("CALL sp_TimSuatChieuTheoPhim(@ma)", Db.P("@ma", maPhim));
            pnlGhe.Controls.Clear();
            _gheDangChon.Clear();
            CapNhatTongTien();
        }

        private void dgvSuat_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvSuat.Rows[e.RowIndex];
            _maSuat = Convert.ToInt32(r.Cells["MaSuat"].Value);
            _giaVe = Convert.ToDecimal(r.Cells["GiaVe"].Value);
            VeSoDoGhe();
        }

        /// <summary>Sinh nút ghế theo dữ liệu bảng Ghe + Ve của suất đang chọn.</summary>
        private void VeSoDoGhe()
        {
            _gheDangChon.Clear();
            _gheVip.Clear();
            pnlGhe.SuspendLayout();
            pnlGhe.Controls.Clear();

            var ghe = Db.Query(
                @"SELECT g.MaGhe, g.Hang, g.So, g.LoaiGhe,
                         EXISTS(SELECT 1 FROM Ve v WHERE v.MaSuat = @suat AND v.MaGhe = g.MaGhe AND v.TrangThai = 'DaDat') AS DaDat
                  FROM Ghe g
                  WHERE g.MaPhong = (SELECT MaPhong FROM SuatChieu WHERE MaSuat = @suat)
                  ORDER BY g.Hang, g.So",
                Db.P("@suat", _maSuat));

            const int kichThuoc = 38, khoangCach = 4, lePhai = 30;
            foreach (System.Data.DataRow r in ghe.Rows)
            {
                var hang = r["Hang"].ToString()[0];
                var so = Convert.ToInt32(r["So"]);
                var daDat = Convert.ToInt32(r["DaDat"]) == 1;
                var vip = r["LoaiGhe"].ToString() == "VIP";
                if (vip) _gheVip.Add(Convert.ToInt32(r["MaGhe"]));

                var btn = new Button
                {
                    Text = $"{hang}{so}",
                    Tag = Convert.ToInt32(r["MaGhe"]),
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
            // TODO (Thức): ghế VIP cộng thêm phụ thu
            lblTongTien.Text = $"Tổng tiền: {_gheDangChon.Count * _giaVe:N0}đ";
        }

        private void btnDatVe_Click(object sender, EventArgs e)
        {
            if (_maSuat == 0 || _gheDangChon.Count == 0)
            {
                MessageBox.Show("Chọn suất chiếu và ít nhất 1 ghế", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // TODO (Thức): đặt vé trong 1 TRANSACTION
            //   using var conn = Db.MoKetNoi();
            //   using var tx = conn.BeginTransaction();
            //   1. INSERT INTO HoaDon (MaKH, MaNV, TrangThai) VALUES (@kh, @nv, 'ChoThanhToan'); lấy MaHD = LAST_INSERT_ID()
            //   2. Với mỗi ghế trong _gheDangChon: CALL sp_DatVe(@hd, @suat, @ghe)
            //   3. tx.Commit();
            //   catch (MySqlException ex) khi trigger báo trùng ghế (SQLSTATE 45000) -> tx.Rollback(), báo lỗi, VeSoDoGhe()
            //   4. Mở FrmThanhToan với MaHD vừa tạo
            MessageBox.Show("TODO (Thức): xử lý đặt vé", "Đang làm");
        }
    }
}
