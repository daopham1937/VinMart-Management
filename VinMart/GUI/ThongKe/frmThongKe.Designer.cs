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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea6 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend6 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlDuongKe = new System.Windows.Forms.Panel();
            this.pnlDoanhThu = new System.Windows.Forms.Panel();
            this.lblMoTaDoanhThu = new System.Windows.Forms.Label();
            this.lblGiaTriDoanhThu = new System.Windows.Forms.Label();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.pnlHoaDon = new System.Windows.Forms.Panel();
            this.lblMoTaGiaTri = new System.Windows.Forms.Label();
            this.lblGiaTriHoaDon = new System.Windows.Forms.Label();
            this.lblTongHoaDon = new System.Windows.Forms.Label();
            this.pnlSanPhamDaBan = new System.Windows.Forms.Panel();
            this.lblTongSoLuongSanPham = new System.Windows.Forms.Label();
            this.lblGiaTriSanPham = new System.Windows.Forms.Label();
            this.lblSanPhamDaBan = new System.Windows.Forms.Label();
            this.pnlDoanhThuBinhQuan = new System.Windows.Forms.Panel();
            this.lblMoTaDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.lblDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.lblGiaTriDoanhThuBinhQuan = new System.Windows.Forms.Label();
            this.pnlBieuDoDoanhThu = new System.Windows.Forms.Panel();
            this.chartDoanhThu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTieuDeBieuDoDoanhThu = new System.Windows.Forms.Label();
            this.pnlBieuDoSanPham = new System.Windows.Forms.Panel();
            this.chartSanPham = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblTieuDeBieuDoSanPham = new System.Windows.Forms.Label();
            this.pnlDoanhThu.SuspendLayout();
            this.pnlHoaDon.SuspendLayout();
            this.pnlSanPhamDaBan.SuspendLayout();
            this.pnlDoanhThuBinhQuan.SuspendLayout();
            this.pnlBieuDoDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.pnlBieuDoSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSanPham)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.ForestGreen;
            this.lblTieuDe.Location = new System.Drawing.Point(20, 15);
            this.lblTieuDe.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(398, 45);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "THỐNG KÊ BÁN HÀNG   ";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTieuDe.Click += new System.EventHandler(this.lblTieuDe_Click);
            // 
            // lblMoTa
            // 
            this.lblMoTa.AutoSize = true;
            this.lblMoTa.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTa.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTa.ForeColor = System.Drawing.Color.DimGray;
            this.lblMoTa.Location = new System.Drawing.Point(20, 52);
            this.lblMoTa.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Size = new System.Drawing.Size(365, 23);
            this.lblMoTa.TabIndex = 1;
            this.lblMoTa.Text = "Tổng quan doanh thu và tình hình kinh doanh";
            // 
            // pnlDuongKe
            // 
            this.pnlDuongKe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDuongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(140)))), ((int)(((byte)(45)))));
            this.pnlDuongKe.Location = new System.Drawing.Point(20, 80);
            this.pnlDuongKe.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlDuongKe.Name = "pnlDuongKe";
            this.pnlDuongKe.Size = new System.Drawing.Size(985, 2);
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
            this.pnlDoanhThu.Location = new System.Drawing.Point(20, 100);
            this.pnlDoanhThu.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlDoanhThu.Name = "pnlDoanhThu";
            this.pnlDoanhThu.Size = new System.Drawing.Size(235, 120);
            this.pnlDoanhThu.TabIndex = 3;
            this.pnlDoanhThu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDoanhThu_Paint);
            // 
            // lblMoTaDoanhThu
            // 
            this.lblMoTaDoanhThu.AutoSize = true;
            this.lblMoTaDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTaDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThu.ForeColor = System.Drawing.Color.DimGray;
            this.lblMoTaDoanhThu.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMoTaDoanhThu.Name = "lblMoTaDoanhThu";
            this.lblMoTaDoanhThu.Size = new System.Drawing.Size(136, 20);
            this.lblMoTaDoanhThu.TabIndex = 2;
            this.lblMoTaDoanhThu.Text = "Doanh thu trong kỳ";
            // 
            // lblGiaTriDoanhThu
            // 
            this.lblGiaTriDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblGiaTriDoanhThu.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblGiaTriDoanhThu.Location = new System.Drawing.Point(15, 38);
            this.lblGiaTriDoanhThu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGiaTriDoanhThu.Name = "lblGiaTriDoanhThu";
            this.lblGiaTriDoanhThu.Size = new System.Drawing.Size(205, 40);
            this.lblGiaTriDoanhThu.TabIndex = 1;
            this.lblGiaTriDoanhThu.Text = "0 đ";
            this.lblGiaTriDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGiaTriDoanhThu.Click += new System.EventHandler(this.lblGiaTriDoanhThu_Click);
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(15, 12);
            this.lblTongDoanhThu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(167, 23);
            this.lblTongDoanhThu.TabIndex = 0;
            this.lblTongDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // pnlHoaDon
            // 
            this.pnlHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.pnlHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlHoaDon.Controls.Add(this.lblMoTaGiaTri);
            this.pnlHoaDon.Controls.Add(this.lblGiaTriHoaDon);
            this.pnlHoaDon.Controls.Add(this.lblTongHoaDon);
            this.pnlHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlHoaDon.Location = new System.Drawing.Point(270, 100);
            this.pnlHoaDon.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlHoaDon.Name = "pnlHoaDon";
            this.pnlHoaDon.Size = new System.Drawing.Size(235, 120);
            this.pnlHoaDon.TabIndex = 4;
            // 
            // lblMoTaGiaTri
            // 
            this.lblMoTaGiaTri.AutoSize = true;
            this.lblMoTaGiaTri.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTaGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaGiaTri.ForeColor = System.Drawing.Color.DimGray;
            this.lblMoTaGiaTri.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaGiaTri.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMoTaGiaTri.Name = "lblMoTaGiaTri";
            this.lblMoTaGiaTri.Size = new System.Drawing.Size(125, 20);
            this.lblMoTaGiaTri.TabIndex = 2;
            this.lblMoTaGiaTri.Text = "Hóa đơn trong kỳ";
            // 
            // lblGiaTriHoaDon
            // 
            this.lblGiaTriHoaDon.BackColor = System.Drawing.Color.Transparent;
            this.lblGiaTriHoaDon.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblGiaTriHoaDon.Location = new System.Drawing.Point(15, 38);
            this.lblGiaTriHoaDon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGiaTriHoaDon.Name = "lblGiaTriHoaDon";
            this.lblGiaTriHoaDon.Size = new System.Drawing.Size(205, 40);
            this.lblGiaTriHoaDon.TabIndex = 1;
            this.lblGiaTriHoaDon.Text = "0";
            this.lblGiaTriHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.AutoSize = true;
            this.lblTongHoaDon.BackColor = System.Drawing.Color.Transparent;
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblTongHoaDon.Location = new System.Drawing.Point(15, 12);
            this.lblTongHoaDon.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(145, 23);
            this.lblTongHoaDon.TabIndex = 0;
            this.lblTongHoaDon.Text = "TỔNG HÓA ĐƠN";
            // 
            // pnlSanPhamDaBan
            // 
            this.pnlSanPhamDaBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(223)))));
            this.pnlSanPhamDaBan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlSanPhamDaBan.Controls.Add(this.lblTongSoLuongSanPham);
            this.pnlSanPhamDaBan.Controls.Add(this.lblGiaTriSanPham);
            this.pnlSanPhamDaBan.Controls.Add(this.lblSanPhamDaBan);
            this.pnlSanPhamDaBan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlSanPhamDaBan.Location = new System.Drawing.Point(520, 100);
            this.pnlSanPhamDaBan.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlSanPhamDaBan.Name = "pnlSanPhamDaBan";
            this.pnlSanPhamDaBan.Size = new System.Drawing.Size(235, 120);
            this.pnlSanPhamDaBan.TabIndex = 5;
            // 
            // lblTongSoLuongSanPham
            // 
            this.lblTongSoLuongSanPham.AutoSize = true;
            this.lblTongSoLuongSanPham.BackColor = System.Drawing.Color.Transparent;
            this.lblTongSoLuongSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoLuongSanPham.ForeColor = System.Drawing.Color.DimGray;
            this.lblTongSoLuongSanPham.Location = new System.Drawing.Point(15, 90);
            this.lblTongSoLuongSanPham.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTongSoLuongSanPham.Name = "lblTongSoLuongSanPham";
            this.lblTongSoLuongSanPham.Size = new System.Drawing.Size(155, 20);
            this.lblTongSoLuongSanPham.TabIndex = 3;
            this.lblTongSoLuongSanPham.Text = "Tổng số lượng đã bán";
            // 
            // lblGiaTriSanPham
            // 
            this.lblGiaTriSanPham.BackColor = System.Drawing.Color.Transparent;
            this.lblGiaTriSanPham.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(106)))), ((int)(((byte)(18)))));
            this.lblGiaTriSanPham.Location = new System.Drawing.Point(15, 38);
            this.lblGiaTriSanPham.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGiaTriSanPham.Name = "lblGiaTriSanPham";
            this.lblGiaTriSanPham.Size = new System.Drawing.Size(205, 40);
            this.lblGiaTriSanPham.TabIndex = 2;
            this.lblGiaTriSanPham.Text = "0";
            this.lblGiaTriSanPham.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSanPhamDaBan
            // 
            this.lblSanPhamDaBan.AutoSize = true;
            this.lblSanPhamDaBan.BackColor = System.Drawing.Color.Transparent;
            this.lblSanPhamDaBan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSanPhamDaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(106)))), ((int)(((byte)(18)))));
            this.lblSanPhamDaBan.Location = new System.Drawing.Point(15, 12);
            this.lblSanPhamDaBan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSanPhamDaBan.Name = "lblSanPhamDaBan";
            this.lblSanPhamDaBan.Size = new System.Drawing.Size(172, 23);
            this.lblSanPhamDaBan.TabIndex = 1;
            this.lblSanPhamDaBan.Text = "SẢN PHẨM ĐÃ BÁN";
            // 
            // pnlDoanhThuBinhQuan
            // 
            this.pnlDoanhThuBinhQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.pnlDoanhThuBinhQuan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblMoTaDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblGiaTriDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlDoanhThuBinhQuan.Location = new System.Drawing.Point(770, 100);
            this.pnlDoanhThuBinhQuan.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlDoanhThuBinhQuan.Name = "pnlDoanhThuBinhQuan";
            this.pnlDoanhThuBinhQuan.Size = new System.Drawing.Size(235, 120);
            this.pnlDoanhThuBinhQuan.TabIndex = 5;
            // 
            // lblMoTaDoanhThuBinhQuan
            // 
            this.lblMoTaDoanhThuBinhQuan.AutoSize = true;
            this.lblMoTaDoanhThuBinhQuan.BackColor = System.Drawing.Color.Transparent;
            this.lblMoTaDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThuBinhQuan.ForeColor = System.Drawing.Color.DimGray;
            this.lblMoTaDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThuBinhQuan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMoTaDoanhThuBinhQuan.Name = "lblMoTaDoanhThuBinhQuan";
            this.lblMoTaDoanhThuBinhQuan.Size = new System.Drawing.Size(147, 20);
            this.lblMoTaDoanhThuBinhQuan.TabIndex = 3;
            this.lblMoTaDoanhThuBinhQuan.Text = "Doanh thu / hóa đơn";
            // 
            // lblSanPhamDaBan
            // 
            this.lblDoanhThuBinhQuan.AutoSize = true;
            this.lblDoanhThuBinhQuan.BackColor = System.Drawing.Color.Transparent;
            this.lblDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.lblDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 12);
            this.lblDoanhThuBinhQuan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDoanhThuBinhQuan.Name = "lblDoanhThuBinhQuan";
            this.lblDoanhThuBinhQuan.Size = new System.Drawing.Size(216, 23);
            this.lblDoanhThuBinhQuan.TabIndex = 2;
            this.lblDoanhThuBinhQuan.Text = "DOANH THU BÌNH QUÂN";
            // 
            // lblGiaTriDoanhThuBinhQuan
            // 
            this.lblGiaTriDoanhThuBinhQuan.BackColor = System.Drawing.Color.Transparent;
            this.lblGiaTriDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.lblGiaTriDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 38);
            this.lblGiaTriDoanhThuBinhQuan.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblGiaTriDoanhThuBinhQuan.Name = "lblGiaTriDoanhThuBinhQuan";
            this.lblGiaTriDoanhThuBinhQuan.Size = new System.Drawing.Size(205, 40);
            this.lblGiaTriDoanhThuBinhQuan.TabIndex = 1;
            this.lblGiaTriDoanhThuBinhQuan.Text = "0 đ";
            this.lblGiaTriDoanhThuBinhQuan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblGiaTriDoanhThuBinhQuan.Click += new System.EventHandler(this.label7_Click);
            // 
            // lblDoanhThuBinhQuan
            // 
            this.lblDoanhThuBinhQuan.AutoSize = true;
            this.lblDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(36)))), ((int)(((byte)(95)))));
            this.lblDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 12);
            this.lblDoanhThuBinhQuan.Name = "lblDoanhThuBinhQuan";
            this.lblDoanhThuBinhQuan.Size = new System.Drawing.Size(216, 23);
            this.lblDoanhThuBinhQuan.TabIndex = 2;
            this.lblDoanhThuBinhQuan.Text = "DOANH THU BÌNH QUÂN";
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
            // pnlBieuDoDoanhThu
            // 
            this.pnlBieuDoDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlBieuDoDoanhThu.BackColor = System.Drawing.Color.White;
            this.pnlBieuDoDoanhThu.Controls.Add(this.chartDoanhThu);
            this.pnlBieuDoDoanhThu.Controls.Add(this.lblTieuDeBieuDoDoanhThu);
            this.pnlBieuDoDoanhThu.Location = new System.Drawing.Point(20, 240);
            this.pnlBieuDoDoanhThu.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlBieuDoDoanhThu.Name = "pnlBieuDoDoanhThu";
            this.pnlBieuDoDoanhThu.Size = new System.Drawing.Size(485, 402);
            this.pnlBieuDoDoanhThu.TabIndex = 6;
            // 
            // chartDoanhThu
            // 
            this.chartDoanhThu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartDoanhThu.BorderlineWidth = 0;
            chartArea5.AlignmentOrientation = ((System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations)((System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations.Vertical | System.Windows.Forms.DataVisualization.Charting.AreaAlignmentOrientations.Horizontal)));
            chartArea5.AlignmentStyle = System.Windows.Forms.DataVisualization.Charting.AreaAlignmentStyles.None;
            chartArea5.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea5.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea5.AxisX.IsLabelAutoFit = false;
            chartArea5.AxisX.IsStartedFromZero = false;
            chartArea5.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea5.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea5.AxisX.MajorGrid.Enabled = false;
            chartArea5.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea5.AxisX.MajorTickMark.Enabled = false;
            chartArea5.AxisX.Title = "Thời Gian";
            chartArea5.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea5.AxisX.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea5.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea5.AxisY.IsLabelAutoFit = false;
            chartArea5.AxisY.IsMarginVisible = false;
            chartArea5.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea5.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea5.AxisY.LabelStyle.Format = "#,##0";
            chartArea5.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea5.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea5.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea5.AxisY.MajorTickMark.Enabled = false;
            chartArea5.AxisY.Minimum = 0D;
            chartArea5.AxisY.Title = "Doanh Thu (VNĐ)";
            chartArea5.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea5.AxisY.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea5.BackColor = System.Drawing.Color.White;
            chartArea5.BorderColor = System.Drawing.Color.Transparent;
            chartArea5.Name = "ChartArea1";
            this.chartDoanhThu.ChartAreas.Add(chartArea5);
            legend5.Enabled = false;
            legend5.Name = "Legend1";
            this.chartDoanhThu.Legends.Add(legend5);
            this.chartDoanhThu.Location = new System.Drawing.Point(10, 45);
            this.chartDoanhThu.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chartDoanhThu.Name = "chartDoanhThu";
            this.chartDoanhThu.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series5.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series5.BorderWidth = 3;
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(199)))));
            series5.IsVisibleInLegend = false;
            series5.Legend = "Legend1";
            series5.LegendText = "Doanh thu";
            series5.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(118)))), ((int)(((byte)(185)))));
            series5.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(120)))), ((int)(((byte)(199)))));
            series5.MarkerSize = 7;
            series5.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series5.Name = "DoanhThu";
            this.chartDoanhThu.Series.Add(series5);
            this.chartDoanhThu.Size = new System.Drawing.Size(465, 347);
            this.chartDoanhThu.TabIndex = 1;
            this.chartDoanhThu.Click += new System.EventHandler(this.chart1_Click);
            // 
            // lblTieuDeBieuDoDoanhThu
            // 
            this.lblTieuDeBieuDoDoanhThu.AutoSize = true;
            this.lblTieuDeBieuDoDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeBieuDoDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeBieuDoDoanhThu.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTieuDeBieuDoDoanhThu.Location = new System.Drawing.Point(15, 15);
            this.lblTieuDeBieuDoDoanhThu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTieuDeBieuDoDoanhThu.Name = "lblTieuDeBieuDoDoanhThu";
            this.lblTieuDeBieuDoDoanhThu.Size = new System.Drawing.Size(278, 25);
            this.lblTieuDeBieuDoDoanhThu.TabIndex = 0;
            this.lblTieuDeBieuDoDoanhThu.Text = "DOANH THU THEO THỜI GIAN";
            // 
            // pnlBieuDoSanPham
            // 
            this.pnlBieuDoSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlBieuDoSanPham.BackColor = System.Drawing.Color.White;
            this.pnlBieuDoSanPham.Controls.Add(this.chartSanPham);
            this.pnlBieuDoSanPham.Controls.Add(this.lblTieuDeBieuDoSanPham);
            this.pnlBieuDoSanPham.Location = new System.Drawing.Point(520, 240);
            this.pnlBieuDoSanPham.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.pnlBieuDoSanPham.Name = "pnlBieuDoSanPham";
            this.pnlBieuDoSanPham.Size = new System.Drawing.Size(485, 402);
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
            // chartSanPham
            // 
            this.chartSanPham.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chartSanPham.BorderlineWidth = 0;
            chartArea6.AxisX.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea6.AxisX.IsLabelAutoFit = false;
            chartArea6.AxisX.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea6.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea6.AxisX.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea6.AxisX.MajorGrid.Enabled = false;
            chartArea6.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea6.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea6.AxisX.MajorTickMark.Enabled = false;
            chartArea6.AxisX.Title = "Sản Phẩm";
            chartArea6.AxisX.TitleFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea6.AxisX.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea6.AxisY.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.True;
            chartArea6.AxisY.IsLabelAutoFit = false;
            chartArea6.AxisY.IsMarginVisible = false;
            chartArea6.AxisY.LabelStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea6.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea6.AxisY.LabelStyle.Format = "#,##0";
            chartArea6.AxisY.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            chartArea6.AxisY.MajorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea6.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea6.AxisY.MajorTickMark.Enabled = false;
            chartArea6.AxisY.MajorTickMark.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            chartArea6.AxisY.MajorTickMark.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea6.AxisY.Minimum = 0D;
            chartArea6.AxisY.Title = "Số lượng";
            chartArea6.AxisY.TitleFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea6.AxisY.TitleForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            chartArea6.BackColor = System.Drawing.Color.White;
            chartArea6.Name = "ChartArea1";
            chartArea6.Visible = false;
            this.chartSanPham.ChartAreas.Add(chartArea6);
            legend6.Enabled = false;
            legend6.Name = "Legend1";
            this.chartSanPham.Legends.Add(legend6);
            this.chartSanPham.Location = new System.Drawing.Point(10, 45);
            this.chartSanPham.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.chartSanPham.Name = "chartSanPham";
            this.chartSanPham.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None;
            series6.BorderWidth = 0;
            series6.ChartArea = "ChartArea1";
            series6.Color = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(100)))), ((int)(((byte)(162)))));
            series6.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            series6.IsValueShownAsLabel = true;
            series6.LabelForeColor = System.Drawing.Color.DimGray;
            series6.LabelFormat = "#,##0";
            series6.Legend = "Legend1";
            series6.LegendText = "Số lượng đã bán";
            series6.Name = "SanPhamDaBan";
            this.chartSanPham.Series.Add(series6);
            this.chartSanPham.Size = new System.Drawing.Size(465, 347);
            this.chartSanPham.TabIndex = 2;
            // 
            // lblTieuDeBieuDoSanPham
            // 
            this.lblTieuDeBieuDoSanPham.AutoSize = true;
            this.lblTieuDeBieuDoSanPham.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeBieuDoSanPham.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeBieuDoSanPham.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTieuDeBieuDoSanPham.Location = new System.Drawing.Point(15, 15);
            this.lblTieuDeBieuDoSanPham.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTieuDeBieuDoSanPham.Name = "lblTieuDeBieuDoSanPham";
            this.lblTieuDeBieuDoSanPham.Size = new System.Drawing.Size(282, 25);
            this.lblTieuDeBieuDoSanPham.TabIndex = 1;
            this.lblTieuDeBieuDoSanPham.Text = "SỐ LƯỢNG SẢN PHẨM ĐÃ BÁN";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1025, 662);
            this.Controls.Add(this.pnlBieuDoSanPham);
            this.Controls.Add(this.pnlBieuDoDoanhThu);
            this.Controls.Add(this.pnlDoanhThuBinhQuan);
            this.Controls.Add(this.pnlSanPhamDaBan);
            this.Controls.Add(this.pnlHoaDon);
            this.Controls.Add(this.pnlDoanhThu);
            this.Controls.Add(this.pnlDuongKe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(160)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.MinimumSize = new System.Drawing.Size(82, 598);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Thống Kê Bán Hàng";
            this.Load += new System.EventHandler(this.frmThongKe_Load);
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
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.pnlBieuDoSanPham.ResumeLayout(false);
            this.pnlBieuDoSanPham.PerformLayout();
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