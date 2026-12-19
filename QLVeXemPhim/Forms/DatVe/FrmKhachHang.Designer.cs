namespace QLVeXemPhim.Forms.DatVe
{
    partial class FrmKhachHang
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
            grpThongTin = new GroupBox();
            lblMa = new Label();
            txtMa = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblDiem = new Label();
            txtDiem = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnChon = new Button();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            dgvKhachHang = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Controls.Add(txtMa);
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblDiem);
            grpThongTin.Controls.Add(txtDiem);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(860, 115);
            grpThongTin.Text = "Thông tin khách hàng";
            //
            // lblMa
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 33);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã KH";
            //
            // txtMa
            //
            txtMa.Location = new Point(95, 30);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(170, 27);
            //
            // lblHoTen
            //
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(285, 33);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(360, 30);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(200, 27);
            txtHoTen.TabIndex = 0;
            //
            // lblSDT
            //
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(580, 33);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "SĐT";
            //
            // txtSDT
            //
            txtSDT.Location = new Point(640, 30);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(200, 27);
            txtSDT.TabIndex = 1;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(15, 73);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(95, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(170, 27);
            txtEmail.TabIndex = 2;
            //
            // lblNgaySinh
            //
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(285, 73);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh";
            //
            // dtpNgaySinh
            //
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(360, 70);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Size = new Size(200, 27);
            dtpNgaySinh.TabIndex = 3;
            //
            // lblDiem
            //
            lblDiem.AutoSize = true;
            lblDiem.Location = new Point(580, 73);
            lblDiem.Name = "lblDiem";
            lblDiem.Text = "Điểm";
            //
            // txtDiem
            //
            txtDiem.Location = new Point(640, 70);
            txtDiem.Name = "txtDiem";
            txtDiem.ReadOnly = true;
            txtDiem.Size = new Size(200, 27);
            //
            // btnThem
            //
            btnThem.Location = new Point(12, 140);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(108, 140);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(204, 140);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(300, 140);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // btnChon
            //
            btnChon.BackColor = Color.Firebrick;
            btnChon.FlatStyle = FlatStyle.Flat;
            btnChon.ForeColor = Color.White;
            btnChon.Location = new Point(396, 140);
            btnChon.Name = "btnChon";
            btnChon.Size = new Size(110, 32);
            btnChon.Text = "Chọn khách";
            btnChon.UseVisualStyleBackColor = false;
            btnChon.Click += btnChon_Click;
            //
            // txtTimKiem
            //
            txtTimKiem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtTimKiem.Location = new Point(530, 143);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm theo tên hoặc SĐT...";
            txtTimKiem.Size = new Size(240, 27);
            //
            // btnTim
            //
            btnTim.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnTim.Location = new Point(776, 140);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(96, 32);
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // dgvKhachHang
            //
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHang.BackgroundColor = SystemColors.Window;
            dgvKhachHang.Location = new Point(12, 185);
            dgvKhachHang.MultiSelect = false;
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.RowHeadersWidth = 30;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.Size = new Size(860, 300);
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            dgvKhachHang.CellDoubleClick += dgvKhachHang_CellDoubleClick;
            //
            // FrmKhachHang
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 497);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(btnChon);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(dgvKhachHang);
            Name = "FrmKhachHang";
            Text = "Khách hàng";
            Load += FrmKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblDiem;
        private TextBox txtDiem;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnChon;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView dgvKhachHang;
    }
}
