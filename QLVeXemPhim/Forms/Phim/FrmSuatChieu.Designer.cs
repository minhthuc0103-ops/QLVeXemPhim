namespace QLVeXemPhim.Forms.Phim
{
    partial class FrmSuatChieu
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
            lblLoc = new Label();
            dtpLoc = new DateTimePicker();
            btnXem = new Button();
            grpThongTin = new GroupBox();
            lblMa = new Label();
            txtMa = new TextBox();
            lblPhim = new Label();
            cboPhim = new ComboBox();
            lblPhong = new Label();
            cboPhong = new ComboBox();
            lblNgay = new Label();
            dtpNgay = new DateTimePicker();
            lblGio = new Label();
            dtpGio = new DateTimePicker();
            lblGia = new Label();
            numGia = new NumericUpDown();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvSuat = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSuat).BeginInit();
            SuspendLayout();
            //
            // lblLoc
            //
            lblLoc.AutoSize = true;
            lblLoc.Location = new Point(15, 18);
            lblLoc.Name = "lblLoc";
            lblLoc.Text = "Xem suất chiếu ngày";
            //
            // dtpLoc
            //
            dtpLoc.CustomFormat = "dd/MM/yyyy";
            dtpLoc.Format = DateTimePickerFormat.Custom;
            dtpLoc.Location = new Point(170, 15);
            dtpLoc.Name = "dtpLoc";
            dtpLoc.Size = new Size(150, 27);
            //
            // btnXem
            //
            btnXem.Location = new Point(330, 12);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(90, 32);
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            //
            // grpThongTin
            //
            grpThongTin.Controls.Add(lblMa);
            grpThongTin.Controls.Add(txtMa);
            grpThongTin.Controls.Add(lblPhim);
            grpThongTin.Controls.Add(cboPhim);
            grpThongTin.Controls.Add(lblPhong);
            grpThongTin.Controls.Add(cboPhong);
            grpThongTin.Controls.Add(lblNgay);
            grpThongTin.Controls.Add(dtpNgay);
            grpThongTin.Controls.Add(lblGio);
            grpThongTin.Controls.Add(dtpGio);
            grpThongTin.Controls.Add(lblGia);
            grpThongTin.Controls.Add(numGia);
            grpThongTin.Location = new Point(15, 55);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(950, 115);
            grpThongTin.Text = "Thông tin suất chiếu";
            //
            // lblMa
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 33);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã suất";
            //
            // txtMa
            //
            txtMa.Location = new Point(90, 30);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(200, 27);
            //
            // lblPhim
            //
            lblPhim.AutoSize = true;
            lblPhim.Location = new Point(310, 33);
            lblPhim.Name = "lblPhim";
            lblPhim.Text = "Phim";
            //
            // cboPhim
            //
            cboPhim.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhim.Location = new Point(380, 30);
            cboPhim.Name = "cboPhim";
            cboPhim.Size = new Size(230, 28);
            //
            // lblPhong
            //
            lblPhong.AutoSize = true;
            lblPhong.Location = new Point(630, 33);
            lblPhong.Name = "lblPhong";
            lblPhong.Text = "Phòng";
            //
            // cboPhong
            //
            cboPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhong.Location = new Point(700, 30);
            cboPhong.Name = "cboPhong";
            cboPhong.Size = new Size(230, 28);
            //
            // lblNgay
            //
            lblNgay.AutoSize = true;
            lblNgay.Location = new Point(15, 73);
            lblNgay.Name = "lblNgay";
            lblNgay.Text = "Ngày";
            //
            // dtpNgay
            //
            dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(90, 70);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(200, 27);
            //
            // lblGio
            //
            lblGio.AutoSize = true;
            lblGio.Location = new Point(310, 73);
            lblGio.Name = "lblGio";
            lblGio.Text = "Giờ";
            //
            // dtpGio
            //
            dtpGio.CustomFormat = "HH:mm";
            dtpGio.Format = DateTimePickerFormat.Custom;
            dtpGio.Location = new Point(380, 70);
            dtpGio.Name = "dtpGio";
            dtpGio.ShowUpDown = true;
            dtpGio.Size = new Size(230, 27);
            //
            // lblGia
            //
            lblGia.AutoSize = true;
            lblGia.Location = new Point(630, 73);
            lblGia.Name = "lblGia";
            lblGia.Text = "Giá vé";
            //
            // numGia
            //
            numGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            numGia.Location = new Point(700, 70);
            numGia.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numGia.Name = "numGia";
            numGia.Size = new Size(230, 27);
            numGia.ThousandsSeparator = true;
            numGia.Value = new decimal(new int[] { 75000, 0, 0, 0 });
            //
            // btnThem
            //
            btnThem.Location = new Point(15, 180);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(111, 180);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(207, 180);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // dgvSuat
            //
            dgvSuat.AllowUserToAddRows = false;
            dgvSuat.AllowUserToDeleteRows = false;
            dgvSuat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSuat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuat.BackgroundColor = SystemColors.Window;
            dgvSuat.Location = new Point(15, 225);
            dgvSuat.Name = "dgvSuat";
            dgvSuat.ReadOnly = true;
            dgvSuat.RowHeadersWidth = 30;
            dgvSuat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuat.Size = new Size(950, 360);
            dgvSuat.CellClick += dgvSuat_CellClick;
            //
            // FrmSuatChieu
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 602);
            Controls.Add(lblLoc);
            Controls.Add(dtpLoc);
            Controls.Add(btnXem);
            Controls.Add(grpThongTin);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dgvSuat);
            Name = "FrmSuatChieu";
            Text = "Suất chiếu";
            Load += FrmSuatChieu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSuat).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoc;
        private DateTimePicker dtpLoc;
        private Button btnXem;
        private GroupBox grpThongTin;
        private Label lblMa;
        private TextBox txtMa;
        private Label lblPhim;
        private ComboBox cboPhim;
        private Label lblPhong;
        private ComboBox cboPhong;
        private Label lblNgay;
        private DateTimePicker dtpNgay;
        private Label lblGio;
        private DateTimePicker dtpGio;
        private Label lblGia;
        private NumericUpDown numGia;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvSuat;
    }
}
