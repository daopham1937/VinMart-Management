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

namespace VinMart.GUI.TaiKhoan
{
    public partial class frmTaiKhoan : Form
    {
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        private readonly TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        private void TaiDanhSachTaiKhoan()
        {
            try
            {
                DataTable dt = taiKhoanBUS.LayDanhSachTaiKhoan();

                dgvTaiKhoan.AutoGenerateColumns = true;
                dgvTaiKhoan.DataSource = dt;

                // Đặt tên cột hiển thị
                dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
                dgvTaiKhoan.Columns["MaNV"].HeaderText = "Mã NV";
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên";
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
                dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng thái";

                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách tài khoản!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            TaiDanhSachTaiKhoan();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            TaiDanhSachTaiKhoan();
        }


    }
}
