namespace VinMart.GUI.Kho
{
    partial class frmKho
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.grv = new System.Windows.Forms.GroupBox();
            this.lblMaSP = new System.Windows.Forms.Label();
            this.lblTenSP = new System.Windows.Forms.Label();
            this.lblSoLuongTonKho = new System.Windows.Forms.Label();
            this.lblSoLuongNhap = new System.Windows.Forms.Label();
            this.txtSoLuongTonKho = new System.Windows.Forms.TextBox();
            this.txtMaSp = new System.Windows.Forms.TextBox();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.txtSoLuongNhap = new System.Windows.Forms.TextBox();
            this.btnCapNhatKho = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.grpDanhSachKho = new System.Windows.Forms.GroupBox();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.btnTim = new System.Windows.Forms.Button();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.drvTonKho = new System.Windows.Forms.DataGridView();
            this.grv.SuspendLayout();
            this.grpDanhSachKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvTonKho)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.Location = new System.Drawing.Point(12, 9);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(316, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Quản Lý Kho Hàng";
            this.lblTieuDe.Click += new System.EventHandler(this.lblTieuDe_Click);
            // 
            // grv
            // 
            this.grv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grv.Controls.Add(this.btnLamMoi);
            this.grv.Controls.Add(this.btnCapNhatKho);
            this.grv.Controls.Add(this.txtSoLuongNhap);
            this.grv.Controls.Add(this.txtTenSP);
            this.grv.Controls.Add(this.txtMaSp);
            this.grv.Controls.Add(this.txtSoLuongTonKho);
            this.grv.Controls.Add(this.lblSoLuongNhap);
            this.grv.Controls.Add(this.lblSoLuongTonKho);
            this.grv.Controls.Add(this.lblTenSP);
            this.grv.Controls.Add(this.lblMaSP);
            this.grv.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.grv.Location = new System.Drawing.Point(12, 69);
            this.grv.Name = "grv";
            this.grv.Size = new System.Drawing.Size(940, 309);
            this.grv.TabIndex = 1;
            this.grv.TabStop = false;
            this.grv.Text = "Thông Tin Kho Hàng";
            // 
            // lblMaSP
            // 
            this.lblMaSP.AutoSize = true;
            this.lblMaSP.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaSP.Location = new System.Drawing.Point(15, 44);
            this.lblMaSP.Name = "lblMaSP";
            this.lblMaSP.Size = new System.Drawing.Size(154, 31);
            this.lblMaSP.TabIndex = 0;
            this.lblMaSP.Text = "Mã Sản Phẩm";
            this.lblMaSP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaSP.Click += new System.EventHandler(this.lblMaSP_Click);
            // 
            // lblTenSP
            // 
            this.lblTenSP.AutoSize = true;
            this.lblTenSP.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenSP.Location = new System.Drawing.Point(498, 44);
            this.lblTenSP.Name = "lblTenSP";
            this.lblTenSP.Size = new System.Drawing.Size(156, 31);
            this.lblTenSP.TabIndex = 1;
            this.lblTenSP.Text = "Tên Sản Phẩm";
            this.lblTenSP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTenSP.Click += new System.EventHandler(this.lblTenSP_Click);
            // 
            // lblSoLuongTonKho
            // 
            this.lblSoLuongTonKho.AutoSize = true;
            this.lblSoLuongTonKho.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongTonKho.Location = new System.Drawing.Point(15, 147);
            this.lblSoLuongTonKho.Name = "lblSoLuongTonKho";
            this.lblSoLuongTonKho.Size = new System.Drawing.Size(200, 31);
            this.lblSoLuongTonKho.TabIndex = 2;
            this.lblSoLuongTonKho.Text = "Số Lượng Tồn Kho";
            this.lblSoLuongTonKho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSoLuongNhap
            // 
            this.lblSoLuongNhap.AutoSize = true;
            this.lblSoLuongNhap.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuongNhap.Location = new System.Drawing.Point(501, 147);
            this.lblSoLuongNhap.Name = "lblSoLuongNhap";
            this.lblSoLuongNhap.Size = new System.Drawing.Size(236, 31);
            this.lblSoLuongNhap.TabIndex = 3;
            this.lblSoLuongNhap.Text = "Số Lượng Nhập Thêm";
            this.lblSoLuongNhap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSoLuongTonKho
            // 
            this.txtSoLuongTonKho.BackColor = System.Drawing.Color.White;
            this.txtSoLuongTonKho.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoLuongTonKho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.txtSoLuongTonKho.Location = new System.Drawing.Point(21, 181);
            this.txtSoLuongTonKho.Name = "txtSoLuongTonKho";
            this.txtSoLuongTonKho.ReadOnly = true;
            this.txtSoLuongTonKho.Size = new System.Drawing.Size(340, 34);
            this.txtSoLuongTonKho.TabIndex = 4;
            this.txtSoLuongTonKho.Text = "Số Lượng hiện tại";
            this.txtSoLuongTonKho.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtMaSp
            // 
            this.txtMaSp.BackColor = System.Drawing.Color.White;
            this.txtMaSp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaSp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.txtMaSp.Location = new System.Drawing.Point(21, 81);
            this.txtMaSp.Name = "txtMaSp";
            this.txtMaSp.Size = new System.Drawing.Size(340, 34);
            this.txtMaSp.TabIndex = 5;
            this.txtMaSp.Text = "Nhập Mã sản phẩm";
            // 
            // txtTenSP
            // 
            this.txtTenSP.BackColor = System.Drawing.Color.White;
            this.txtTenSP.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenSP.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.txtTenSP.Location = new System.Drawing.Point(504, 81);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.Size = new System.Drawing.Size(340, 34);
            this.txtTenSP.TabIndex = 6;
            this.txtTenSP.Text = "Nhập tên sản phẩm";
            // 
            // txtSoLuongNhap
            // 
            this.txtSoLuongNhap.BackColor = System.Drawing.Color.White;
            this.txtSoLuongNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoLuongNhap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.txtSoLuongNhap.Location = new System.Drawing.Point(507, 181);
            this.txtSoLuongNhap.Name = "txtSoLuongNhap";
            this.txtSoLuongNhap.Size = new System.Drawing.Size(340, 34);
            this.txtSoLuongNhap.TabIndex = 7;
            this.txtSoLuongNhap.Text = "Nhập Số Lượng";
            // 
            // btnCapNhatKho
            // 
            this.btnCapNhatKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhatKho.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.btnCapNhatKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhatKho.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCapNhatKho.Location = new System.Drawing.Point(544, 250);
            this.btnCapNhatKho.Name = "btnCapNhatKho";
            this.btnCapNhatKho.Size = new System.Drawing.Size(150, 40);
            this.btnCapNhatKho.TabIndex = 8;
            this.btnCapNhatKho.Text = "Cập Nhật";
            this.btnCapNhatKho.UseVisualStyleBackColor = true;
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.Location = new System.Drawing.Point(755, 250);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(150, 40);
            this.btnLamMoi.TabIndex = 9;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // grpDanhSachKho
            // 
            this.grpDanhSachKho.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpDanhSachKho.Controls.Add(this.drvTonKho);
            this.grpDanhSachKho.Controls.Add(this.txtTimKiem);
            this.grpDanhSachKho.Controls.Add(this.btnTim);
            this.grpDanhSachKho.Controls.Add(this.lblTimKiem);
            this.grpDanhSachKho.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpDanhSachKho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.grpDanhSachKho.Location = new System.Drawing.Point(12, 384);
            this.grpDanhSachKho.Name = "grpDanhSachKho";
            this.grpDanhSachKho.Size = new System.Drawing.Size(940, 261);
            this.grpDanhSachKho.TabIndex = 2;
            this.grpDanhSachKho.TabStop = false;
            this.grpDanhSachKho.Text = "Danh Sách Sản Phẩm";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTimKiem.Location = new System.Drawing.Point(16, 33);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(107, 28);
            this.lblTimKiem.TabIndex = 0;
            this.lblTimKiem.Text = "Tìm Kiếm:";
            this.lblTimKiem.Click += new System.EventHandler(this.lblTimKiem_Click);
            // 
            // btnTim
            // 
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Location = new System.Drawing.Point(433, 31);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(95, 35);
            this.btnTim.TabIndex = 1;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BackColor = System.Drawing.Color.White;
            this.txtTimKiem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.txtTimKiem.Location = new System.Drawing.Point(127, 30);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(300, 34);
            this.txtTimKiem.TabIndex = 2;
            this.txtTimKiem.Text = "Nhập ...";
            // 
            // drvTonKho
            // 
            this.drvTonKho.AllowUserToAddRows = false;
            this.drvTonKho.AllowUserToDeleteRows = false;
            this.drvTonKho.AllowUserToResizeColumns = false;
            this.drvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.drvTonKho.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.drvTonKho.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.drvTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.drvTonKho.DefaultCellStyle = dataGridViewCellStyle2;
            this.drvTonKho.EnableHeadersVisualStyles = false;
            this.drvTonKho.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.drvTonKho.Location = new System.Drawing.Point(21, 70);
            this.drvTonKho.MultiSelect = false;
            this.drvTonKho.Name = "drvTonKho";
            this.drvTonKho.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.drvTonKho.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.drvTonKho.RowHeadersVisible = false;
            this.drvTonKho.RowHeadersWidth = 51;
            this.drvTonKho.RowTemplate.Height = 24;
            this.drvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.drvTonKho.Size = new System.Drawing.Size(897, 184);
            this.drvTonKho.TabIndex = 3;
            // 
            // frmKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.grpDanhSachKho);
            this.Controls.Add(this.grv);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Kho Hàng";
            this.grv.ResumeLayout(false);
            this.grv.PerformLayout();
            this.grpDanhSachKho.ResumeLayout(false);
            this.grpDanhSachKho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.drvTonKho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox grv;
        private System.Windows.Forms.Label lblSoLuongNhap;
        private System.Windows.Forms.Label lblSoLuongTonKho;
        private System.Windows.Forms.Label lblTenSP;
        private System.Windows.Forms.Label lblMaSP;
        private System.Windows.Forms.TextBox txtSoLuongNhap;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.TextBox txtMaSp;
        private System.Windows.Forms.TextBox txtSoLuongTonKho;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnCapNhatKho;
        private System.Windows.Forms.GroupBox grpDanhSachKho;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView drvTonKho;
    }
}