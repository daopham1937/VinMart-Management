using System;
using System.Windows.Forms;
using VinMart.BUS;
using VinMart.DAL;
using VinMart.Models;
using SanPhamModel = VinMart.Models.SanPham;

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
            cboPhuongThucTT.Items.Clear();
            cboPhuongThucTT.Items.Add("Tiền mặt");
            cboPhuongThucTT.Items.Add("Chuyển khoản");

            cboPhuongThucTT.SelectedIndex = 0;
        }

        // Hiển thị danh sách sản phẩm
        private void TaiDanhSachSanPham()
        {
            dgvSanPham.AutoGenerateColumns = true;

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource =
                banHangBUS.LayDanhSachSanPham();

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
        private void HienThiGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = banHangBUS.LayGioHang();

            dgvGioHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvGioHang.ReadOnly = true;
            dgvGioHang.AllowUserToAddRows = false;

            label3.Text = "Tổng tiền: " +
                banHangBUS.TinhTongTien().ToString("N0") + " đ";
        }
        private void btnThemGio_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            SanPhamModel sanPham =
                dgvSanPham.CurrentRow.DataBoundItem as SanPhamModel;

            int soLuong = (int)nudSoLuong.Value;

            try
            {
                banHangBUS.ThemVaoGio(sanPham, soLuong);

                HienThiGioHang();

                nudSoLuong.Value = 0;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnXoaGio_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            ChiTietHoaDon chiTiet =
                dgvGioHang.CurrentRow.DataBoundItem as ChiTietHoaDon;

            if (chiTiet == null)
            {
                MessageBox.Show("Không thể xác định sản phẩm cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.No)
            {
                return;
            }

            try
            {
                banHangBUS.XoaKhoiGio(chiTiet.MaSanPham);

                HienThiGioHang();

                dgvGioHang.ClearSelection();
                dgvGioHang.CurrentCell = null;

                MessageBox.Show("Đã xóa sản phẩm khỏi giỏ hàng!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text;

            var ketQua = banHangBUS.TimKiemSanPham(tuKhoa);

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource = ketQua;

            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;

            if (ketQua.Count == 0)
            {
                MessageBox.Show(
                    "Không tìm thấy sản phẩm phù hợp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }


        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra giỏ hàng
            if (banHangBUS.LayGioHang().Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng đang trống! Vui lòng thêm sản phẩm.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // 2. Kiểm tra phương thức thanh toán
            if (cboPhuongThucTT.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán!");
                return;
            }

            string phuongThucTT = cboPhuongThucTT.SelectedItem.ToString();

            // 3. Tính tổng tiền
            decimal tongTien = banHangBUS.TinhTongTien();

            // 4. Hiển thị hộp thoại xác nhận
            DialogResult ketQua = MessageBox.Show(
                "Tổng tiền: " + tongTien.ToString("N0") + " đ\n" +
                "Phương thức thanh toán: " + phuongThucTT + "\n\n" +
                "Bạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua == DialogResult.Yes)
            {
                MessageBox.Show(
                    "Đã xác nhận thông tin.\n" +
                    "Chức năng lưu hóa đơn đang chờ kết nối tài khoản nhân viên.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}