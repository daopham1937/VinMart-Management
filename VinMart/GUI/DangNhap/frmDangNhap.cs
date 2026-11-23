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

namespace VinMart.GUI.DangNhap
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");
                txtMatKhau.Focus();
                return;
            }

            try
            {
                // 2. Gọi BUS kiểm tra tài khoản
                TaiKhoanBUS bus = new TaiKhoanBUS();

                DataRow taiKhoan = bus.DangNhap(
                    tenDangNhap, matKhau);

                // 3. Kiểm tra kết quả
                if (taiKhoan == null)
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không đúng, " +
                        "hoặc tài khoản đã bị khóa!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                // 4. Đăng nhập thành công
                MessageBox.Show(
                    "Đăng nhập thành công!\n" +
                    "Xin chào: " + taiKhoan["TenDangNhap"],
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // 5. Mở giao diện chính
                frmMain main = new frmMain();

                this.Hide();
                main.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Có lỗi khi đăng nhập: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


    }
}
