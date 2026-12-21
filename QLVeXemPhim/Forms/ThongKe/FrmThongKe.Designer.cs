namespace QLVeXemPhim.Forms.ThongKe
{
    partial class FrmThongKe
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            boCuc = new TableLayoutPanel();
            boLoc = new FlowLayoutPanel();
            lblThang = new Label();
            numThang = new NumericUpDown();
            lblNam = new Label();
            numNam = new NumericUpDown();
            btnXem = new Button();
            lblTongThang = new Label();
            lblGhiChu = new Label();
            cacTrang = new TabControl();
            trangNgay = new TabPage();
            trangThang = new TabPage();
            trangPhim = new TabPage();
            tachNgay = new SplitContainer();
            tachThang = new SplitContainer();
            tachPhim = new SplitContainer();
            dgvTheoNgay = new DataGridView();
            dgvTheoThang = new DataGridView();
            dgvTheoPhim = new DataGridView();
            bieuDoNgay = new BieuDoDoanhThu();
            bieuDoThang = new BieuDoDoanhThu();
            bieuDoPhim = new BieuDoDoanhThu();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tachNgay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tachThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tachPhim).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoPhim).BeginInit();
            SuspendLayout();

            boCuc.ColumnCount = 1;
            boCuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            boCuc.Dock = DockStyle.Fill;
            boCuc.Name = "boCuc";
            boCuc.RowCount = 4;
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            boCuc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            boLoc.Dock = DockStyle.Fill;
            boLoc.Name = "boLoc";
            boLoc.Padding = new Padding(8, 5, 0, 0);
            boLoc.WrapContents = false;
            lblThang.AutoSize = true;
            lblThang.Margin = new Padding(3, 7, 8, 0);
            lblThang.Text = "Tháng";
            numThang.Minimum = 1;
            numThang.Maximum = 12;
            numThang.Value = 1;
            numThang.Size = new Size(70, 27);
            numThang.Name = "numThang";
            lblNam.AutoSize = true;
            lblNam.Margin = new Padding(18, 7, 8, 0);
            lblNam.Text = "Năm";
            numNam.Minimum = 2000;
            numNam.Maximum = 2100;
            numNam.Value = 2026;
            numNam.Size = new Size(90, 27);
            numNam.Name = "numNam";
            btnXem.Margin = new Padding(18, 0, 0, 0);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(110, 32);
            btnXem.Text = "Xem thống kê";
            btnXem.Click += btnXem_Click;
            boLoc.Controls.AddRange(new Control[] { lblThang, numThang, lblNam, numNam, btnXem });

            lblTongThang.Dock = DockStyle.Fill;
            lblTongThang.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongThang.Name = "lblTongThang";
            lblTongThang.Padding = new Padding(8, 4, 0, 0);
            lblTongThang.Text = "Doanh thu:";
            lblGhiChu.Dock = DockStyle.Fill;
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Padding = new Padding(8, 2, 0, 0);
            lblGhiChu.Font = new Font("Segoe UI", 8.5F);
            cacTrang.Dock = DockStyle.Fill;
            cacTrang.Name = "cacTrang";
            cacTrang.Controls.AddRange(new Control[] { trangNgay, trangThang, trangPhim });
            trangNgay.Text = "Theo ngày";
            trangThang.Text = "Theo tháng";
            trangPhim.Text = "Theo phim (toàn bộ thời gian)";
            trangNgay.Name = "trangNgay";
            trangThang.Name = "trangThang";
            trangPhim.Name = "trangPhim";

            tachNgay.Size = new Size(1000, 460);
            tachNgay.Orientation = Orientation.Horizontal;
            tachNgay.Panel1MinSize = 100;
            tachNgay.Panel2MinSize = 140;
            tachNgay.SplitterDistance = 200;
            tachNgay.Dock = DockStyle.Fill;
            tachNgay.Name = "tachNgay";
            tachNgay.Panel1.Controls.Add(dgvTheoNgay);
            tachNgay.Panel2.Controls.Add(bieuDoNgay);
            trangNgay.Controls.Add(tachNgay);

            tachThang.Size = new Size(1000, 460);
            tachThang.Orientation = Orientation.Horizontal;
            tachThang.Panel1MinSize = 100;
            tachThang.Panel2MinSize = 140;
            tachThang.SplitterDistance = 200;
            tachThang.Dock = DockStyle.Fill;
            tachThang.Name = "tachThang";
            tachThang.Panel1.Controls.Add(dgvTheoThang);
            tachThang.Panel2.Controls.Add(bieuDoThang);
            trangThang.Controls.Add(tachThang);

            tachPhim.Size = new Size(1000, 460);
            tachPhim.Orientation = Orientation.Horizontal;
            tachPhim.Panel1MinSize = 100;
            tachPhim.Panel2MinSize = 140;
            tachPhim.SplitterDistance = 200;
            tachPhim.Dock = DockStyle.Fill;
            tachPhim.Name = "tachPhim";
            tachPhim.Panel1.Controls.Add(dgvTheoPhim);
            tachPhim.Panel2.Controls.Add(bieuDoPhim);
            trangPhim.Controls.Add(tachPhim);

            dgvTheoNgay.Name = "dgvTheoNgay";
            dgvTheoThang.Name = "dgvTheoThang";
            dgvTheoPhim.Name = "dgvTheoPhim";
            dgvTheoNgay.Dock = DockStyle.Fill;
            dgvTheoThang.Dock = DockStyle.Fill;
            dgvTheoPhim.Dock = DockStyle.Fill;
            dgvTheoNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoThang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoNgay.ReadOnly = true;
            dgvTheoThang.ReadOnly = true;
            dgvTheoPhim.ReadOnly = true;
            dgvTheoNgay.AllowUserToAddRows = false;
            dgvTheoThang.AllowUserToAddRows = false;
            dgvTheoPhim.AllowUserToAddRows = false;
            dgvTheoNgay.AllowUserToDeleteRows = false;
            dgvTheoThang.AllowUserToDeleteRows = false;
            dgvTheoPhim.AllowUserToDeleteRows = false;
            dgvTheoNgay.BackgroundColor = Color.White;
            dgvTheoThang.BackgroundColor = Color.White;
            dgvTheoPhim.BackgroundColor = Color.White;
            bieuDoNgay.Dock = DockStyle.Fill;
            bieuDoThang.Dock = DockStyle.Fill;
            bieuDoPhim.Dock = DockStyle.Fill;
            bieuDoNgay.Name = "bieuDoNgay";
            bieuDoThang.Name = "bieuDoThang";
            bieuDoPhim.Name = "bieuDoPhim";

            boCuc.Controls.Add(boLoc, 0, 0);
            boCuc.Controls.Add(lblTongThang, 0, 1);
            boCuc.Controls.Add(lblGhiChu, 0, 2);
            boCuc.Controls.Add(cacTrang, 0, 3);
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 680);
            Controls.Add(boCuc);
            Name = "FrmThongKe";
            Text = "Thống kê doanh thu";
            Load += FrmThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)tachNgay).EndInit();
            ((System.ComponentModel.ISupportInitialize)tachThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)tachPhim).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoNgay).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoPhim).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel boCuc;
        private FlowLayoutPanel boLoc;
        private Label lblThang;
        private NumericUpDown numThang;
        private Label lblNam;
        private NumericUpDown numNam;
        private Button btnXem;
        private Label lblTongThang;
        private Label lblGhiChu;
        private TabControl cacTrang;
        private TabPage trangNgay;
        private TabPage trangThang;
        private TabPage trangPhim;
        private SplitContainer tachNgay;
        private SplitContainer tachThang;
        private SplitContainer tachPhim;
        private DataGridView dgvTheoNgay;
        private DataGridView dgvTheoThang;
        private DataGridView dgvTheoPhim;
        private BieuDoDoanhThu bieuDoNgay;
        private BieuDoDoanhThu bieuDoThang;
        private BieuDoDoanhThu bieuDoPhim;
    }
}
