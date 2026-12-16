namespace QLVeXemPhim.Forms.Phim
{
    partial class FrmPhim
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
            lblTen = new Label();
            txtTen = new TextBox();
            lblTheLoai = new Label();
            cboTheLoai = new ComboBox();
            lblDaoDien = new Label();
            txtDaoDien = new TextBox();
            lblThoiLuong = new Label();
            numThoiLuong = new NumericUpDown();
            lblNgay = new Label();
            dtpNgayKhoiChieu = new DateTimePicker();
            lblDoTuoi = new Label();
            cboDoTuoi = new ComboBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            dgvPhim = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Controls.Add(txtMa);
            grpThongTin.Controls.Add(lblTen);
            grpThongTin.Controls.Add(txtTen);
            grpThongTin.Controls.Add(lblTheLoai);
            grpThongTin.Controls.Add(cboTheLoai);
            grpThongTin.Controls.Add(lblDaoDien);
            grpThongTin.Controls.Add(txtDaoDien);
            grpThongTin.Controls.Add(lblThoiLuong);
            grpThongTin.Controls.Add(numThoiLuong);
            grpThongTin.Controls.Add(lblNgay);
            grpThongTin.Controls.Add(dtpNgayKhoiChieu);
            grpThongTin.Controls.Add(lblDoTuoi);
            grpThongTin.Controls.Add(cboDoTuoi);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtMoTa);
            grpThongTin.Location = new Point(12, 12);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(960, 200);
            grpThongTin.Text = "Thông tin phim";
            //
            // lblMa
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 33);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã phim";
            //
            // txtMa
            //
            txtMa.Location = new Point(110, 30);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(200, 27);
            //
            // lblTen
            //
            lblTen.AutoSize = true;
            lblTen.Location = new Point(330, 33);
            lblTen.Name = "lblTen";
            lblTen.Text = "Tên phim";
            //
            // txtTen
            //
            txtTen.Location = new Point(420, 30);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(200, 27);
            txtTen.TabIndex = 0;
            //
            // lblTheLoai
            //
            lblTheLoai.AutoSize = true;
            lblTheLoai.Location = new Point(640, 33);
            lblTheLoai.Name = "lblTheLoai";
            lblTheLoai.Text = "Thể loại";
            //
            // cboTheLoai
            //
            cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheLoai.Location = new Point(730, 30);
            cboTheLoai.Name = "cboTheLoai";
            cboTheLoai.Size = new Size(210, 28);
            cboTheLoai.TabIndex = 1;
            //
            // lblDaoDien
            //
            lblDaoDien.AutoSize = true;
            lblDaoDien.Location = new Point(15, 73);
            lblDaoDien.Name = "lblDaoDien";
            lblDaoDien.Text = "Đạo diễn";
            //
            // txtDaoDien
            //
            txtDaoDien.Location = new Point(110, 70);
            txtDaoDien.Name = "txtDaoDien";
            txtDaoDien.Size = new Size(200, 27);
            txtDaoDien.TabIndex = 2;
            //
            // lblThoiLuong
            //
            lblThoiLuong.AutoSize = true;
            lblThoiLuong.Location = new Point(330, 73);
            lblThoiLuong.Name = "lblThoiLuong";
            lblThoiLuong.Text = "Thời lượng";
            //
            // numThoiLuong
            //
            numThoiLuong.Location = new Point(420, 70);
            numThoiLuong.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            numThoiLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThoiLuong.Name = "numThoiLuong";
            numThoiLuong.Size = new Size(200, 27);
            numThoiLuong.TabIndex = 3;
            numThoiLuong.Value = new decimal(new int[] { 90, 0, 0, 0 });
            //
            // lblNgay
            //
            lblNgay.AutoSize = true;
            lblNgay.Location = new Point(640, 73);
            lblNgay.Name = "lblNgay";
            lblNgay.Text = "Khởi chiếu";
            //
            // dtpNgayKhoiChieu
            //
            dtpNgayKhoiChieu.CustomFormat = "dd/MM/yyyy";
            dtpNgayKhoiChieu.Format = DateTimePickerFormat.Custom;
            dtpNgayKhoiChieu.Location = new Point(730, 70);
            dtpNgayKhoiChieu.Name = "dtpNgayKhoiChieu";
            dtpNgayKhoiChieu.Size = new Size(210, 27);
            dtpNgayKhoiChieu.TabIndex = 4;
            //
            // lblDoTuoi
            //
            lblDoTuoi.AutoSize = true;
            lblDoTuoi.Location = new Point(15, 113);
            lblDoTuoi.Name = "lblDoTuoi";
            lblDoTuoi.Text = "Độ tuổi";
            //
            // cboDoTuoi
            //
            cboDoTuoi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDoTuoi.Location = new Point(110, 110);
            cboDoTuoi.Name = "cboDoTuoi";
            cboDoTuoi.Size = new Size(200, 28);
            cboDoTuoi.TabIndex = 5;
            //
            // lblTrangThai
            //
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(330, 113);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Trạng thái";
            //
            // cboTrangThai
            //
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(420, 110);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(200, 28);
            cboTrangThai.TabIndex = 6;
            //
            // lblMoTa
            //
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(15, 153);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "Mô tả";
            //
            // txtMoTa
            //
            txtMoTa.Location = new Point(110, 150);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(830, 27);
            txtMoTa.TabIndex = 7;
            //
            // btnThem
            //
            btnThem.Location = new Point(12, 225);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(108, 225);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(204, 225);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(300, 225);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(90, 32);
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(600, 228);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm theo tên phim...";
            txtTimKiem.Size = new Size(270, 27);
            //
            // btnTim
            //
            btnTim.Location = new Point(876, 225);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(96, 32);
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // dgvPhim
            //
            dgvPhim.AllowUserToAddRows = false;
            dgvPhim.AllowUserToDeleteRows = false;
            dgvPhim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhim.BackgroundColor = SystemColors.Window;
            dgvPhim.Location = new Point(12, 270);
            dgvPhim.MultiSelect = false;
            dgvPhim.Name = "dgvPhim";
            dgvPhim.ReadOnly = true;
            dgvPhim.RowHeadersWidth = 30;
            dgvPhim.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhim.Size = new Size(960, 320);
            dgvPhim.CellClick += dgvPhim_CellClick;
            //
            // FrmPhim
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 602);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(dgvPhim);
            Name = "FrmPhim";
            Text = "Quản lý phim";
            Load += FrmPhim_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numThoiLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblTheLoai;
        private ComboBox cboTheLoai;
        private Label lblDaoDien;
        private TextBox txtDaoDien;
        private Label lblThoiLuong;
        private NumericUpDown numThoiLuong;
        private Label lblNgay;
        private DateTimePicker dtpNgayKhoiChieu;
        private Label lblDoTuoi;
        private ComboBox cboDoTuoi;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView dgvPhim;
    }
}
