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

namespace VinMart.GUI.ThongKe
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
            BoGocPanel(pnlDoanhThu, 15);
            BoGocPanel(pnlHoaDon, 15);
            BoGocPanel(pnlSanPhamDaBan, 15);
            BoGocPanel(pnlDoanhThuBinhQuan, 15);

            BoGocPanel(pnlBieuDoDoanhThu, 15);
            BoGocPanel(pnlBieuDoSanPham, 15);
        }
        private void BoGocPanel(Panel panel, int banKinh)
        {
            Action capNhat = () =>
            {
                if (panel.Width <= 0 || panel.Height <= 0)
                    return;

                int r = Math.Min(banKinh, Math.Min(panel.Width, panel.Height) / 2);

                GraphicsPath path = new GraphicsPath();

                path.AddArc(0, 0, r * 2, r * 2, 180, 90);
                path.AddArc(panel.Width - r * 2, 0, r * 2, r * 2, 270, 90);
                path.AddArc(panel.Width - r * 2, panel.Height - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(0, panel.Height - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();

                Region vungCu = panel.Region;
                panel.Region = new Region(path);

                if (vungCu != null)
                    vungCu.Dispose();

                path.Dispose();
            };

            panel.Resize += (s, e) => capNhat();
            capNhat();
        }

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

        private void frmThongKe_Load(object sender, EventArgs e)
        {

        }
    }
}
