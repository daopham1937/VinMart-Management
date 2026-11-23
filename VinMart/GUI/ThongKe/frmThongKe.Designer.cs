namespace VinMart.GUI.ThongKe
{
    partial class frmThongKe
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlDuongKe = new System.Windows.Forms.Panel();
            this.pnlDoanhThu = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblGiaTriDoanhThu = new System.Windows.Forms.Label();
            this.lblMoTaDoanhThu = new System.Windows.Forms.Label();
            this.pnlHoaDon = new System.Windows.Forms.Panel();
            this.pnlSanPhamDaBan = new System.Windows.Forms.Panel();
            this.pnlDoanhThuBinhQuan = new System.Windows.Forms.Panel();
            this.lblTongHoaDon = new System.Windows.Forms.Label();
            this.lblGiaTriHoaDon = new System.Windows.Forms.Label();
            this.lblMoTaGiaTri = new System.Windows.Forms.Label();
            this.lblSanPhamDaBan = new System.Windows.Forms.Label();
            this.lblGiaTriSanPham = new System.Windows.Forms.Label();
            this.lblTongSoLuongSanPham = new System.Windows.Forms.Label();
            this.lblGiaTriDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.lblDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.lblMoTaDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.pnlBieuDoDoanhThu = new System.Windows.Forms.Panel();
            this.pnlBieuDoSanPham = new System.Windows.Forms.Panel();
            this.lblTieuDeBieuDoDoanhThu = new System.Windows.Forms.Label();
            this.lblTieuDeBieuDoSanPham = new System.Windows.Forms.Label();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartSanPham = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlDoanhThu.SuspendLayout();
            this.pnlHoaDon.SuspendLayout();
            this.pnlSanPhamDaBan.SuspendLayout();
            this.pnlDoanhThuBinhQuan.SuspendLayout();
            this.pnlBieuDoDoanhThu.SuspendLayout();
            this.pnlBieuDoSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI Black", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(120)))), ((int)(((byte)(55)))));
            this.lblTieuDe.Location = new System.Drawing.Point(12, 16);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(350, 46);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Thống Kê Bán Hàng";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Click += new System.EventHandler(this.lblTieuDe_Click);
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblMoTa.Location = new System.Drawing.Point(27, 62);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(335, 23);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Tổng Doanh Thu và Tình Hình Kinh Doanh";
            // 
            // pnlDuongKe
            // 
            this.pnlDuongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.pnlDuongKe.Location = new System.Drawing.Point(25, 100);
            this.pnlDuongKe.Name = "pnlDuongKe";
            this.pnlDuongKe.Size = new System.Drawing.Size(1150, 2);
            this.pnlDuongKe.TabIndex = 2;
            // 
            // pnlDoanhThu
            // 
            this.pnlDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(238)))), ((int)(((byte)(255)))));
            this.pnlDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDoanhThu.Controls.Add(this.lblMoTaDoanhThu);
            this.pnlDoanhThu.Controls.Add(this.lblGiaTriDoanhThu);
            this.pnlDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.pnlDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDoanhThu.Location = new System.Drawing.Point(25, 125);
            this.pnlDoanhThu.Name = "pnlDoanhThu";
            this.pnlDoanhThu.Size = new System.Drawing.Size(270, 125);
            this.pnlDoanhThu.TabIndex = 3;
            this.pnlDoanhThu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDoanhThu_Paint);
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(106)))), ((int)(((byte)(195)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(15, 12);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(175, 23);
            this.lblTongDoanhThu.TabIndex = 0;
            this.lblTongDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // lblGiaTriDoanhThu
            // 
            this.lblGiaTriDoanhThu.AutoSize = true;
            this.lblGiaTriDoanhThu.Font = new System.Drawing.Font("Segoe UI", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriDoanhThu.Location = new System.Drawing.Point(15, 42);
            this.lblGiaTriDoanhThu.Name = "lblGiaTriDoanhThu";
            this.lblGiaTriDoanhThu.Size = new System.Drawing.Size(74, 50);
            this.lblGiaTriDoanhThu.TabIndex = 1;
            this.lblGiaTriDoanhThu.Text = "--đ";
            this.lblGiaTriDoanhThu.Click += new System.EventHandler(this.lblGiaTriDoanhThu_Click);
            // 
            // lblMoTaDoanhThu
            // 
            this.lblMoTaDoanhThu.AutoSize = true;
            this.lblMoTaDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.lblMoTaDoanhThu.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThu.Name = "lblMoTaDoanhThu";
            this.lblMoTaDoanhThu.Size = new System.Drawing.Size(142, 20);
            this.lblMoTaDoanhThu.TabIndex = 2;
            this.lblMoTaDoanhThu.Text = "Doanh Thu Trong Kỳ";
            // 
            // pnlHoaDon
            // 
            this.pnlHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.pnlHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlHoaDon.Controls.Add(this.lblMoTaGiaTri);
            this.pnlHoaDon.Controls.Add(this.lblGiaTriHoaDon);
            this.pnlHoaDon.Controls.Add(this.lblTongHoaDon);
            this.pnlHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlHoaDon.Location = new System.Drawing.Point(320, 125);
            this.pnlHoaDon.Name = "pnlHoaDon";
            this.pnlHoaDon.Size = new System.Drawing.Size(270, 125);
            this.pnlHoaDon.TabIndex = 4;
            // 
            // pnlSanPhamDaBan
            // 
            this.pnlSanPhamDaBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(223)))));
            this.pnlSanPhamDaBan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlSanPhamDaBan.Controls.Add(this.lblTongSoLuongSanPham);
            this.pnlSanPhamDaBan.Controls.Add(this.lblGiaTriSanPham);
            this.pnlSanPhamDaBan.Controls.Add(this.lblSanPhamDaBan);
            this.pnlSanPhamDaBan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlSanPhamDaBan.Location = new System.Drawing.Point(615, 125);
            this.pnlSanPhamDaBan.Name = "pnlSanPhamDaBan";
            this.pnlSanPhamDaBan.Size = new System.Drawing.Size(270, 125);
            this.pnlSanPhamDaBan.TabIndex = 5;
            // 
            // pnlDoanhThuBinhQuan
            // 
            this.pnlDoanhThuBinhQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.pnlDoanhThuBinhQuan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblMoTaDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblGiaTriDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDoanhThuBinhQuan.Location = new System.Drawing.Point(910, 125);
            this.pnlDoanhThuBinhQuan.Name = "pnlDoanhThuBinhQuan";
            this.pnlDoanhThuBinhQuan.Size = new System.Drawing.Size(270, 125);
            this.pnlDoanhThuBinhQuan.TabIndex = 5;
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.AutoSize = true;
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblTongHoaDon.Location = new System.Drawing.Point(15, 12);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(151, 23);
            this.lblTongHoaDon.TabIndex = 0;
            this.lblTongHoaDon.Text = "TỔNG HÓA ĐƠN";
            // 
            // lblGiaTriHoaDon
            // 
            this.lblGiaTriHoaDon.AutoSize = true;
            this.lblGiaTriHoaDon.Font = new System.Drawing.Font("Segoe UI", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblGiaTriHoaDon.Location = new System.Drawing.Point(15, 42);
            this.lblGiaTriHoaDon.Name = "lblGiaTriHoaDon";
            this.lblGiaTriHoaDon.Size = new System.Drawing.Size(74, 50);
            this.lblGiaTriHoaDon.TabIndex = 1;
            this.lblGiaTriHoaDon.Text = "--đ";
            // 
            // lblMoTaGiaTri
            // 
            this.lblMoTaGiaTri.AutoSize = true;
            this.lblMoTaGiaTri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.lblMoTaGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaGiaTri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lblMoTaGiaTri.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaGiaTri.Name = "lblMoTaGiaTri";
            this.lblMoTaGiaTri.Size = new System.Drawing.Size(130, 20);
            this.lblMoTaGiaTri.TabIndex = 2;
            this.lblMoTaGiaTri.Text = "Hóa Đơn Trong Kỳ";
            // 
            // lblSanPhamDaBan
            // 
            this.lblSanPhamDaBan.AutoSize = true;
            this.lblSanPhamDaBan.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSanPhamDaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSanPhamDaBan.Location = new System.Drawing.Point(15, 12);
            this.lblSanPhamDaBan.Name = "lblSanPhamDaBan";
            this.lblSanPhamDaBan.Size = new System.Drawing.Size(182, 23);
            this.lblSanPhamDaBan.TabIndex = 1;
            this.lblSanPhamDaBan.Text = "SẢN PHẨM ĐÃ BÁN";
            // 
            // lblGiaTriSanPham
            // 
            this.lblGiaTriSanPham.AutoSize = true;
            this.lblGiaTriSanPham.Font = new System.Drawing.Font("Segoe UI", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblGiaTriSanPham.Location = new System.Drawing.Point(15, 42);
            this.lblGiaTriSanPham.Name = "lblGiaTriSanPham";
            this.lblGiaTriSanPham.Size = new System.Drawing.Size(52, 50);
            this.lblGiaTriSanPham.TabIndex = 2;
            this.lblGiaTriSanPham.Text = "--";
            // 
            // lblTongSoLuongSanPham
            // 
            this.lblTongSoLuongSanPham.AutoSize = true;
            this.lblTongSoLuongSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoLuongSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTongSoLuongSanPham.Location = new System.Drawing.Point(15, 90);
            this.lblTongSoLuongSanPham.Name = "lblTongSoLuongSanPham";
            this.lblTongSoLuongSanPham.Size = new System.Drawing.Size(179, 20);
            this.lblTongSoLuongSanPham.TabIndex = 3;
            this.lblTongSoLuongSanPham.Text = "Tổng Số Lượng Sẩn Phẩm";
            // 
            // lblGiaTriDoanhThuBinhQuan
            // 
            this.lblGiaTriDoanhThuBinhQuan.AutoSize = true;
            this.lblGiaTriDoanhThuBinhQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.lblGiaTriDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(57)))));
            this.lblGiaTriDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 42);
            this.lblGiaTriDoanhThuBinhQuan.Name = "lblGiaTriDoanhThuBinhQuan";
            this.lblGiaTriDoanhThuBinhQuan.Size = new System.Drawing.Size(74, 50);
            this.lblGiaTriDoanhThuBinhQuan.TabIndex = 1;
            this.lblGiaTriDoanhThuBinhQuan.Text = "--đ";
            this.lblGiaTriDoanhThuBinhQuan.Click += new System.EventHandler(this.label7_Click);
            // 
            // lblDoanhThuBinhQuan
            // 
            this.lblDoanhThuBinhQuan.AutoSize = true;
            this.lblDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI Black", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(36)))), ((int)(((byte)(95)))));
            this.lblDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 12);
            this.lblDoanhThuBinhQuan.Name = "lblDoanhThuBinhQuan";
            this.lblDoanhThuBinhQuan.Size = new System.Drawing.Size(229, 23);
            this.lblDoanhThuBinhQuan.TabIndex = 2;
            this.lblDoanhThuBinhQuan.Text = "DOANH THU BÌNH QUÂN";
            // 
            // lblMoTaDoanhThuBinhQuan
            // 
            this.lblMoTaDoanhThuBinhQuan.AutoSize = true;
            this.lblMoTaDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(117)))), ((int)(((byte)(128)))));
            this.lblMoTaDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThuBinhQuan.Name = "lblMoTaDoanhThuBinhQuan";
            this.lblMoTaDoanhThuBinhQuan.Size = new System.Drawing.Size(151, 20);
            this.lblMoTaDoanhThuBinhQuan.TabIndex = 3;
            this.lblMoTaDoanhThuBinhQuan.Text = "Doanh Thu/ Hóa Đơn";
            // 
            // pnlBieuDoDoanhThu
            // 
            this.pnlBieuDoDoanhThu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBieuDoDoanhThu.Controls.Add(this.chartDoanhThu);
            this.pnlBieuDoDoanhThu.Controls.Add(this.lblTieuDeBieuDoDoanhThu);
            this.pnlBieuDoDoanhThu.Location = new System.Drawing.Point(25, 280);
            this.pnlBieuDoDoanhThu.Name = "pnlBieuDoDoanhThu";
            this.pnlBieuDoDoanhThu.Size = new System.Drawing.Size(560, 300);
            this.pnlBieuDoDoanhThu.TabIndex = 6;
            // 
            // pnlBieuDoSanPham
            // 
            this.pnlBieuDoSanPham.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBieuDoSanPham.Controls.Add(this.chartSanPham);
            this.pnlBieuDoSanPham.Controls.Add(this.lblTieuDeBieuDoSanPham);
            this.pnlBieuDoSanPham.Location = new System.Drawing.Point(610, 280);
            this.pnlBieuDoSanPham.Name = "pnlBieuDoSanPham";
            this.pnlBieuDoSanPham.Size = new System.Drawing.Size(560, 300);
            this.pnlBieuDoSanPham.TabIndex = 7;
            // 
            // lblTieuDeBieuDoDoanhThu
            // 
            this.lblTieuDeBieuDoDoanhThu.AutoSize = true;
            this.lblTieuDeBieuDoDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeBieuDoDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeBieuDoDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(120)))), ((int)(((byte)(55)))));
            this.lblTieuDeBieuDoDoanhThu.Location = new System.Drawing.Point(15, 15);
            this.lblTieuDeBieuDoDoanhThu.Name = "lblTieuDeBieuDoDoanhThu";
            this.lblTieuDeBieuDoDoanhThu.Size = new System.Drawing.Size(278, 25);
            this.lblTieuDeBieuDoDoanhThu.TabIndex = 0;
            this.lblTieuDeBieuDoDoanhThu.Text = "DOANH THU THEO THỜI GIAN";
            // 
            // lblTieuDeBieuDoSanPham
            // 
            this.lblTieuDeBieuDoSanPham.AutoSize = true;
            this.lblTieuDeBieuDoSanPham.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeBieuDoSanPham.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeBieuDoSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(80)))), ((int)(((byte)(87)))));
            this.lblTieuDeBieuDoSanPham.Location = new System.Drawing.Point(15, 15);
            this.lblTieuDeBieuDoSanPham.Name = "lblTieuDeBieuDoSanPham";
            this.lblTieuDeBieuDoSanPham.Size = new System.Drawing.Size(282, 25);
            this.lblTieuDeBieuDoSanPham.TabIndex = 1;
            this.lblTieuDeBieuDoSanPham.Text = "SỐ LƯỢNG SẢN PHẨM ĐÃ BÁN";
            // 
            // chartDoanhThu
            // 
            this.chartDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartDoanhThu.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.chartDoanhThu.BorderlineWidth = 0;
            chartArea1.AlignmentOrientation = ((System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations)((System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations.Vertical | System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations.Horizontal)));
            chartArea1.AlignmentStyle = System.Windows.Forms.DataVisualization.Charting.AreaAlignmentStyles.None;
            chartArea1.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.IsStartedFromZero = false;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorTickMark.Enabled = false;
            chartArea1.AxisX.Title = "Thời Gian";
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea1.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.IsMarginVisible = false;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea1.AxisY.LabelStyle.Format = "NO";
            chartArea1.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.AxisY.MajorTickMark.Enabled = false;
            chartArea1.AxisY.Title = "Doanh Thu (VNĐ)";
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea1.BorderColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend1);
            this.chartDoanhThu.Location = new System.Drawing.Point(5, 55);
            this.chartDoanhThu.Name = "chartDoanhThu";
            this.chartDoanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series1.BorderWidth = 3;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series1.Legend = "Legend1";
            series1.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series1.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series1.MarkerSize = 7;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "DoanhThu";
            this.chartDoanhThu.Series.Add(series1);
            this.chartDoanhThu.Size = new System.Drawing.Size(530, 230);
            this.chartDoanhThu.TabIndex = 1;
            this.chartDoanhThu.Click += new System.EventHandler(this.chart1_Click);
            // 
            // chartSanPham
            // 
            this.chartSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartSanPham.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.chartSanPham.BorderlineWidth = 0;
            chartArea2.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea2.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea2.AxisX.MajorGrid.Enabled = false;
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            chartArea2.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.AxisX.MajorTickMark.Enabled = false;
            chartArea2.AxisX.Title = "Sản Phẩm";
            chartArea2.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisX.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea2.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea2.AxisY.IsLabelAutoFit = false;
            chartArea2.AxisY.IsMarginVisible = false;
            chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea2.AxisY.LabelStyle.Format = "NO";
            chartArea2.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            chartArea2.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.AxisY.MajorTickMark.Enabled = false;
            chartArea2.AxisY.MajorTickMark.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            chartArea2.AxisY.MajorTickMark.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea2.AxisY.Title = "Số lượng đã bán";
            chartArea2.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisY.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea2.BackColor = System.Drawing.Color.White;
            chartArea2.Name = "ChartArea1";
            chartArea2.Visible = false;
            this.chartSanPham.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartSanPham.Legends.Add(legend2);
            this.chartSanPham.Location = new System.Drawing.Point(15, 55);
            this.chartSanPham.Name = "chartSanPham";
            this.chartSanPham.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Bright;
            series2.ChartArea = "ChartArea1";
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(100)))), ((int)(((byte)(162)))));
            series2.Legend = "Legend1";
            series2.Name = "SanPhamDaBan";
            this.chartSanPham.Series.Add(series2);
            this.chartSanPham.Size = new System.Drawing.Size(530, 230);
            this.chartSanPham.TabIndex = 2;
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.pnlBieuDoSanPham);
            this.Controls.Add(this.pnlBieuDoDoanhThu);
            this.Controls.Add(this.pnlDoanhThuBinhQuan);
            this.Controls.Add(this.pnlSanPhamDaBan);
            this.Controls.Add(this.pnlHoaDon);
            this.Controls.Add(this.pnlDoanhThu);
            this.Controls.Add(this.pnlDuongKe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(160)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(100, 650);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Thống Kê Bán Hàng";
            this.pnlDoanhThu.ResumeLayout(false);
            this.pnlDoanhThu.PerformLayout();
            this.pnlHoaDon.ResumeLayout(false);
            this.pnlHoaDon.PerformLayout();
            this.pnlSanPhamDaBan.ResumeLayout(false);
            this.pnlSanPhamDaBan.PerformLayout();
            this.pnlDoanhThuBinhQuan.ResumeLayout(false);
            this.pnlDoanhThuBinhQuan.PerformLayout();
            this.pnlBieuDoDoanhThu.ResumeLayout(false);
            this.pnlBieuDoDoanhThu.PerformLayout();
            this.pnlBieuDoSanPham.ResumeLayout(false);
            this.pnlBieuDoSanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartSanPham)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblMoTa;
        private System.Windows.Forms.Panel pnlDuongKe;
        private System.Windows.Forms.Panel pnlDoanhThu;
        private System.Windows.Forms.Label lblMoTaDoanhThu;
        private System.Windows.Forms.Label lblGiaTriDoanhThu;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Panel pnlHoaDon;
        private System.Windows.Forms.Panel pnlSanPhamDaBan;
        private System.Windows.Forms.Panel pnlDoanhThuBinhQuan;
        private System.Windows.Forms.Label lblMoTaGiaTri;
        private System.Windows.Forms.Label lblGiaTriHoaDon;
        private System.Windows.Forms.Label lblTongHoaDon;
        private System.Windows.Forms.Label lblTongSoLuongSanPham;
        private System.Windows.Forms.Label lblGiaTriSanPham;
        private System.Windows.Forms.Label lblSanPhamDaBan;
        private System.Windows.Forms.Label lblMoTaDoanhThuBinhQuan;
        private System.Windows.Forms.Label lblDoanhThuBinhQuan;
        private System.Windows.Forms.Label lblGiaTriDoanhThuBinhQuan;
        private System.Windows.Forms.Panel pnlBieuDoDoanhThu;
        private System.Windows.Forms.Panel pnlBieuDoSanPham;
        private System.Windows.Forms.Label lblTieuDeBieuDoDoanhThu;
        private System.Windows.Forms.Label lblTieuDeBieuDoSanPham;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSanPham;
    }
}