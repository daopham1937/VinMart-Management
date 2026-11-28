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
using VinMart.Helpers;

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

                // Lưu phiên đăng nhập
                Session.DangNhap(taiKhoan);

                MessageBox.Show(
                    "Đăng nhập thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Hide();

                try
                {
                    using (frmMain main = new frmMain())
                    {
                        main.ShowDialog();
                    }
                }
                finally
                {
                    // Xóa phiên đăng nhập cũ
                    Session.DangXuat();

                    // Hiển thị lại màn hình đăng nhập
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();

                    this.Show();
                    txtTenDangNhap.Focus();
                }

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
        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.PasswordChar = '\0';
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


    }
}
