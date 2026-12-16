namespace QLVeXemPhim.Forms.NguoiDung
{
    partial class FrmTaiKhoan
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
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            btnThem = new Button();
            btnDoiMatKhau = new Button();
            btnXoa = new Button();
            dgvTaiKhoan = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            SuspendLayout();
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(15, 18);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(125, 15);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(180, 27);
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(325, 18);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(405, 15);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(180, 27);
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblVaiTro
            //
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(605, 18);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò";
            //
            // cboVaiTro
            //
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Location = new Point(665, 15);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(140, 28);
            //
            // btnThem
            //
            btnThem.Location = new Point(15, 55);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnDoiMatKhau
            //
            btnDoiMatKhau.Location = new Point(111, 55);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(130, 32);
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = true;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(247, 55);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // dgvTaiKhoan
            //
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.AllowUserToDeleteRows = false;
            dgvTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.BackgroundColor = SystemColors.Window;
            dgvTaiKhoan.Location = new Point(15, 100);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.RowHeadersWidth = 30;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.Size = new Size(790, 340);
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            //
            // FrmTaiKhoan
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 455);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblVaiTro);
            Controls.Add(cboVaiTro);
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
        private Button btnThem;
        private Button btnDoiMatKhau;
        private Button btnXoa;
        private DataGridView dgvTaiKhoan;
    }
}
