using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VinMart.GUI.NhanVien;
using VinMart.GUI.TaiKhoan;
using VinMart.Helpers;
using VinMart.GUI.DanhMuc;
using VinMart.GUI.SanPham;

namespace VinMart
{
    public partial class frmMain : Form
    {
        private Form formDangMo = null;
        private readonly List<Control> controlsTrangChu = new List<Control>();

        public frmMain()
        {
            InitializeComponent();
            foreach (Control control in pnlTrangChu.Controls)
            {
                controlsTrangChu.Add(control);
            }

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            // Chỉ cho người đã đăng nhập sử dụng
            if (!Session.DaDangNhap)
            {
                MessageBox.Show(
                    "Bạn chưa đăng nhập!",
                    "Thông báo");

                this.Close();
                return;
            }

            // Kiểm tra vai trò
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            bool laAdmin = Session.LaAdmin;

            // Chỉ Admin được quản lý tài khoản, nhân viên
            btnTaiKhoan.Visible = laAdmin;
            btnNhanVien.Visible = laAdmin;
        }

        private void MoFormTrongPanel(Form formCon)
        {
            // Đóng Form con đang mở
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            // Ẩn các Control Tổng quan trong pnlTrangChu
            foreach (Control control in pnlTrangChu.Controls)
            {
                control.Visible = false;
            }

            // Cấu hình Form con
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            // Thêm vào đúng Panel bên phải menu
            formDangMo = formCon;
            pnlTrangChu.Controls.Add(formCon);

            formCon.Show();
            formCon.BringToFront();
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền
            if (!Session.LaAdmin)
            {
                MessageBox.Show("Bạn không có quyền quản lý tài khoản!");
                return;
            }

            // Mở Form tài khoản trong Panel
            MoFormTrongPanel(new frmTaiKhoan());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (!Session.LaAdmin)
            {
                MessageBox.Show("Bạn không có quyền quản lý nhân viên!");
                return;
            }

            MoFormTrongPanel(new frmNhanVien());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                // Xóa phiên đăng nhập
                Session.DangXuat();

                // Đóng frmMain
                this.Close();
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            // Đóng Form con đang hiển thị
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            // Hiện lại các Control Tổng quan
            foreach (Control control in pnlTrangChu.Controls)
            {
                control.Visible = true;
            }
        }
        private void btnDanhMuc_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new frmDanhMuc());
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new frmSanPham());
        }

    }
}
