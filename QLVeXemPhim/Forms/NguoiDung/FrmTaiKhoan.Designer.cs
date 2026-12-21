namespace QLVeXemPhim.Forms.NguoiDung
{
    partial class FrmTaiKhoan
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
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            lblChuTaiKhoan = new Label();
            cboChuTaiKhoan = new ComboBox();
            btnThem = new Button();
            btnDoiMatKhau = new Button();
            btnXoa = new Button();
            dgvTaiKhoan = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();

            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(15, 18);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập";

            txtTenDangNhap.Location = new Point(125, 15);
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(180, 27);
            txtTenDangNhap.TabIndex = 0;

            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(325, 18);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";

            txtMatKhau.Location = new Point(405, 15);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(180, 27);
            txtMatKhau.TabIndex = 1;
            txtMatKhau.UseSystemPasswordChar = true;

            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(605, 18);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò";

            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Location = new Point(665, 15);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(140, 28);
            cboVaiTro.TabIndex = 2;
            cboVaiTro.SelectedIndexChanged += cboVaiTro_SelectedIndexChanged;

            lblChuTaiKhoan.AutoSize = true;
            lblChuTaiKhoan.Location = new Point(15, 58);
            lblChuTaiKhoan.Name = "lblChuTaiKhoan";
            lblChuTaiKhoan.Text = "Chủ tài khoản";

            cboChuTaiKhoan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChuTaiKhoan.Location = new Point(125, 55);
            cboChuTaiKhoan.Name = "cboChuTaiKhoan";
            cboChuTaiKhoan.Size = new Size(460, 28);
            cboChuTaiKhoan.TabIndex = 3;

            btnThem.Location = new Point(15, 95);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;

            btnDoiMatKhau.Location = new Point(111, 95);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(130, 32);
            btnDoiMatKhau.TabIndex = 5;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = true;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;

            btnXoa.Location = new Point(247, 95);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;

            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.BackgroundColor = SystemColors.Window;
            dgvTaiKhoan.Location = new Point(15, 140);
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersWidth = 30;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(790, 345);
            dgvTaiKhoan.TabIndex = 7;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 500);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblVaiTro);
            Controls.Add(cboVaiTro);
            Controls.Add(lblChuTaiKhoan);
            Controls.Add(cboChuTaiKhoan);
            Controls.Add(btnThem);
            Controls.Add(btnDoiMatKhau);
            Controls.Add(btnXoa);
            Controls.Add(dgvTaiKhoan);
            Name = "FrmTaiKhoan";
            Text = "Tài khoản";
            Load += FrmTaiKhoan_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private Label lblChuTaiKhoan;
        private ComboBox cboChuTaiKhoan;
        private Button btnThem;
        private Button btnDoiMatKhau;
        private Button btnXoa;
        private DataGridView dgvTaiKhoan;
    }
}
