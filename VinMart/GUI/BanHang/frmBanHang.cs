using System;
using System.Data;
using System.Windows.Forms;
using VinMart.BUS;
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

            DataRowView row =
                dgvSanPham.CurrentRow.DataBoundItem as DataRowView;

            if (row == null)
            {
                MessageBox.Show("Không đọc được dữ liệu sản phẩm!");
                return;
            }

            SanPhamModel sanPham = new SanPhamModel
            {
                MaSP = Convert.ToInt32(row["MaSP"]),
                TenSP = row["TenSP"].ToString(),
                DonGia = Convert.ToDecimal(row["DonGia"]),
                SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
            };

            int soLuong = (int)nudSoLuong.Value;

            try
            {
                banHangBUS.ThemVaoGio(sanPham, soLuong);

                HienThiGioHang();

                nudSoLuong.Value = nudSoLuong.Minimum;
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

            if (ketQua.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Không tìm thấy sản phẩm phù hợp!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}