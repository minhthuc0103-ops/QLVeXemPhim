using QLVeXemPhim.Data;
using QLVeXemPhim.Forms.DatVe;
using QLVeXemPhim.Forms.NguoiDung;
using QLVeXemPhim.Forms.Phim;
using QLVeXemPhim.Forms.ThongKe;

namespace QLVeXemPhim.Forms
{
    /// <summary>Form chính: menu mở các form con, ẩn/hiện menu theo vai trò.</summary>
    public partial class FrmMain : Form
    {
        public bool DaDangXuat { get; private set; }

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = $"Đăng nhập: {Phien.TenDangNhap} ({Phien.VaiTro})";

            // Phân quyền trên giao diện (Hoàng)
            //   admin    : tất cả
            //   nhanvien : phim, suất chiếu, bán vé
            //   khach    : chỉ đặt vé
            mnuPhim.Visible = Phien.LaAdmin || Phien.LaNhanVien;
            mnuQuanTri.Visible = Phien.LaAdmin;
            mnuKhachHang.Visible = Phien.LaAdmin || Phien.LaNhanVien;
        }

        /// <summary>Mở form con trong form chính; nếu đã mở rồi thì đưa lên trên.</summary>
        private void MoForm<T>() where T : Form, new()
        {
            var daMo = MdiChildren.OfType<T>().FirstOrDefault();
            if (daMo != null) { daMo.Activate(); return; }
            var f = new T { MdiParent = this, WindowState = FormWindowState.Maximized };
            f.Show();
        }

        // ----- Phim & Suất chiếu (Phong) -----
        private void mnuQLPhim_Click(object sender, EventArgs e) => MoForm<FrmPhim>();
        private void mnuTheLoai_Click(object sender, EventArgs e) => MoForm<FrmTheLoai>();
        private void mnuPhongChieu_Click(object sender, EventArgs e) => MoForm<FrmPhongChieu>();
        private void mnuSuatChieu_Click(object sender, EventArgs e) => MoForm<FrmSuatChieu>();

        // ----- Bán vé (Thức) -----
        private void mnuDatVe_Click(object sender, EventArgs e) => MoForm<FrmDatVe>();
        private void mnuThanhToan_Click(object sender, EventArgs e) => MoForm<FrmThanhToan>();
        private void mnuKhachHang_Click(object sender, EventArgs e) => MoForm<FrmKhachHang>();

        // ----- Quản trị (Hoàng) -----
        private void mnuNhanVien_Click(object sender, EventArgs e) => MoForm<FrmNhanVien>();
        private void mnuTaiKhoan_Click(object sender, EventArgs e) => MoForm<FrmTaiKhoan>();
        private void mnuThongKe_Click(object sender, EventArgs e) => MoForm<FrmThongKe>();

        // ----- Hệ thống -----
        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            Phien.DangXuat();
            DaDangXuat = true;
            Close();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Close();
    }
}
