namespace QLVeXemPhim.Forms.NguoiDung
{
    partial class FrmDangKy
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
            lblTieuDe = new Label();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblXacNhanMatKhau = new Label();
            txtXacNhanMatKhau = new TextBox();
            btnDangKy = new Button();
            btnHuy = new Button();
            SuspendLayout();

            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(540, 40);
            lblTieuDe.Text = "ĐĂNG KÝ KHÁCH HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 78);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên";

            txtHoTen.Location = new Point(210, 75);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(340, 27);
            txtHoTen.TabIndex = 0;

            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(20, 118);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "Số điện thoại";

            txtSDT.Location = new Point(210, 115);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(340, 27);
            txtSDT.TabIndex = 1;

            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(20, 158);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email (tùy chọn)";

            txtEmail.Location = new Point(210, 155);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(340, 27);
            txtEmail.TabIndex = 2;

            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(20, 198);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh (tùy chọn)";

            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(210, 195);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Size = new Size(340, 27);
            dtpNgaySinh.TabIndex = 3;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1);
            dtpNgaySinh.MaxDate = DateTime.Today;
            dtpNgaySinh.Checked = false;

            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(20, 248);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập";

            txtTenDangNhap.Location = new Point(210, 245);
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(340, 27);
            txtTenDangNhap.TabIndex = 4;

            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(20, 288);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu";

            txtMatKhau.Location = new Point(210, 285);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(340, 27);
            txtMatKhau.TabIndex = 5;
            txtMatKhau.UseSystemPasswordChar = true;

            lblXacNhanMatKhau.AutoSize = true;
            lblXacNhanMatKhau.Location = new Point(20, 328);
            lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            lblXacNhanMatKhau.Text = "Nhập lại mật khẩu";

            txtXacNhanMatKhau.Location = new Point(210, 325);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.Size = new Size(340, 27);
            txtXacNhanMatKhau.TabIndex = 6;
            txtXacNhanMatKhau.UseSystemPasswordChar = true;

            btnDangKy.Location = new Point(210, 375);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(150, 36);
            btnDangKy.TabIndex = 7;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = true;
            btnDangKy.Click += btnDangKy_Click;

            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(370, 375);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(130, 36);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;

            AcceptButton = btnDangKy;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(580, 440);
            Controls.Add(lblTieuDe);
            Controls.Add(lblHoTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblSDT);
            Controls.Add(txtSDT);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(lblNgaySinh);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblXacNhanMatKhau);
            Controls.Add(txtXacNhanMatKhau);
            Controls.Add(btnDangKy);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmDangKy";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký khách hàng";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblXacNhanMatKhau;
        private TextBox txtXacNhanMatKhau;
        private Button btnDangKy;
        private Button btnHuy;
    }
}
