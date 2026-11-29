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

            lblNguoiDung.Text = "Xin chào, " + Session.TenDangNhap;

            // Kiểm tra vai trò
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            // Tất cả vai trò đều nhìn thấy các nút
            btnTaiKhoan.Visible = true;
            btnNhanVien.Visible = true;

            // Cho phép bấm để chương trình kiểm tra quyền
            btnTaiKhoan.Enabled = true;
            btnNhanVien.Enabled = true;
        }

        private void MoFormTrongPanel(Form formCon)
        {
            // 1. Đóng Form con đang mở
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
                formDangMo = null;
            }

            // 2. Ẩn các Control của Trang chủ
            foreach (Control control in controlsTrangChu)
            {
                control.Visible = false;
            }

            // 3. Lưu kích thước thiết kế ban đầu
            Size kichThuocGoc = formCon.ClientSize;

            // 4. Cấu hình Form con
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            // 5. Bật thanh cuộn khi nội dung lớn hơn vùng hiển thị
            formCon.AutoScroll = true;
            formCon.AutoScrollMinSize = kichThuocGoc;

            // 6. Thêm Form vào Panel
            formDangMo = formCon;
            pnlTrangChu.Controls.Add(formCon);

            formCon.Show();
            formCon.BringToFront();
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!Session.LaAdmin)
            {
                MessageBox.Show(
                    "Bạn không có quyền quản lý tài khoản!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MoFormTrongPanel(new frmTaiKhoan());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (!Session.LaAdmin)
            {
                MessageBox.Show(
                    "Bạn không có quyền quản lý nhân viên!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
        // Quản lý Kho
        private void btnKho_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new VinMart.GUI.Kho.frmKho());
        }

        // Quản lý Bán hàng
        private void btnBanHang_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new VinMart.GUI.BanHang.frmBanHang());
        }

        // Quản lý Khách hàng
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new VinMart.GUI.KhachHang.frmKhachHang());
        }

        // Quản lý Hóa đơn
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new VinMart.GUI.HoaDon.frmHoaDon());
        }

        // Thống kê
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            MoFormTrongPanel(new VinMart.GUI.ThongKe.frmThongKe());
        }
    }
}
