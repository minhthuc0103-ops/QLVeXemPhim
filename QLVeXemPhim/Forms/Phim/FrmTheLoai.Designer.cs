namespace QLVeXemPhim.Forms.Phim
{
    partial class FrmTheLoai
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
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            dgvTheLoai = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).BeginInit();
            SuspendLayout();
            //
            // lblMa
            //
            lblMa.AutoSize = true;
            lblMa.Location = new Point(15, 18);
            lblMa.Name = "lblMa";
            lblMa.Text = "Mã";
            //
            // txtMa
            //
            txtMa.Location = new Point(60, 15);
            txtMa.Name = "txtMa";
            txtMa.ReadOnly = true;
            txtMa.Size = new Size(70, 27);
            //
            // lblTen
            //
            lblTen.AutoSize = true;
            lblTen.Location = new Point(145, 18);
            lblTen.Name = "lblTen";
            lblTen.Text = "Tên thể loại";
            //
            // txtTen
            //
            txtTen.Location = new Point(235, 15);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(250, 27);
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
            // btnSua
            //
            btnSua.Location = new Point(111, 55);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(90, 32);
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(207, 55);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(90, 32);
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // dgvTheLoai
            //
            dgvTheLoai.AllowUserToAddRows = false;
            dgvTheLoai.AllowUserToDeleteRows = false;
            dgvTheLoai.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTheLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTheLoai.BackgroundColor = SystemColors.Window;
            dgvTheLoai.Location = new Point(15, 100);
            dgvTheLoai.Name = "dgvTheLoai";
            dgvTheLoai.ReadOnly = true;
            dgvTheLoai.RowHeadersWidth = 30;
            dgvTheLoai.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTheLoai.Size = new Size(570, 340);
            dgvTheLoai.CellClick += dgvTheLoai_CellClick;
            //
            // FrmTheLoai
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 455);
            Controls.Add(lblMa);
            Controls.Add(txtMa);
            Controls.Add(lblTen);
            Controls.Add(txtTen);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(btnXoa);
            Controls.Add(dgvTheLoai);
            Name = "FrmTheLoai";
            Text = "Thể loại phim";
            Load += FrmTheLoai_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTheLoai).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMa;
        private TextBox txtMa;
        private Label lblTen;
        private TextBox txtTen;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvTheLoai;
    }
}
