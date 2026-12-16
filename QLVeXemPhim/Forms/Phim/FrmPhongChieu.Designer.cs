namespace QLVeXemPhim.Forms.Phim
{
    partial class FrmPhongChieu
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
            lblMa = new Label();
            txtMa = new TextBox();
            lblTen = new Label();
            txtTen = new TextBox();
            lblLoaiPhong = new Label();
            cboLoaiPhong = new ComboBox();
            lblSoHang = new Label();
            numSoHang = new NumericUpDown();
            lblSoCot = new Label();
            numSoCot = new NumericUpDown();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvPhong = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numSoHang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoCot).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            SuspendLayout();
            //
            // lblMa
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 18);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã phòng";
            //
            // txtMa
            //
            txtMa.Location = new Point(105, 15);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(150, 27);
            //
            // lblTen
            //
            lblTen.AutoSize = true;
            lblTen.Location = new Point(275, 18);
            lblTen.Name = "lblTen";
            lblTen.Text = "Tên phòng";
            //
            // txtTen
            //
            txtTen.Location = new Point(365, 15);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(180, 27);
            //
            // lblLoaiPhong
            //
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Location = new Point(565, 18);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Text = "Loại phòng";
            //
            // cboLoaiPhong
            //
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.Location = new Point(660, 15);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(120, 28);
            //
            // lblSoHang
            //
            lblSoHang.AutoSize = true;
            lblSoHang.Location = new Point(15, 58);
            lblSoHang.Name = "lblSoHang";
            lblSoHang.Text = "Số hàng";
            //
            // numSoHang
            //
            numSoHang.Location = new Point(105, 55);
            numSoHang.Maximum = new decimal(new int[] { 26, 0, 0, 0 });
            numSoHang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoHang.Name = "numSoHang";
            numSoHang.Size = new Size(150, 27);
            numSoHang.Value = new decimal(new int[] { 6, 0, 0, 0 });
            //
            // lblSoCot
            //
            lblSoCot.AutoSize = true;
            lblSoCot.Location = new Point(275, 58);
            lblSoCot.Name = "lblSoCot";
            lblSoCot.Text = "Số ghế/hàng";
            //
            // numSoCot
            //
            numSoCot.Location = new Point(365, 55);
            numSoCot.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numSoCot.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoCot.Name = "numSoCot";
            numSoCot.Size = new Size(180, 27);
            numSoCot.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnThem
            //
            btnThem.Location = new Point(15, 95);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 32);
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(111, 95);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(207, 95);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // dgvPhong
            //
            dgvPhong.AllowUserToAddRows = false;
            dgvPhong.AllowUserToDeleteRows = false;
            dgvPhong.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPhong.BackgroundColor = SystemColors.Window;
            dgvPhong.Location = new Point(15, 140);
            dgvPhong.Name = "dgvPhong";
            dgvPhong.ReadOnly = true;
            dgvPhong.RowHeadersWidth = 30;
            dgvPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhong.Size = new Size(765, 300);
            dgvPhong.CellClick += dgvPhong_CellClick;
            //
            // FrmPhongChieu
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 455);
            Controls.Add(lblMa);
            Controls.Add(txtMa);
            Controls.Add(lblTen);
            Controls.Add(txtTen);
            Controls.Add(lblLoaiPhong);
            Controls.Add(cboLoaiPhong);
            Controls.Add(lblSoHang);
            Controls.Add(numSoHang);
            Controls.Add(lblSoCot);
            Controls.Add(numSoCot);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dgvPhong);
            Name = "FrmPhongChieu";
            Text = "Phòng chiếu";
            Load += FrmPhongChieu_Load;
            ((System.ComponentModel.ISupportInitialize)numSoHang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoCot).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblLoaiPhong;
        private ComboBox cboLoaiPhong;
        private Label lblSoHang;
        private NumericUpDown numSoHang;
        private Label lblSoCot;
        private NumericUpDown numSoCot;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvPhong;
    }
}
