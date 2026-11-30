namespace VinMart.GUI.BanHang
{
    partial class frmBanHang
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.btnThemGio = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.lblTongTien = new System.Windows.Forms.Label();
            this.btnXoaGio = new System.Windows.Forms.Button();
            this.cboPhuongThucTT = new System.Windows.Forms.ComboBox();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlDuongKe = new System.Windows.Forms.Panel();
            this.grbSanPham = new System.Windows.Forms.GroupBox();
            this.nudSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSoLuong = new System.Windows.Forms.Label();
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.grbGioHang = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.blPhuongThucTT = new System.Windows.Forms.Label();
            this.tlpBanHang = new System.Windows.Forms.TableLayoutPanel();
            this.grbKhachHang = new System.Windows.Forms.GroupBox();
            this.lblDiaChiKH = new System.Windows.Forms.Label();
            this.lblSDTKH = new System.Windows.Forms.Label();
            this.lblHoTenKH = new System.Windows.Forms.Label();
            this.chkKhachLe = new System.Windows.Forms.CheckBox();
            this.btnThemKhachHang = new System.Windows.Forms.Button();
            this.btnTimKhachHang = new System.Windows.Forms.Button();
            this.txtTimSDT = new System.Windows.Forms.TextBox();
            this.cboKhachHang = new System.Windows.Forms.ComboBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.pnlThemKhachHang = new System.Windows.Forms.Panel();
            this.btnHuyThemKH = new System.Windows.Forms.Button();
            this.btnLuuKhachHang = new System.Windows.Forms.Button();
            this.txtDiaChiKH = new System.Windows.Forms.TextBox();
            this.txtSDTKH = new System.Windows.Forms.TextBox();
            this.txtHoTenKH = new System.Windows.Forms.TextBox();
            this.lblNhapDiaChi = new System.Windows.Forms.Label();
            this.lblNhapSDT = new System.Windows.Forms.Label();
            this.lblNhapHoTen = new System.Windows.Forms.Label();
            this.lblTieuDeTKH = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.grbSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).BeginInit();
            this.grbGioHang.SuspendLayout();
            this.tlpBanHang.SuspendLayout();
            this.grbKhachHang.SuspendLayout();
            this.pnlThemKhachHang.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTimKiem.Location = new System.Drawing.Point(100, 28);
            this.txtTimKiem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(220, 27);
            this.txtTimKiem.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTimKiem.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(330, 26);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(135, 32);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Location = new System.Drawing.Point(15, 70);
            this.dgvSanPham.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(450, 220);
            this.dgvSanPham.TabIndex = 6;
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(242)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.DarkGreen;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(242)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.DarkGreen;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvGioHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvGioHang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DarkGreen;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(235)))), ((int)(((byte)(211)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvGioHang.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvGioHang.EnableHeadersVisualStyles = false;
            this.dgvGioHang.Location = new System.Drawing.Point(15, 70);
            this.dgvGioHang.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.RowHeadersWidth = 51;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(450, 165);
            this.dgvGioHang.TabIndex = 7;
            // 
            // btnThemGio
            // 
            this.btnThemGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThemGio.BackColor = System.Drawing.Color.ForestGreen;
            this.btnThemGio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemGio.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemGio.ForeColor = System.Drawing.Color.White;
            this.btnThemGio.Location = new System.Drawing.Point(275, 301);
            this.btnThemGio.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnThemGio.Name = "btnThemGio";
            this.btnThemGio.Size = new System.Drawing.Size(190, 35);
            this.btnThemGio.TabIndex = 8;
            this.btnThemGio.Text = "Thêm vào giỏ hàng";
            this.btnThemGio.UseVisualStyleBackColor = false;
            this.btnThemGio.Click += new System.EventHandler(this.btnThemGio_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThanhToan.BackColor = System.Drawing.Color.ForestGreen;
            this.btnThanhToan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkGreen;
            this.btnThanhToan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.SeaGreen;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(15, 315);
            this.btnThanhToan.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(295, 32);
            this.btnThanhToan.TabIndex = 9;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // lblTongTien
            // 
            this.lblTongTien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTongTien.AutoSize = true;
            this.lblTongTien.BackColor = System.Drawing.Color.Transparent;
            this.lblTongTien.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTongTien.ForeColor = System.Drawing.Color.Crimson;
            this.lblTongTien.Location = new System.Drawing.Point(15, 240);
            this.lblTongTien.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTongTien.Name = "lblTongTien";
            this.lblTongTien.Size = new System.Drawing.Size(157, 30);
            this.lblTongTien.TabIndex = 10;
            this.lblTongTien.Text = "Tổng tiền: 0 đ";
            this.lblTongTien.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnXoaGio
            // 
            this.btnXoaGio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnXoaGio.BackColor = System.Drawing.Color.Crimson;
            this.btnXoaGio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaGio.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnXoaGio.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btnXoaGio.FlatAppearance.MouseOverBackColor = System.Drawing.Color.DarkRed;
            this.btnXoaGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaGio.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnXoaGio.ForeColor = System.Drawing.Color.White;
            this.btnXoaGio.Location = new System.Drawing.Point(315, 26);
            this.btnXoaGio.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnXoaGio.Name = "btnXoaGio";
            this.btnXoaGio.Size = new System.Drawing.Size(150, 32);
            this.btnXoaGio.TabIndex = 11;
            this.btnXoaGio.Text = "Xóa khỏi giỏ";
            this.btnXoaGio.UseVisualStyleBackColor = false;
            this.btnXoaGio.Click += new System.EventHandler(this.btnXoaGio_Click);
            // 
            // cboPhuongThucTT
            // 
            this.cboPhuongThucTT.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboPhuongThucTT.BackColor = System.Drawing.Color.White;
            this.cboPhuongThucTT.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPhuongThucTT.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboPhuongThucTT.ForeColor = System.Drawing.Color.Black;
            this.cboPhuongThucTT.FormattingEnabled = true;
            this.cboPhuongThucTT.Location = new System.Drawing.Point(225, 278);
            this.cboPhuongThucTT.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.cboPhuongThucTT.Name = "cboPhuongThucTT";
            this.cboPhuongThucTT.Size = new System.Drawing.Size(240, 23);
            this.cboPhuongThucTT.TabIndex = 12;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTieuDe.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Assertive;
            this.lblTieuDe.Location = new System.Drawing.Point(20, 15);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(435, 37);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "VINMART - QUẢN LÝ BÁN HÀNG";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDuongKe
            // 
            this.pnlDuongKe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDuongKe.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlDuongKe.ForeColor = System.Drawing.Color.ForestGreen;
            this.pnlDuongKe.Location = new System.Drawing.Point(20, 58);
            this.pnlDuongKe.Name = "pnlDuongKe";
            this.pnlDuongKe.Size = new System.Drawing.Size(985, 2);
            this.pnlDuongKe.TabIndex = 13;
            // 
            // grbSanPham
            // 
            this.grbSanPham.BackColor = System.Drawing.Color.White;
            this.grbSanPham.Controls.Add(this.nudSoLuong);
            this.grbSanPham.Controls.Add(this.lblSoLuong);
            this.grbSanPham.Controls.Add(this.lblTimKiem);
            this.grbSanPham.Controls.Add(this.txtTimKiem);
            this.grbSanPham.Controls.Add(this.btnTimKiem);
            this.grbSanPham.Controls.Add(this.dgvSanPham);
            this.grbSanPham.Controls.Add(this.btnThemGio);
            this.grbSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbSanPham.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbSanPham.ForeColor = System.Drawing.Color.DarkGreen;
            this.grbSanPham.Location = new System.Drawing.Point(5, 136);
            this.grbSanPham.Margin = new System.Windows.Forms.Padding(5);
            this.grbSanPham.Name = "grbSanPham";
            this.grbSanPham.Size = new System.Drawing.Size(482, 349);
            this.grbSanPham.TabIndex = 14;
            this.grbSanPham.TabStop = false;
            this.grbSanPham.Text = "Danh sách sản phẩm";
            // 
            // nudSoLuong
            // 
            this.nudSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.nudSoLuong.BackColor = System.Drawing.Color.White;
            this.nudSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nudSoLuong.ForeColor = System.Drawing.Color.Black;
            this.nudSoLuong.Location = new System.Drawing.Point(100, 305);
            this.nudSoLuong.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudSoLuong.Name = "nudSoLuong";
            this.nudSoLuong.Size = new System.Drawing.Size(105, 27);
            this.nudSoLuong.TabIndex = 9;
            this.nudSoLuong.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblSoLuong
            // 
            this.lblSoLuong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSoLuong.AutoSize = true;
            this.lblSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSoLuong.ForeColor = System.Drawing.Color.Black;
            this.lblSoLuong.Location = new System.Drawing.Point(15, 310);
            this.lblSoLuong.Name = "lblSoLuong";
            this.lblSoLuong.Size = new System.Drawing.Size(66, 19);
            this.lblSoLuong.TabIndex = 8;
            this.lblSoLuong.Text = "Số lượng:";
            // 
            // lblTimKiem
            // 
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimKiem.ForeColor = System.Drawing.Color.Black;
            this.lblTimKiem.Location = new System.Drawing.Point(15, 34);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Size = new System.Drawing.Size(67, 19);
            this.lblTimKiem.TabIndex = 7;
            this.lblTimKiem.Text = "Tìm kiếm:";
            // 
            // grbGioHang
            // 
            this.grbGioHang.BackColor = System.Drawing.Color.White;
            this.grbGioHang.Controls.Add(this.btnLamMoi);
            this.grbGioHang.Controls.Add(this.blPhuongThucTT);
            this.grbGioHang.Controls.Add(this.dgvGioHang);
            this.grbGioHang.Controls.Add(this.lblTongTien);
            this.grbGioHang.Controls.Add(this.cboPhuongThucTT);
            this.grbGioHang.Controls.Add(this.btnThanhToan);
            this.grbGioHang.Controls.Add(this.btnXoaGio);
            this.grbGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbGioHang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbGioHang.ForeColor = System.Drawing.Color.DarkGreen;
            this.grbGioHang.Location = new System.Drawing.Point(497, 136);
            this.grbGioHang.Margin = new System.Windows.Forms.Padding(5);
            this.grbGioHang.Name = "grbGioHang";
            this.grbGioHang.Size = new System.Drawing.Size(483, 349);
            this.grbGioHang.TabIndex = 15;
            this.grbGioHang.TabStop = false;
            this.grbGioHang.Text = "Giỏ hàng";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLamMoi.BackColor = System.Drawing.Color.SlateGray;
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.ForeColor = System.Drawing.Color.White;
            this.btnLamMoi.Location = new System.Drawing.Point(320, 315);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(145, 32);
            this.btnLamMoi.TabIndex = 14;
            this.btnLamMoi.Text = "Làm Mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // blPhuongThucTT
            // 
            this.blPhuongThucTT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.blPhuongThucTT.AutoSize = true;
            this.blPhuongThucTT.BackColor = System.Drawing.Color.Transparent;
            this.blPhuongThucTT.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.blPhuongThucTT.ForeColor = System.Drawing.Color.Black;
            this.blPhuongThucTT.Location = new System.Drawing.Point(15, 282);
            this.blPhuongThucTT.Name = "blPhuongThucTT";
            this.blPhuongThucTT.Size = new System.Drawing.Size(163, 19);
            this.blPhuongThucTT.TabIndex = 13;
            this.blPhuongThucTT.Text = "Phương thức thanh toán:";
            // 
            // tlpBanHang
            // 
            this.tlpBanHang.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tlpBanHang.ColumnCount = 2;
            this.tlpBanHang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBanHang.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpBanHang.Controls.Add(this.grbGioHang, 1, 1);
            this.tlpBanHang.Controls.Add(this.grbSanPham, 0, 1);
            this.tlpBanHang.Controls.Add(this.grbKhachHang, 0, 0);
            this.tlpBanHang.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tlpBanHang.Location = new System.Drawing.Point(20, 75);
            this.tlpBanHang.MinimumSize = new System.Drawing.Size(985, 490);
            this.tlpBanHang.Name = "tlpBanHang";
            this.tlpBanHang.RowCount = 2;
            this.tlpBanHang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 131F));
            this.tlpBanHang.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBanHang.Size = new System.Drawing.Size(985, 490);
            this.tlpBanHang.TabIndex = 16;
            // 
            // grbKhachHang
            // 
            this.grbKhachHang.BackColor = System.Drawing.Color.White;
            this.tlpBanHang.SetColumnSpan(this.grbKhachHang, 2);
            this.grbKhachHang.Controls.Add(this.lblDiaChiKH);
            this.grbKhachHang.Controls.Add(this.lblSDTKH);
            this.grbKhachHang.Controls.Add(this.lblHoTenKH);
            this.grbKhachHang.Controls.Add(this.chkKhachLe);
            this.grbKhachHang.Controls.Add(this.btnThemKhachHang);
            this.grbKhachHang.Controls.Add(this.btnTimKhachHang);
            this.grbKhachHang.Controls.Add(this.txtTimSDT);
            this.grbKhachHang.Controls.Add(this.cboKhachHang);
            this.grbKhachHang.Controls.Add(this.lblKhachHang);
            this.grbKhachHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grbKhachHang.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.grbKhachHang.ForeColor = System.Drawing.Color.DarkGreen;
            this.grbKhachHang.Location = new System.Drawing.Point(5, 5);
            this.grbKhachHang.Margin = new System.Windows.Forms.Padding(5);
            this.grbKhachHang.Name = "grbKhachHang";
            this.grbKhachHang.Size = new System.Drawing.Size(975, 121);
            this.grbKhachHang.TabIndex = 16;
            this.grbKhachHang.TabStop = false;
            this.grbKhachHang.Text = "Thông tin khách hàng";
            // 
            // lblDiaChiKH
            // 
            this.lblDiaChiKH.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDiaChiKH.AutoEllipsis = true;
            this.lblDiaChiKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDiaChiKH.Location = new System.Drawing.Point(580, 78);
            this.lblDiaChiKH.Name = "lblDiaChiKH";
            this.lblDiaChiKH.Size = new System.Drawing.Size(375, 25);
            this.lblDiaChiKH.TabIndex = 8;
            this.lblDiaChiKH.Text = "Địa chỉ: --";
            // 
            // lblSDTKH
            // 
            this.lblSDTKH.AutoEllipsis = true;
            this.lblSDTKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSDTKH.Location = new System.Drawing.Point(345, 78);
            this.lblSDTKH.Name = "lblSDTKH";
            this.lblSDTKH.Size = new System.Drawing.Size(225, 25);
            this.lblSDTKH.TabIndex = 7;
            this.lblSDTKH.Text = "SĐT: --";
            // 
            // lblHoTenKH
            // 
            this.lblHoTenKH.AutoEllipsis = true;
            this.lblHoTenKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblHoTenKH.Location = new System.Drawing.Point(15, 78);
            this.lblHoTenKH.Name = "lblHoTenKH";
            this.lblHoTenKH.Size = new System.Drawing.Size(320, 25);
            this.lblHoTenKH.TabIndex = 6;
            this.lblHoTenKH.Text = "Họ Tên: --";
            // 
            // chkKhachLe
            // 
            this.chkKhachLe.AutoSize = true;
            this.chkKhachLe.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.chkKhachLe.ForeColor = System.Drawing.Color.Black;
            this.chkKhachLe.Location = new System.Drawing.Point(840, 32);
            this.chkKhachLe.Name = "chkKhachLe";
            this.chkKhachLe.Size = new System.Drawing.Size(79, 21);
            this.chkKhachLe.TabIndex = 5;
            this.chkKhachLe.Text = "Khách lẻ";
            this.chkKhachLe.UseVisualStyleBackColor = true;
            this.chkKhachLe.CheckedChanged += new System.EventHandler(this.chkKhachLe_CheckedChanged);
            // 
            // btnThemKhachHang
            // 
            this.btnThemKhachHang.BackColor = System.Drawing.Color.ForestGreen;
            this.btnThemKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThemKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnThemKhachHang.Location = new System.Drawing.Point(660, 26);
            this.btnThemKhachHang.Name = "btnThemKhachHang";
            this.btnThemKhachHang.Size = new System.Drawing.Size(165, 32);
            this.btnThemKhachHang.TabIndex = 4;
            this.btnThemKhachHang.Text = "+ Thêm khách hàng";
            this.btnThemKhachHang.UseVisualStyleBackColor = false;
            this.btnThemKhachHang.Click += new System.EventHandler(this.btnThemKhachHang_Click);
            // 
            // btnTimKhachHang
            // 
            this.btnTimKhachHang.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTimKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTimKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTimKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnTimKhachHang.Location = new System.Drawing.Point(545, 26);
            this.btnTimKhachHang.Name = "btnTimKhachHang";
            this.btnTimKhachHang.Size = new System.Drawing.Size(105, 32);
            this.btnTimKhachHang.TabIndex = 3;
            this.btnTimKhachHang.Text = "Tìm Kiếm";
            this.btnTimKhachHang.UseVisualStyleBackColor = false;
            this.btnTimKhachHang.Click += new System.EventHandler(this.btnTimKhachHang_Click);
            // 
            // txtTimSDT
            // 
            this.txtTimSDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimSDT.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTimSDT.ForeColor = System.Drawing.Color.Black;
            this.txtTimSDT.Location = new System.Drawing.Point(345, 28);
            this.txtTimSDT.MaxLength = 15;
            this.txtTimSDT.Name = "txtTimSDT";
            this.txtTimSDT.Size = new System.Drawing.Size(190, 25);
            this.txtTimSDT.TabIndex = 2;
            // 
            // cboKhachHang
            // 
            this.cboKhachHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboKhachHang.ForeColor = System.Drawing.Color.Black;
            this.cboKhachHang.FormattingEnabled = true;
            this.cboKhachHang.Location = new System.Drawing.Point(115, 28);
            this.cboKhachHang.Name = "cboKhachHang";
            this.cboKhachHang.Size = new System.Drawing.Size(220, 25);
            this.cboKhachHang.TabIndex = 1;
            this.cboKhachHang.SelectedIndexChanged += new System.EventHandler(this.cboKhachHang_SelectedIndexChanged);
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblKhachHang.ForeColor = System.Drawing.Color.Black;
            this.lblKhachHang.Location = new System.Drawing.Point(15, 34);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(79, 17);
            this.lblKhachHang.TabIndex = 0;
            this.lblKhachHang.Text = "Khách hàng:";
            // 
            // pnlThemKhachHang
            // 
            this.pnlThemKhachHang.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlThemKhachHang.BackColor = System.Drawing.Color.White;
            this.pnlThemKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThemKhachHang.Controls.Add(this.btnHuyThemKH);
            this.pnlThemKhachHang.Controls.Add(this.btnLuuKhachHang);
            this.pnlThemKhachHang.Controls.Add(this.txtDiaChiKH);
            this.pnlThemKhachHang.Controls.Add(this.txtSDTKH);
            this.pnlThemKhachHang.Controls.Add(this.txtHoTenKH);
            this.pnlThemKhachHang.Controls.Add(this.lblNhapDiaChi);
            this.pnlThemKhachHang.Controls.Add(this.lblNhapSDT);
            this.pnlThemKhachHang.Controls.Add(this.lblNhapHoTen);
            this.pnlThemKhachHang.Controls.Add(this.lblTieuDeTKH);
            this.pnlThemKhachHang.Location = new System.Drawing.Point(290, 135);
            this.pnlThemKhachHang.Name = "pnlThemKhachHang";
            this.pnlThemKhachHang.Size = new System.Drawing.Size(440, 310);
            this.pnlThemKhachHang.TabIndex = 17;
            // 
            // btnHuyThemKH
            // 
            this.btnHuyThemKH.BackColor = System.Drawing.Color.SlateGray;
            this.btnHuyThemKH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuyThemKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyThemKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnHuyThemKH.ForeColor = System.Drawing.Color.White;
            this.btnHuyThemKH.Location = new System.Drawing.Point(285, 260);
            this.btnHuyThemKH.Name = "btnHuyThemKH";
            this.btnHuyThemKH.Size = new System.Drawing.Size(135, 35);
            this.btnHuyThemKH.TabIndex = 8;
            this.btnHuyThemKH.Text = "Hủy bỏ";
            this.btnHuyThemKH.UseVisualStyleBackColor = false;
            this.btnHuyThemKH.Click += new System.EventHandler(this.btnHuyThemKH_Click);
            // 
            // btnLuuKhachHang
            // 
            this.btnLuuKhachHang.BackColor = System.Drawing.Color.ForestGreen;
            this.btnLuuKhachHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuuKhachHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuuKhachHang.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLuuKhachHang.ForeColor = System.Drawing.Color.White;
            this.btnLuuKhachHang.Location = new System.Drawing.Point(20, 260);
            this.btnLuuKhachHang.Name = "btnLuuKhachHang";
            this.btnLuuKhachHang.Size = new System.Drawing.Size(250, 35);
            this.btnLuuKhachHang.TabIndex = 7;
            this.btnLuuKhachHang.Text = "Lưu khách hàng";
            this.btnLuuKhachHang.UseVisualStyleBackColor = false;
            this.btnLuuKhachHang.Click += new System.EventHandler(this.btnLuuKhachHang_Click);
            // 
            // txtDiaChiKH
            // 
            this.txtDiaChiKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiaChiKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtDiaChiKH.Location = new System.Drawing.Point(145, 179);
            this.txtDiaChiKH.MaxLength = 255;
            this.txtDiaChiKH.Name = "txtDiaChiKH";
            this.txtDiaChiKH.Size = new System.Drawing.Size(275, 25);
            this.txtDiaChiKH.TabIndex = 6;
            // 
            // txtSDTKH
            // 
            this.txtSDTKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSDTKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtSDTKH.Location = new System.Drawing.Point(145, 122);
            this.txtSDTKH.MaxLength = 15;
            this.txtSDTKH.Name = "txtSDTKH";
            this.txtSDTKH.Size = new System.Drawing.Size(275, 25);
            this.txtSDTKH.TabIndex = 5;
            // 
            // txtHoTenKH
            // 
            this.txtHoTenKH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHoTenKH.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtHoTenKH.Location = new System.Drawing.Point(145, 65);
            this.txtHoTenKH.MaxLength = 100;
            this.txtHoTenKH.Name = "txtHoTenKH";
            this.txtHoTenKH.Size = new System.Drawing.Size(275, 25);
            this.txtHoTenKH.TabIndex = 4;
            // 
            // lblNhapDiaChi
            // 
            this.lblNhapDiaChi.AutoSize = true;
            this.lblNhapDiaChi.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNhapDiaChi.Location = new System.Drawing.Point(20, 184);
            this.lblNhapDiaChi.Name = "lblNhapDiaChi";
            this.lblNhapDiaChi.Size = new System.Drawing.Size(50, 17);
            this.lblNhapDiaChi.TabIndex = 3;
            this.lblNhapDiaChi.Text = "Địa chỉ:";
            // 
            // lblNhapSDT
            // 
            this.lblNhapSDT.AutoSize = true;
            this.lblNhapSDT.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNhapSDT.Location = new System.Drawing.Point(20, 127);
            this.lblNhapSDT.Name = "lblNhapSDT";
            this.lblNhapSDT.Size = new System.Drawing.Size(92, 17);
            this.lblNhapSDT.TabIndex = 2;
            this.lblNhapSDT.Text = "Số điện thoại: ";
            // 
            // lblNhapHoTen
            // 
            this.lblNhapHoTen.AutoSize = true;
            this.lblNhapHoTen.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNhapHoTen.Location = new System.Drawing.Point(20, 70);
            this.lblNhapHoTen.Name = "lblNhapHoTen";
            this.lblNhapHoTen.Size = new System.Drawing.Size(88, 17);
            this.lblNhapHoTen.TabIndex = 1;
            this.lblNhapHoTen.Text = "Họ và tên (*): ";
            // 
            // lblTieuDeTKH
            // 
            this.lblTieuDeTKH.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTieuDeTKH.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTieuDeTKH.Location = new System.Drawing.Point(20, 10);
            this.lblTieuDeTKH.Name = "lblTieuDeTKH";
            this.lblTieuDeTKH.Size = new System.Drawing.Size(400, 35);
            this.lblTieuDeTKH.TabIndex = 0;
            this.lblTieuDeTKH.Text = "THÊM KHÁCH HÀNG MỚI";
            this.lblTieuDeTKH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // frmBanHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(1025, 580);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1025, 580);
            this.Controls.Add(this.pnlThemKhachHang);
            this.Controls.Add(this.tlpBanHang);
            this.Controls.Add(this.pnlDuongKe);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "frmBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Bán Hàng";
            this.Load += new System.EventHandler(this.frmBanHang_Load);
            this.Shown += new System.EventHandler(this.frmBanHang_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.grbSanPham.ResumeLayout(false);
            this.grbSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSoLuong)).EndInit();
            this.grbGioHang.ResumeLayout(false);
            this.grbGioHang.PerformLayout();
            this.tlpBanHang.ResumeLayout(false);
            this.grbKhachHang.ResumeLayout(false);
            this.grbKhachHang.PerformLayout();
            this.pnlThemKhachHang.ResumeLayout(false);
            this.pnlThemKhachHang.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Button btnThemGio;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Label lblTongTien;
        private System.Windows.Forms.Button btnXoaGio;
        private System.Windows.Forms.ComboBox cboPhuongThucTT;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlDuongKe;
        private System.Windows.Forms.GroupBox grbSanPham;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.NumericUpDown nudSoLuong;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.GroupBox grbGioHang;
        private System.Windows.Forms.Label blPhuongThucTT;
        private System.Windows.Forms.TableLayoutPanel tlpBanHang;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox grbKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Button btnTimKhachHang;
        private System.Windows.Forms.TextBox txtTimSDT;
        private System.Windows.Forms.Button btnThemKhachHang;
        private System.Windows.Forms.Label lblDiaChiKH;
        private System.Windows.Forms.Label lblSDTKH;
        private System.Windows.Forms.Label lblHoTenKH;
        private System.Windows.Forms.CheckBox chkKhachLe;
        private System.Windows.Forms.Panel pnlThemKhachHang;
        private System.Windows.Forms.Label lblNhapDiaChi;
        private System.Windows.Forms.Label lblNhapSDT;
        private System.Windows.Forms.Label lblNhapHoTen;
        private System.Windows.Forms.Label lblTieuDeTKH;
        private System.Windows.Forms.TextBox txtDiaChiKH;
        private System.Windows.Forms.TextBox txtSDTKH;
        private System.Windows.Forms.TextBox txtHoTenKH;
        private System.Windows.Forms.Button btnHuyThemKH;
        private System.Windows.Forms.Button btnLuuKhachHang;
    }
}