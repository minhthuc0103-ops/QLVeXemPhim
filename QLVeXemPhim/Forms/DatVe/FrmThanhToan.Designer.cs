namespace QLVeXemPhim.Forms.DatVe
{
    partial class FrmThanhToan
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
            lblMaHD = new Label();
            numMaHD = new NumericUpDown();
            btnTim = new Button();
            lblThongTin = new Label();
            dgvVe = new DataGridView();
            lblPhuongThuc = new Label();
            cboPhuongThuc = new ComboBox();
            btnThanhToan = new Button();
            btnHuyVe = new Button();
            ((System.ComponentModel.ISupportInitialize)numMaHD).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVe).BeginInit();
            SuspendLayout();
            //
            // lblMaHD
            //
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(15, 18);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Text = "Mã hóa đơn";
            //
            // numMaHD
            //
            numMaHD.Location = new Point(115, 15);
            numMaHD.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numMaHD.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numMaHD.Name = "numMaHD";
            numMaHD.Size = new Size(120, 27);
            numMaHD.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnTim
            //
            btnTim.Location = new Point(245, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 32);
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // lblThongTin
            //
            lblThongTin.AutoSize = true;
            lblThongTin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblThongTin.Location = new Point(15, 58);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Text = "Nhập mã hóa đơn rồi bấm Tìm";
            //
            // dgvVe
            //
            dgvVe.AllowUserToAddRows = false;
            dgvVe.AllowUserToDeleteRows = false;
            dgvVe.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVe.BackgroundColor = SystemColors.Window;
            dgvVe.Location = new Point(15, 90);
            dgvVe.MultiSelect = false;
            dgvVe.Name = "dgvVe";
            dgvVe.ReadOnly = true;
            dgvVe.RowHeadersWidth = 30;
            dgvVe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVe.Size = new Size(850, 330);
            //
            // lblPhuongThuc
            //
            lblPhuongThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblPhuongThuc.AutoSize = true;
            lblPhuongThuc.Location = new Point(15, 443);
            lblPhuongThuc.Name = "lblPhuongThuc";
            lblPhuongThuc.Text = "Phương thức";
            //
            // cboPhuongThuc
            //
            cboPhuongThuc.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.Location = new Point(115, 440);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(160, 28);
            //
            // btnThanhToan
            //
            btnThanhToan.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThanhToan.Enabled = false;
            btnThanhToan.Location = new Point(290, 436);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(120, 36);
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            //
            // btnHuyVe
            //
            btnHuyVe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnHuyVe.Location = new Point(745, 436);
            btnHuyVe.Name = "btnHuyVe";
            btnHuyVe.Size = new Size(120, 36);
            btnHuyVe.Text = "Hủy vé đã chọn";
            btnHuyVe.UseVisualStyleBackColor = true;
            btnHuyVe.Click += btnHuyVe_Click;
            //
            // FrmThanhToan
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 490);
            Controls.Add(lblMaHD);
            Controls.Add(numMaHD);
            Controls.Add(btnTim);
            Controls.Add(lblThongTin);
            Controls.Add(dgvVe);
            Controls.Add(lblPhuongThuc);
            Controls.Add(cboPhuongThuc);
            Controls.Add(btnThanhToan);
            Controls.Add(btnHuyVe);
            Name = "FrmThanhToan";
            Text = "Thanh toán";
            Load += FrmThanhToan_Load;
            ((System.ComponentModel.ISupportInitialize)numMaHD).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVe).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaHD;
        private NumericUpDown numMaHD;
        private Button btnTim;
        private Label lblThongTin;
        private DataGridView dgvVe;
        private Label lblPhuongThuc;
        private ComboBox cboPhuongThuc;
        private Button btnThanhToan;
        private Button btnHuyVe;
    }
}
