using System.Data;
using System.Globalization;
using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.ThongKe
{
    public partial class FrmThongKe : Form
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");

        public FrmThongKe()
        {
            InitializeComponent();
            foreach (var tach in new[] { tachNgay, tachThang, tachPhim })
                tach.SizeChanged += (_, _) => CanChieuCao(tach);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            foreach (var tach in new[] { tachNgay, tachThang, tachPhim }) CanChieuCao(tach);
        }

        private static void CanChieuCao(SplitContainer tach)
        {
            var toiDa = tach.ClientSize.Height - tach.Panel2MinSize - tach.SplitterWidth;
            if (toiDa < tach.Panel1MinSize) return;
            tach.SplitterDistance = Math.Clamp(tach.ClientSize.Height / 2, tach.Panel1MinSize, toiDa);
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            if (!Phien.LaAdmin)
            {
                MessageBox.Show("Chỉ admin được xem thống kê doanh thu.");
                Close();
                return;
            }
            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;
            TaiThongKe();
        }

        private void btnXem_Click(object sender, EventArgs e) => TaiThongKe();

        private void TaiThongKe()
        {
            if (!Phien.LaAdmin)
            {
                MessageBox.Show("Chỉ admin được xem thống kê doanh thu.");
                return;
            }
            btnXem.Enabled = false;
            UseWaitCursor = true;
            try
            {
                var thang = (int)numThang.Value;
                var nam = (int)numNam.Value;
                HienThi(ThongKeDuLieu.Doc(thang, nam), thang, nam);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thống kê:\n" + ex.Message, "Lỗi");
            }
            finally
            {
                btnXem.Enabled = true;
                UseWaitCursor = false;
            }
        }

        internal void HienThi(KetQuaThongKe duLieu, int thang, int nam)
        {
            numThang.Value = thang;
            numNam.Value = nam;
            dgvTheoNgay.DataSource = duLieu.TheoNgay;
            dgvTheoThang.DataSource = duLieu.TheoThang;
            dgvTheoPhim.DataSource = duLieu.TheoPhim;
            DinhDangTien(dgvTheoNgay);
            DinhDangTien(dgvTheoThang);
            DinhDangTien(dgvTheoPhim);
            dgvTheoNgay.Columns["Ngay"].HeaderText = "Ngày";
            dgvTheoNgay.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvTheoThang.Columns["Thang"].HeaderText = "Tháng";
            dgvTheoPhim.Columns["MaPhim"].HeaderText = "Mã phim";
            dgvTheoPhim.Columns["TenPhim"].HeaderText = "Tên phim";
            dgvTheoPhim.Columns["TenPhim"].FillWeight = 180;
            dgvTheoPhim.Columns["SoVe"].HeaderText = "Số vé";

            bieuDoNgay.CapNhat($"Doanh thu từng ngày trong tháng {thang}/{nam} (đồng)",
                duLieu.TheoNgay.AsEnumerable().Select(r => new KeyValuePair<string, decimal>(
                    r.Field<DateTime>("Ngay").ToString("dd"), r.Field<decimal>("DoanhThu"))), 32);
            bieuDoThang.CapNhat($"Doanh thu từng tháng năm {nam} (đồng)",
                duLieu.TheoThang.AsEnumerable().Select(r => new KeyValuePair<string, decimal>(
                    "T" + r.Field<int>("Thang").ToString("00"), r.Field<decimal>("DoanhThu"))));
            bieuDoPhim.CapNhat("Doanh thu theo phim, toàn bộ thời gian (đồng)",
                duLieu.TheoPhim.AsEnumerable().Select(r => new KeyValuePair<string, decimal>(
                    Convert.ToString(r["TenPhim"]), Convert.ToDecimal(r["DoanhThu"]))));

            lblTongThang.Text = $"Tháng {thang}/{nam}: {duLieu.TongThang.ToString("N0", Vi)} đ"
                + $"     Tổng năm {nam}: {duLieu.TongNam.ToString("N0", Vi)} đ";
            var tongNgay = duLieu.TheoNgay.AsEnumerable().Sum(r => r.Field<decimal>("DoanhThu"));
            var tongThang = duLieu.TheoThang.AsEnumerable()
                .Where(r => r.Field<int>("Thang") == thang).Sum(r => r.Field<decimal>("DoanhThu"));
            var khop = tongNgay == duLieu.TongThang && tongThang == duLieu.TongThang;
            lblTongThang.ForeColor = khop ? Color.FromArgb(16, 70, 95) : Color.Firebrick;
            lblGhiChu.Text = khop
                ? "Ngày/tháng tính theo ngày lập hóa đơn đã thanh toán. Theo phim: toàn bộ thời gian. Kéo thanh cuộn để xem hết biểu đồ."
                : "Số liệu doanh thu tháng chưa khớp giữa các nguồn. Vui lòng kiểm tra dữ liệu thống kê.";
            trangNgay.Text = $"Theo ngày ({thang}/{nam})";
            trangThang.Text = $"Theo tháng ({nam})";
        }

        private static void DinhDangTien(DataGridView bang)
        {
            bang.Columns["DoanhThu"].HeaderText = "Doanh thu (đồng)";
            bang.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            bang.Columns["DoanhThu"].DefaultCellStyle.FormatProvider = Vi;
            bang.Columns["DoanhThu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }
}
