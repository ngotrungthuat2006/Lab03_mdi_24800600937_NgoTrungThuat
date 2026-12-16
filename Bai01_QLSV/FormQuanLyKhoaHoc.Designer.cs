namespace Bai01_QLSV
{
    partial class FormQuanLyKhoaHoc
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblMaKhoaHoc = new Label();
            txtMaKhoaHoc = new TextBox();
            lblTenKhoaHoc = new Label();
            txtTenKhoaHoc = new TextBox();
            lblSoTinChi = new Label();
            nudSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            lblDanhSach = new Label();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMaKhoaHoc
            // 
            lblMaKhoaHoc.AutoSize = true;
            lblMaKhoaHoc.Location = new Point(20, 22);
            lblMaKhoaHoc.Name = "lblMaKhoaHoc";
            lblMaKhoaHoc.Size = new Size(79, 15);
            lblMaKhoaHoc.TabIndex = 0;
            lblMaKhoaHoc.Text = "Mã khóa học:";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Location = new Point(125, 19);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(160, 23);
            txtMaKhoaHoc.TabIndex = 1;
            // 
            // lblTenKhoaHoc
            // 
            lblTenKhoaHoc.AutoSize = true;
            lblTenKhoaHoc.Location = new Point(20, 56);
            lblTenKhoaHoc.Name = "lblTenKhoaHoc";
            lblTenKhoaHoc.Size = new Size(81, 15);
            lblTenKhoaHoc.TabIndex = 2;
            lblTenKhoaHoc.Text = "Tên khóa học:";
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTenKhoaHoc.Location = new Point(125, 53);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(310, 23);
            txtTenKhoaHoc.TabIndex = 3;
            txtTenKhoaHoc.TextChanged += txtTenKhoaHoc_TextChanged;
            // 
            // lblSoTinChi
            // 
            lblSoTinChi.AutoSize = true;
            lblSoTinChi.Location = new Point(20, 92);
            lblSoTinChi.Name = "lblSoTinChi";
            lblSoTinChi.Size = new Size(59, 15);
            lblSoTinChi.TabIndex = 4;
            lblSoTinChi.Text = "Số tín chỉ:";
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(125, 89);
            nudSoTinChi.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(75, 23);
            nudSoTinChi.TabIndex = 5;
            nudSoTinChi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.BackColor = Color.FromArgb(25, 135, 84);
            btnThemKhoaHoc.Cursor = Cursors.Hand;
            btnThemKhoaHoc.FlatAppearance.BorderSize = 0;
            btnThemKhoaHoc.FlatStyle = FlatStyle.Flat;
            btnThemKhoaHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemKhoaHoc.ForeColor = Color.White;
            btnThemKhoaHoc.Location = new Point(215, 85);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(110, 30);
            btnThemKhoaHoc.TabIndex = 6;
            btnThemKhoaHoc.Text = "+ Thêm";
            btnThemKhoaHoc.UseVisualStyleBackColor = false;
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDanhSach.Location = new Point(20, 128);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(119, 15);
            lblDanhSach.TabIndex = 7;
            lblDanhSach.Text = "Danh sách khóa học:";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstKhoaHoc.FormattingEnabled = true;
            lstKhoaHoc.Location = new Point(20, 150);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(415, 304);
            lstKhoaHoc.TabIndex = 8;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 474);
            Controls.Add(lblMaKhoaHoc);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblTenKhoaHoc);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(lblSoTinChi);
            Controls.Add(nudSoTinChi);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(lblDanhSach);
            Controls.Add(lstKhoaHoc);
            MinimumSize = new Size(380, 340);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMaKhoaHoc;
        private TextBox txtMaKhoaHoc;
        private Label lblTenKhoaHoc;
        private TextBox txtTenKhoaHoc;
        private Label lblSoTinChi;
        private NumericUpDown nudSoTinChi;
        private Button btnThemKhoaHoc;
        private Label lblDanhSach;
        private ListBox lstKhoaHoc;
    }
}
