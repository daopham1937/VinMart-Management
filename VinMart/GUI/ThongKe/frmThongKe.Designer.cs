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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblMoTa = new System.Windows.Forms.Label();
            this.pnlDuongKe = new System.Windows.Forms.Panel();
            this.pnlDoanhThu = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblGiaTriDoanhThu = new System.Windows.Forms.Label();
            this.lblMoTaDoanhThu = new System.Windows.Forms.Label();
            this.panelHoaDon = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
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
            this.pnlDoanhThu.SuspendLayout();
            this.panelHoaDon.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlDoanhThuBinhQuan.SuspendLayout();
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
            this.pnlDoanhThu.Location = new System.Drawing.Point(25, 125);
            this.pnlDoanhThu.Name = "pnlDoanhThu";
            this.pnlDoanhThu.Size = new System.Drawing.Size(270, 125);
            this.pnlDoanhThu.TabIndex = 3;
            this.pnlDoanhThu.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDoanhThu_Paint);
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(106)))), ((int)(((byte)(195)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(15, 12);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(143, 23);
            this.lblTongDoanhThu.TabIndex = 0;
            this.lblTongDoanhThu.Text = "Tổng Doanh Thu";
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
            this.lblMoTaDoanhThu.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(120)))), ((int)(((byte)(181)))));
            this.lblMoTaDoanhThu.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThu.Name = "lblMoTaDoanhThu";
            this.lblMoTaDoanhThu.Size = new System.Drawing.Size(155, 20);
            this.lblMoTaDoanhThu.TabIndex = 2;
            this.lblMoTaDoanhThu.Text = "Doanh Thu Trong Kỳ";
            // 
            // panelHoaDon
            // 
            this.panelHoaDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.panelHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelHoaDon.Controls.Add(this.lblMoTaGiaTri);
            this.panelHoaDon.Controls.Add(this.lblGiaTriHoaDon);
            this.panelHoaDon.Controls.Add(this.lblTongHoaDon);
            this.panelHoaDon.Location = new System.Drawing.Point(320, 125);
            this.panelHoaDon.Name = "panelHoaDon";
            this.panelHoaDon.Size = new System.Drawing.Size(270, 125);
            this.panelHoaDon.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(242)))), ((int)(((byte)(223)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblTongSoLuongSanPham);
            this.panel2.Controls.Add(this.lblGiaTriSanPham);
            this.panel2.Controls.Add(this.lblSanPhamDaBan);
            this.panel2.Location = new System.Drawing.Point(615, 125);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(270, 125);
            this.panel2.TabIndex = 5;
            // 
            // pnlDoanhThuBinhQuan
            // 
            this.pnlDoanhThuBinhQuan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this.pnlDoanhThuBinhQuan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblMoTaDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Controls.Add(this.lblGiaTriDoanhThuBinhQuan);
            this.pnlDoanhThuBinhQuan.Location = new System.Drawing.Point(910, 125);
            this.pnlDoanhThuBinhQuan.Name = "pnlDoanhThuBinhQuan";
            this.pnlDoanhThuBinhQuan.Size = new System.Drawing.Size(270, 125);
            this.pnlDoanhThuBinhQuan.TabIndex = 5;
            // 
            // lblTongHoaDon
            // 
            this.lblTongHoaDon.AutoSize = true;
            this.lblTongHoaDon.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongHoaDon.ForeColor = System.Drawing.Color.White;
            this.lblTongHoaDon.Location = new System.Drawing.Point(15, 12);
            this.lblTongHoaDon.Name = "lblTongHoaDon";
            this.lblTongHoaDon.Size = new System.Drawing.Size(126, 23);
            this.lblTongHoaDon.TabIndex = 0;
            this.lblTongHoaDon.Text = "Tổng Hóa Đơn";
            // 
            // lblGiaTriHoaDon
            // 
            this.lblGiaTriHoaDon.AutoSize = true;
            this.lblGiaTriHoaDon.Font = new System.Drawing.Font("Segoe UI Black", 22.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriHoaDon.ForeColor = System.Drawing.Color.White;
            this.lblGiaTriHoaDon.Location = new System.Drawing.Point(15, 42);
            this.lblGiaTriHoaDon.Name = "lblGiaTriHoaDon";
            this.lblGiaTriHoaDon.Size = new System.Drawing.Size(75, 50);
            this.lblGiaTriHoaDon.TabIndex = 1;
            this.lblGiaTriHoaDon.Text = "--đ";
            // 
            // lblMoTaGiaTri
            // 
            this.lblMoTaGiaTri.AutoSize = true;
            this.lblMoTaGiaTri.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.lblMoTaGiaTri.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaGiaTri.ForeColor = System.Drawing.Color.White;
            this.lblMoTaGiaTri.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaGiaTri.Name = "lblMoTaGiaTri";
            this.lblMoTaGiaTri.Size = new System.Drawing.Size(139, 20);
            this.lblMoTaGiaTri.TabIndex = 2;
            this.lblMoTaGiaTri.Text = "Hóa Đơn Trong Kỳ";
            // 
            // lblSanPhamDaBan
            // 
            this.lblSanPhamDaBan.AutoSize = true;
            this.lblSanPhamDaBan.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSanPhamDaBan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSanPhamDaBan.Location = new System.Drawing.Point(15, 12);
            this.lblSanPhamDaBan.Name = "lblSanPhamDaBan";
            this.lblSanPhamDaBan.Size = new System.Drawing.Size(154, 23);
            this.lblSanPhamDaBan.TabIndex = 1;
            this.lblSanPhamDaBan.Text = "Sản Phẩm Đã Bán";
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
            this.lblTongSoLuongSanPham.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblTongSoLuongSanPham.Location = new System.Drawing.Point(15, 90);
            this.lblTongSoLuongSanPham.Name = "lblTongSoLuongSanPham";
            this.lblTongSoLuongSanPham.Size = new System.Drawing.Size(229, 25);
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
            this.lblDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(36)))), ((int)(((byte)(95)))));
            this.lblDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 12);
            this.lblDoanhThuBinhQuan.Name = "lblDoanhThuBinhQuan";
            this.lblDoanhThuBinhQuan.Size = new System.Drawing.Size(187, 23);
            this.lblDoanhThuBinhQuan.TabIndex = 2;
            this.lblDoanhThuBinhQuan.Text = "Doanh Thu Bình Quân";
            // 
            // lblMoTaDoanhThuBinhQuan
            // 
            this.lblMoTaDoanhThuBinhQuan.AutoSize = true;
            this.lblMoTaDoanhThuBinhQuan.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMoTaDoanhThuBinhQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(119)))), ((int)(((byte)(117)))), ((int)(((byte)(128)))));
            this.lblMoTaDoanhThuBinhQuan.Location = new System.Drawing.Point(15, 90);
            this.lblMoTaDoanhThuBinhQuan.Name = "lblMoTaDoanhThuBinhQuan";
            this.lblMoTaDoanhThuBinhQuan.Size = new System.Drawing.Size(160, 20);
            this.lblMoTaDoanhThuBinhQuan.TabIndex = 3;
            this.lblMoTaDoanhThuBinhQuan.Text = "Doanh Thu/ Hóa Đơn";
            // 
            // frmThongKe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.pnlDoanhThuBinhQuan);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panelHoaDon);
            this.Controls.Add(this.pnlDoanhThu);
            this.Controls.Add(this.pnlDuongKe);
            this.Controls.Add(this.lblMoTa);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(86)))), ((int)(((byte)(160)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "frmThongKe";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Thống Kê Bán Hàng";
            this.pnlDoanhThu.ResumeLayout(false);
            this.pnlDoanhThu.PerformLayout();
            this.panelHoaDon.ResumeLayout(false);
            this.panelHoaDon.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlDoanhThuBinhQuan.ResumeLayout(false);
            this.pnlDoanhThuBinhQuan.PerformLayout();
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
        private System.Windows.Forms.Panel panelHoaDon;
        private System.Windows.Forms.Panel panel2;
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
    }
}