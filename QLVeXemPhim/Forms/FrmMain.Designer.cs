namespace QLVeXemPhim.Forms
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuPhim = new ToolStripMenuItem();
            mnuQLPhim = new ToolStripMenuItem();
            mnuTheLoai = new ToolStripMenuItem();
            mnuPhongChieu = new ToolStripMenuItem();
            mnuSuatChieu = new ToolStripMenuItem();
            mnuBanVe = new ToolStripMenuItem();
            mnuDatVe = new ToolStripMenuItem();
            mnuThanhToan = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuQuanTri = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip
            //
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuPhim, mnuBanVe, mnuQuanTri });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1100, 28);
            //
            // mnuHeThong
            //
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";
            //
            // mnuDangXuat
            //
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            //
            // mnuPhim
            //
            mnuPhim.DropDownItems.AddRange(new ToolStripItem[] { mnuQLPhim, mnuTheLoai, mnuPhongChieu, mnuSuatChieu });
            mnuPhim.Name = "mnuPhim";
            mnuPhim.Text = "Phim && Suất chiếu";
            //
            // mnuQLPhim
            //
            mnuQLPhim.Name = "mnuQLPhim";
            mnuQLPhim.Text = "Quản lý phim";
            mnuQLPhim.Click += mnuQLPhim_Click;
            //
            // mnuTheLoai
            //
            mnuTheLoai.Name = "mnuTheLoai";
            mnuTheLoai.Text = "Thể loại";
            mnuTheLoai.Click += mnuTheLoai_Click;
            //
            // mnuPhongChieu
            //
            mnuPhongChieu.Name = "mnuPhongChieu";
            mnuPhongChieu.Text = "Phòng chiếu";
            mnuPhongChieu.Click += mnuPhongChieu_Click;
            //
            // mnuSuatChieu
            //
            mnuSuatChieu.Name = "mnuSuatChieu";
            mnuSuatChieu.Text = "Suất chiếu";
            mnuSuatChieu.Click += mnuSuatChieu_Click;
            //
            // mnuBanVe
            //
            mnuBanVe.DropDownItems.AddRange(new ToolStripItem[] { mnuDatVe, mnuThanhToan, mnuKhachHang });
            mnuBanVe.Name = "mnuBanVe";
            mnuBanVe.Text = "Bán vé";
            //
            // mnuDatVe
            //
            mnuDatVe.Name = "mnuDatVe";
            mnuDatVe.Text = "Đặt vé";
            mnuDatVe.Click += mnuDatVe_Click;
            //
            // mnuThanhToan
            //
            mnuThanhToan.Name = "mnuThanhToan";
            mnuThanhToan.Text = "Thanh toán";
            mnuThanhToan.Click += mnuThanhToan_Click;
            //
            // mnuKhachHang
            //
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            //
            // mnuQuanTri
            //
            mnuQuanTri.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien, mnuTaiKhoan, mnuThongKe });
            mnuQuanTri.Name = "mnuQuanTri";
            mnuQuanTri.Text = "Quản trị";
            //
            // mnuNhanVien
            //
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            //
            // mnuTaiKhoan
            //
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Text = "Tài khoản";
            mnuTaiKhoan.Click += mnuTaiKhoan_Click;
            //
            // mnuThongKe
            //
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê doanh thu";
            mnuThongKe.Click += mnuThongKe_Click;
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblNguoiDung });
            statusStrip.Location = new Point(0, 674);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1100, 26);
            //
            // lblNguoiDung
            //
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Text = "Đăng nhập:";
            //
            // FrmMain
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rạp Phim - Quản lý vé xem phim";
            WindowState = FormWindowState.Maximized;
            Load += FrmMain_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuPhim;
        private ToolStripMenuItem mnuQLPhim;
        private ToolStripMenuItem mnuTheLoai;
        private ToolStripMenuItem mnuPhongChieu;
        private ToolStripMenuItem mnuSuatChieu;
        private ToolStripMenuItem mnuBanVe;
        private ToolStripMenuItem mnuDatVe;
        private ToolStripMenuItem mnuThanhToan;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuQuanTri;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuThongKe;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblNguoiDung;
    }
}
