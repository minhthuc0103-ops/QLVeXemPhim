namespace QLVeXemPhim.Forms.DatVe
{
    partial class FrmDatVe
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
            lblPhim = new Label();
            cboPhim = new ComboBox();
            lblSuat = new Label();
            dgvSuat = new DataGridView();
            lblManHinh = new Label();
            pnlGhe = new Panel();
            lblChuThich = new Label();
            lblKhachHang = new Label();
            cboKhachHang = new ComboBox();
            btnThemKhach = new Button();
            lblGheChon = new Label();
            lblTongTien = new Label();
            btnDatVe = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSuat).BeginInit();
            SuspendLayout();
            //
            // lblPhim
            //
            lblPhim.AutoSize = true;
            lblPhim.Location = new Point(15, 18);
            lblPhim.Name = "lblPhim";
            lblPhim.Text = "1. Chọn phim";
            //
            // cboPhim
            //
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.Location = new Point(15, 42);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(330, 28);
            //
            // lblSuat
            //
            lblSuat.AutoSize = true;
            lblSuat.Location = new Point(15, 82);
            lblSuat.Name = "lblSuat";
            lblSuat.Text = "2. Chọn suất chiếu";
            //
            // dgvSuat
            //
            dgvSuat.AllowUserToAddRows = false;
            dgvSuat.AllowUserToDeleteRows = false;
            dgvSuat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvSuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuat.BackgroundColor = SystemColors.Window;
            dgvSuat.Location = new Point(15, 106);
            dgvSuat.MultiSelect = false;
            dgvSuat.Name = "dgvSuat";
            dgvSuat.ReadOnly = true;
            dgvSuat.RowHeadersVisible = false;
            dgvSuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuat.Size = new Size(330, 480);
            dgvSuat.CellClick += dgvSuat_CellClick;
            //
            // lblManHinh
            //
            lblManHinh.BackColor = Color.Silver;
            lblManHinh.Location = new Point(370, 42);
            lblManHinh.Name = "lblManHinh";
            lblManHinh.Size = new Size(460, 24);
            lblManHinh.Text = "3. Chọn ghế  —  MÀN HÌNH";
            lblManHinh.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlGhe
            //
            pnlGhe.AutoScroll = true;
            pnlGhe.BorderStyle = BorderStyle.FixedSingle;
            pnlGhe.Location = new Point(370, 75);
            pnlGhe.Name = "pnlGhe";
            pnlGhe.Size = new Size(600, 300);
            //
            // lblChuThich
            //
            lblChuThich.AutoSize = true;
            lblChuThich.ForeColor = Color.DimGray;
            lblChuThich.Location = new Point(370, 382);
            lblChuThich.Name = "lblChuThich";
            lblChuThich.Text = "Xám nhạt: thường   ·   Cam: VIP   ·   Xám đậm: đã đặt   ·   Đỏ: đang chọn";
            //
            // lblKhachHang
            //
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(370, 420);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Text = "4. Khách hàng";
            //
            // cboKhachHang
            //
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.Location = new Point(480, 417);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(300, 28);
            //
            // btnThemKhach
            //
            btnThemKhach.Location = new Point(788, 415);
            btnThemKhach.Name = "btnThemKhach";
            btnThemKhach.Size = new Size(130, 32);
            btnThemKhach.Text = "+ Khách mới";
            btnThemKhach.UseVisualStyleBackColor = true;
            btnThemKhach.Click += btnThemKhach_Click;
            //
            // lblGheChon
            //
            lblGheChon.AutoSize = true;
            lblGheChon.Location = new Point(370, 460);
            lblGheChon.Name = "lblGheChon";
            lblGheChon.Text = "Ghế đã chọn: (chưa chọn)";
            //
            // lblTongTien
            //
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Firebrick;
            lblTongTien.Location = new Point(370, 490);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Text = "Tổng tiền: 0đ";
            //
            // btnDatVe
            //
            btnDatVe.BackColor = Color.Firebrick;
            btnDatVe.FlatStyle = FlatStyle.Flat;
            btnDatVe.ForeColor = Color.White;
            btnDatVe.Location = new Point(370, 535);
            btnDatVe.Name = "btnDatVe";
            btnDatVe.Size = new Size(160, 40);
            btnDatVe.Text = "Đặt vé";
            btnDatVe.UseVisualStyleBackColor = false;
            btnDatVe.Click += btnDatVe_Click;
            //
            // FrmDatVe
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(990, 600);
            Controls.Add(lblPhim);
            Controls.Add(cboPhim);
            Controls.Add(lblSuat);
            Controls.Add(dgvSuat);
            Controls.Add(lblManHinh);
            Controls.Add(pnlGhe);
            Controls.Add(lblChuThich);
            Controls.Add(lblKhachHang);
            Controls.Add(cboKhachHang);
            Controls.Add(btnThemKhach);
            Controls.Add(lblGheChon);
            Controls.Add(lblTongTien);
            Controls.Add(btnDatVe);
            Name = "FrmDatVe";
            Text = "Đặt vé";
            Load += FrmDatVe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSuat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPhim;
        private ComboBox cboPhim;
        private Label lblSuat;
        private DataGridView dgvSuat;
        private Label lblManHinh;
        private Panel pnlGhe;
        private Label lblChuThich;
        private Label lblKhachHang;
        private ComboBox cboKhachHang;
        private Button btnThemKhach;
        private Label lblGheChon;
        private Label lblTongTien;
        private Button btnDatVe;
    }
}
