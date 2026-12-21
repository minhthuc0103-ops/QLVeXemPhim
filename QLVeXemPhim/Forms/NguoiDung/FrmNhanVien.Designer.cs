namespace QLVeXemPhim.Forms.NguoiDung
{
    partial class FrmNhanVien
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
            lblMa = new Label();
            txtMa = new TextBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblChucVu = new Label();
            cboChucVu = new ComboBox();
            lblNgayVaoLam = new Label();
            dtpNgayVaoLam = new DateTimePicker();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvNhanVien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();

            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 18);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã NV";

            txtMa.Location = new Point(85, 15);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(80, 27);
            txtMa.TabStop = false;

            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(190, 18);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên";

            txtHoTen.Location = new Point(255, 15);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(290, 27);
            txtHoTen.TabIndex = 0;

            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(565, 18);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "SĐT (tùy chọn)";

            txtSDT.Location = new Point(680, 15);
            txtSDT.MaxLength = 15;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(210, 27);
            txtSDT.TabIndex = 1;

            lblChucVu.AutoSize = true;
            lblChucVu.Location = new Point(15, 58);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Text = "Chức vụ";

            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChucVu.Location = new Point(125, 55);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(170, 28);
            cboChucVu.TabIndex = 2;

            lblNgayVaoLam.AutoSize = true;
            lblNgayVaoLam.Location = new Point(335, 58);
            lblNgayVaoLam.Name = "lblNgayVaoLam";
            lblNgayVaoLam.Text = "Ngày vào làm";

            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.Location = new Point(470, 55);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.ShowCheckBox = true;
            dtpNgayVaoLam.Size = new Size(220, 27);
            dtpNgayVaoLam.TabIndex = 3;

            btnThem.Location = new Point(15, 100);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;

            btnSua.Enabled = false;
            btnSua.Location = new Point(111, 100);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;

            btnXoa.Enabled = false;
            btnXoa.Location = new Point(207, 100);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.Location = new Point(303, 100);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 32);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AllowUserToDeleteRows = false;
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = SystemColors.Window;
            dgvNhanVien.Location = new Point(15, 150);
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersWidth = 30;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(890, 375);
            dgvNhanVien.TabIndex = 8;
            dgvNhanVien.SelectionChanged += dgvNhanVien_SelectionChanged;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 540);
            Controls.Add(lblMa);
            Controls.Add(txtMa);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblSDT);
            Controls.Add(txtSDT);
            Controls.Add(lblChucVu);
            Controls.Add(cboChucVu);
            Controls.Add(lblNgayVaoLam);
            Controls.Add(dtpNgayVaoLam);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(dgvNhanVien);
            Name = "FrmNhanVien";
            Text = "Quản lý nhân viên";
            Load += FrmNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMa;
        private TextBox txtMa;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblChucVu;
        private ComboBox cboChucVu;
        private Label lblNgayVaoLam;
        private DateTimePicker dtpNgayVaoLam;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvNhanVien;
    }
}
