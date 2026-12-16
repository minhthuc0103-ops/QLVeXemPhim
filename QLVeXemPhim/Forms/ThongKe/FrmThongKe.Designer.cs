namespace QLVeXemPhim.Forms.ThongKe
{
    partial class FrmThongKe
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
            lblThang = new Label();
            numThang = new NumericUpDown();
            lblNam = new Label();
            numNam = new NumericUpDown();
            btnXem = new Button();
            lblTongThang = new Label();
            lblTheoPhim = new Label();
            dgvTheoPhim = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numThang).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numNam).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoPhim).BeginInit();
            SuspendLayout();
            //
            // lblThang
            //
            lblThang.AutoSize = true;
            lblThang.Location = new Point(15, 18);
            lblThang.Name = "lblThang";
            lblThang.Text = "Tháng";
            //
            // numThang
            //
            numThang.Location = new Point(70, 15);
            numThang.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numThang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numThang.Name = "numThang";
            numThang.Size = new Size(70, 27);
            numThang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblNam
            //
            lblNam.AutoSize = true;
            lblNam.Location = new Point(160, 18);
            lblNam.Name = "lblNam";
            lblNam.Text = "Năm";
            //
            // numNam
            //
            numNam.Location = new Point(205, 15);
            numNam.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            numNam.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numNam.Name = "numNam";
            numNam.Size = new Size(90, 27);
            numNam.Value = new decimal(new int[] { 2026, 0, 0, 0 });
            //
            // btnXem
            //
            btnXem.Location = new Point(310, 12);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(90, 32);
            btnXem.Text = "Xem";
            btnXem.UseVisualStyleBackColor = true;
            btnXem.Click += btnXem_Click;
            //
            // lblTongThang
            //
            lblTongThang.AutoSize = true;
            lblTongThang.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTongThang.ForeColor = Color.Firebrick;
            lblTongThang.Location = new Point(15, 60);
            lblTongThang.Name = "lblTongThang";
            lblTongThang.Text = "Doanh thu tháng:";
            //
            // lblTheoPhim
            //
            lblTheoPhim.AutoSize = true;
            lblTheoPhim.Location = new Point(15, 105);
            lblTheoPhim.Name = "lblTheoPhim";
            lblTheoPhim.Text = "Doanh thu theo phim (view v_DoanhThuTheoPhim)";
            //
            // dgvTheoPhim
            //
            dgvTheoPhim.AllowUserToAddRows = false;
            dgvTheoPhim.AllowUserToDeleteRows = false;
            dgvTheoPhim.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTheoPhim.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheoPhim.BackgroundColor = SystemColors.Window;
            dgvTheoPhim.Location = new Point(15, 130);
            dgvTheoPhim.Name = "dgvTheoPhim";
            dgvTheoPhim.ReadOnly = true;
            dgvTheoPhim.RowHeadersWidth = 30;
            dgvTheoPhim.Size = new Size(770, 310);
            //
            // FrmThongKe
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 455);
            Controls.Add(lblThang);
            Controls.Add(numThang);
            Controls.Add(lblNam);
            Controls.Add(numNam);
            Controls.Add(btnXem);
            Controls.Add(lblTongThang);
            Controls.Add(lblTheoPhim);
            Controls.Add(dgvTheoPhim);
            Name = "FrmThongKe";
            Text = "Thống kê doanh thu";
            Load += FrmThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)numThang).EndInit();
            ((System.ComponentModel.ISupportInitialize)numNam).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTheoPhim).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblThang;
        private NumericUpDown numThang;
        private Label lblNam;
        private NumericUpDown numNam;
        private Button btnXem;
        private Label lblTongThang;
        private Label lblTheoPhim;
        private DataGridView dgvTheoPhim;
    }
}
