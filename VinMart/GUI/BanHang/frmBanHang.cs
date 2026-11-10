using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VinMart.BUS;

namespace VinMart.GUI.BanHang
{
    public partial class frmBanHang : Form
    {
        public frmBanHang()
        {
            InitializeComponent();
            TaiDanhSachSanPham();
        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {

        }
        private BanHangBUS banHangBUS = new BanHangBUS();

        private void TaiDanhSachSanPham()
        {
            dgvSanPham.AutoGenerateColumns = true;

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = banHangBUS.LaySanPhamMau();

            dgvSanPham.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSanPham.ReadOnly = true;
            dgvSanPham.AllowUserToAddRows = false;
        }

        private void frmBanHang_Shown(object sender, EventArgs e)
        {
            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
        }
    }
}
