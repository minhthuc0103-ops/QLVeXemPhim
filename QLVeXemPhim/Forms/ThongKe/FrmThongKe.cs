using QLVeXemPhim.Data;

namespace QLVeXemPhim.Forms.ThongKe
{
    // MODULE THỐNG KÊ — Nguyễn Duy Hoàng
    // Dùng VIEW v_DoanhThuTheoPhim và FUNCTION fn_DoanhThuThang của MariaDB
    public partial class FrmThongKe : Form
    {
        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            numThang.Value = DateTime.Today.Month;
            numNam.Value = DateTime.Today.Year;
            TaiThongKe();
        }

        private void btnXem_Click(object sender, EventArgs e) => TaiThongKe();

        private void TaiThongKe()
        {
            var tong = Db.Scalar("SELECT fn_DoanhThuThang(@thang, @nam)",
                Db.P("@thang", (int)numThang.Value), Db.P("@nam", (int)numNam.Value));
            lblTongThang.Text = $"Doanh thu tháng {numThang.Value}/{numNam.Value}: {Convert.ToDecimal(tong):N0}đ";

            dgvTheoPhim.DataSource = Db.Query("SELECT TenPhim, SoVe, DoanhThu FROM v_DoanhThuTheoPhim ORDER BY DoanhThu DESC");

            // TODO (Hoàng): thêm tab doanh thu theo ngày / theo tháng (view v_DoanhThuTheoNgay, v_DoanhThuTheoThang)
            // TODO (Hoàng): vẽ biểu đồ (System.Windows.Forms.DataVisualization hoặc ScottPlot)
        }
    }
}
