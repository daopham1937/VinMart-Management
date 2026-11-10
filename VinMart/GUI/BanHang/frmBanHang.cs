using System;
using System.Windows.Forms;
using VinMart.BUS;

namespace VinMart.GUI.BanHang
{
    public partial class frmBanHang : Form
    {
        // Tạo đối tượng xử lý nghiệp vụ bán hàng
        private BanHangBUS banHangBUS = new BanHangBUS();

        // Hàm khởi tạo Form
        public frmBanHang()
        {
            InitializeComponent();
        }

        // Chạy khi Form được tải
        private void frmBanHang_Load(object sender, EventArgs e)
        {
            TaiDanhSachSanPham();
        }

        // Hiển thị danh sách sản phẩm
        private void TaiDanhSachSanPham()
        {
            dgvSanPham.AutoGenerateColumns = true;

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource =
                banHangBUS.LaySanPhamMau();

            dgvSanPham.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSanPham.ReadOnly = true;
            dgvSanPham.AllowUserToAddRows = false;
        }

        // Bỏ chọn sản phẩm khi Form vừa hiển thị
        private void frmBanHang_Shown(object sender, EventArgs e)
        {
            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
        }
    }
}