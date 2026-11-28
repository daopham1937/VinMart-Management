
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

using VinMart.BUS;

namespace VinMart.GUI.ThongKe
{
    public partial class frmThongKe : Form
    {
        private readonly ThongKeBUS thongKeBUS = new ThongKeBUS();

        private readonly CultureInfo vanHoa =
            new CultureInfo("vi-VN");

        public frmThongKe()
        {
            InitializeComponent();

            KhoiTaoGiaoDien();
        }

        // =========================
        // 1. KHOI TAO GIAO DIEN
        // =========================

        private void KhoiTaoGiaoDien()
        {
            BoGocPanel(pnlDoanhThu, 15);
            BoGocPanel(pnlHoaDon, 15);
            BoGocPanel(pnlSanPhamDaBan, 15);
            BoGocPanel(pnlDoanhThuBinhQuan, 15);

            BoGocPanel(pnlBieuDoDoanhThu, 15);
            BoGocPanel(pnlBieuDoSanPham, 15);

            HienThiThongKeMacDinh();

            KhoiTaoBieuDoDoanhThu();
            KhoiTaoBieuDoSanPham();
        }

        private void BoGocPanel(Panel panel, int banKinh)
        {
            Action capNhat = () =>
            {
                if (panel.Width <= 0 || panel.Height <= 0)
                    return;

                int r = Math.Min(
                    banKinh,
                    Math.Min(panel.Width, panel.Height) / 2
                );

                if (r <= 0)
                    return;

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddArc(0, 0, r * 2, r * 2, 180, 90);

                    path.AddArc(
                        panel.Width - r * 2,
                        0,
                        r * 2,
                        r * 2,
                        270,
                        90
                    );

                    path.AddArc(
                        panel.Width - r * 2,
                        panel.Height - r * 2,
                        r * 2,
                        r * 2,
                        0,
                        90
                    );

                    path.AddArc(
                        0,
                        panel.Height - r * 2,
                        r * 2,
                        r * 2,
                        90,
                        90
                    );

                    path.CloseFigure();

                    Region vungMoi = new Region(path);
                    Region vungCu = panel.Region;

                    panel.Region = vungMoi;

                    if (vungCu != null)
                        vungCu.Dispose();
                }
            };

            panel.Resize += (s, e) => capNhat();

            capNhat();
        }

        // =========================
        // 2. TAI DU LIEU THONG KE
        // =========================

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            TaiThongKe();
        }

        private void TaiThongKe()
        {
            try
            {
                TaiThongKeTongQuan();
                TaiDuLieuBieuDoDoanhThu();
                TaiDuLieuBieuDoSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu thống kê.\n\n" +
                    "Nguyên nhân: " + ex.Message,
                    "Lỗi thống kê",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================
        // 3. THONG KE TONG QUAN
        // =========================

        private void TaiThongKeTongQuan()
        {
            DataTable dt = thongKeBUS.LayThongKeTongQuan();

            if (dt == null || dt.Rows.Count == 0)
            {
                HienThiThongKeMacDinh();
                return;
            }

            DataRow row = dt.Rows[0];

            decimal tongDoanhThu =
                LaySoThuc(row, "TongDoanhThu");

            long tongHoaDon =
                LaySoNguyen(row, "TongHoaDon");

            long tongSanPham =
                LaySoNguyen(row, "TongSanPhamDaBan");

            decimal doanhThuBinhQuan =
                LaySoThuc(row, "DoanhThuBinhQuan");

            lblGiaTriDoanhThu.Text =
                tongDoanhThu.ToString("N0", vanHoa) + " đ";

            lblGiaTriHoaDon.Text =
                tongHoaDon.ToString("N0", vanHoa);

            lblGiaTriSanPham.Text =
                tongSanPham.ToString("N0", vanHoa);

            lblGiaTriDoanhThuBinhQuan.Text =
                doanhThuBinhQuan.ToString("N0", vanHoa) + " đ";
        }

        private void HienThiThongKeMacDinh()
        {
            lblGiaTriDoanhThu.Text = "0 đ";
            lblGiaTriHoaDon.Text = "0";
            lblGiaTriSanPham.Text = "0";
            lblGiaTriDoanhThuBinhQuan.Text = "0 đ";
        }

        private decimal LaySoThuc(DataRow row, string tenCot)
        {
            if (row == null || row.IsNull(tenCot))
                return 0;

            return Convert.ToDecimal(row[tenCot]);
        }

        private long LaySoNguyen(DataRow row, string tenCot)
        {
            if (row == null || row.IsNull(tenCot))
                return 0;

            return Convert.ToInt64(row[tenCot]);
        }

        // =========================
        // 4. BIEU DO DOANH THU
        // =========================

        private void KhoiTaoBieuDoDoanhThu()
        {
            chartDoanhThu.Series.Clear();

            if (chartDoanhThu.ChartAreas.Count == 0)
            {
                chartDoanhThu.ChartAreas.Add("ChartArea1");
            }

            ChartArea khuVuc = chartDoanhThu.ChartAreas[0];

            khuVuc.Visible = true;

            khuVuc.AxisX.Title = "Ngày";
            khuVuc.AxisY.Title = "Doanh thu";

            khuVuc.AxisX.LabelStyle.Format = "dd/MM";
            khuVuc.AxisX.LabelStyle.Angle = -45;

            khuVuc.AxisY.LabelStyle.Format = "N0";

            khuVuc.AxisX.MajorGrid.Enabled = false;
            khuVuc.AxisY.MajorGrid.Enabled = true;

            Series series = new Series("DoanhThu");

            series.ChartType = SeriesChartType.Line;
            series.ChartArea = khuVuc.Name;

            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 7;

            series.IsValueShownAsLabel = false;
            series.XValueType = ChartValueType.DateTime;

            chartDoanhThu.Series.Add(series);

            chartDoanhThu.Legends.Clear();
        }

        private void TaiDuLieuBieuDoDoanhThu()
        {
            DataTable dt = thongKeBUS.LayDoanhThuTheoNgay();

            Series series = chartDoanhThu.Series["DoanhThu"];

            series.Points.Clear();

            if (dt == null || dt.Rows.Count == 0)
            {
                chartDoanhThu.Invalidate();
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row.IsNull("Ngay") || row.IsNull("DoanhThu"))
                    continue;

                DateTime ngay =
                    Convert.ToDateTime(row["Ngay"]);

                decimal doanhThu =
                    Convert.ToDecimal(row["DoanhThu"]);

                series.Points.AddXY(
                    ngay.ToOADate(),
                    Convert.ToDouble(doanhThu)
                );
            }

            chartDoanhThu.Invalidate();
        }

        // =========================
        // 5. BIEU DO TOP 10 SAN PHAM
        // =========================

        private void KhoiTaoBieuDoSanPham()
        {
            chartSanPham.Series.Clear();

            if (chartSanPham.ChartAreas.Count == 0)
            {
                chartSanPham.ChartAreas.Add("ChartArea1");
            }

            foreach (ChartArea area in chartSanPham.ChartAreas)
            {
                area.Visible = true;
            }

            ChartArea khuVuc = chartSanPham.ChartAreas[0];

            khuVuc.AxisX.Title = "Số lượng đã bán";
            khuVuc.AxisY.Title = "Sản phẩm";

            khuVuc.AxisX.LabelStyle.Format = "N0";

            khuVuc.AxisY.Interval = 1;
            khuVuc.AxisY.IsReversed = true;

            khuVuc.AxisY.MajorGrid.Enabled = false;

            Series series = new Series("SanPhamDaBan");

            series.ChartType = SeriesChartType.Bar;
            series.ChartArea = khuVuc.Name;

            series.IsValueShownAsLabel = true;
            series.LabelFormat = "N0";

            chartSanPham.Series.Add(series);

            chartSanPham.Legends.Clear();
        }

        private void TaiDuLieuBieuDoSanPham()
        {
            DataTable dt = thongKeBUS.LayTop10SanPham();

            Series series = chartSanPham.Series["SanPhamDaBan"];

            series.Points.Clear();

            if (dt == null || dt.Rows.Count == 0)
            {
                chartSanPham.Invalidate();
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                if (row.IsNull("TenSP") ||
                    row.IsNull("SoLuongDaBan"))
                {
                    continue;
                }

                string tenSanPham =
                    Convert.ToString(row["TenSP"]);

                long soLuong =
                    Convert.ToInt64(row["SoLuongDaBan"]);

                series.Points.AddXY(
                    tenSanPham,
                    soLuong
                );
            }

            chartSanPham.Invalidate();
        }

        // =========================
        // 6. CAC SU KIEN DESIGNER CU
        // =========================

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }

        private void pnlDoanhThu_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblGiaTriDoanhThu_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void chart1_Click(object sender, EventArgs e)
        {
        }

        private void pnlHoaDon_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
