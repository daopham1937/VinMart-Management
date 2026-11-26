using System;
using System.Windows.Forms;
using VinMart.BUS;
using VinMart.Models;
using VinMart.Helpers;
using SanPhamModel = VinMart.Models.SanPham;

namespace VinMart.GUI.BanHang
{
    public partial class frmBanHang : Form
    {
        private readonly BanHangBUS banHangBUS =
            new BanHangBUS();

        public frmBanHang()
        {
            InitializeComponent();
        }

        // 1. Khởi tạo Form
        private void frmBanHang_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachSanPham();
                HienThiGioHang();

                cboPhuongThucTT.Items.Clear();
                cboPhuongThucTT.Items.Add("Tiền mặt");
                cboPhuongThucTT.Items.Add("Chuyển khoản");
                cboPhuongThucTT.SelectedIndex = 0;

                nudSoLuong.Minimum = 0;
                nudSoLuong.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu: " + ex.Message);
            }
        }

        // 2. Cấu hình bảng sản phẩm
        private void CauHinhBangSanPham()
        {
            dgvSanPham.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvSanPham.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvSanPham.MultiSelect = false;
            dgvSanPham.ReadOnly = true;
            dgvSanPham.AllowUserToAddRows = false;

            if (dgvSanPham.Columns["MaSP"] != null)
                dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";

            if (dgvSanPham.Columns["TenSP"] != null)
                dgvSanPham.Columns["TenSP"].HeaderText =
                    "Tên sản phẩm";

            if (dgvSanPham.Columns["DonGia"] != null)
            {
                dgvSanPham.Columns["DonGia"].HeaderText =
                    "Đơn giá";

                dgvSanPham.Columns["DonGia"]
                    .DefaultCellStyle.Format = "N0";
            }

            if (dgvSanPham.Columns["SoLuongTon"] != null)
                dgvSanPham.Columns["SoLuongTon"].HeaderText =
                    "Tồn kho";

            if (dgvSanPham.Columns["MaDM"] != null)
                dgvSanPham.Columns["MaDM"].Visible = false;

            if (dgvSanPham.Columns["TrangThai"] != null)
                dgvSanPham.Columns["TrangThai"].Visible = false;

            if (dgvSanPham.Columns["DonViTinh"] != null)
                dgvSanPham.Columns["DonViTinh"].Visible = false;
        }

        // 3. Tải danh sách sản phẩm
        private void TaiDanhSachSanPham()
        {
            dgvSanPham.AutoGenerateColumns = true;

            dgvSanPham.DataSource = null;
            dgvSanPham.DataSource =
                banHangBUS.LayDanhSachSanPham();

            CauHinhBangSanPham();

            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
        }

        private void frmBanHang_Shown(object sender, EventArgs e)
        {
            dgvSanPham.ClearSelection();
            dgvSanPham.CurrentCell = null;
        }

        // 4. Hiển thị giỏ hàng
        private void HienThiGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = banHangBUS.LayGioHang();

            dgvGioHang.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvGioHang.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvGioHang.MultiSelect = false;
            dgvGioHang.ReadOnly = true;
            dgvGioHang.AllowUserToAddRows = false;

            if (dgvGioHang.Columns["MaSanPham"] != null)
                dgvGioHang.Columns["MaSanPham"].HeaderText =
                    "Mã SP";

            if (dgvGioHang.Columns["TenSanPham"] != null)
                dgvGioHang.Columns["TenSanPham"].HeaderText =
                    "Tên sản phẩm";

            if (dgvGioHang.Columns["SoLuong"] != null)
                dgvGioHang.Columns["SoLuong"].HeaderText =
                    "Số lượng";

            if (dgvGioHang.Columns["DonGia"] != null)
            {
                dgvGioHang.Columns["DonGia"].HeaderText =
                    "Đơn giá";

                dgvGioHang.Columns["DonGia"]
                    .DefaultCellStyle.Format = "N0";
            }

            if (dgvGioHang.Columns["ThanhTien"] != null)
            {
                dgvGioHang.Columns["ThanhTien"].HeaderText =
                    "Thành tiền";

                dgvGioHang.Columns["ThanhTien"]
                    .DefaultCellStyle.Format = "N0";
            }

            lblTongTien.Text = "Tổng tiền: " +
                banHangBUS.TinhTongTien().ToString("N0") + " đ";

            dgvGioHang.ClearSelection();
            dgvGioHang.CurrentCell = null;
        }

        // 5. Thêm sản phẩm vào giỏ
        private void btnThemGio_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            SanPhamModel sanPham =
                dgvSanPham.CurrentRow.DataBoundItem
                as SanPhamModel;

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

        // 6. Xóa sản phẩm khỏi giỏ
        private void btnXoaGio_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            ChiTietHoaDon chiTiet =
                dgvGioHang.CurrentRow.DataBoundItem
                as ChiTietHoaDon;

            if (chiTiet == null)
            {
                MessageBox.Show(
                    "Không thể xác định sản phẩm cần xóa!");
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc muốn xóa sản phẩm này khỏi giỏ hàng?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                banHangBUS.XoaKhoiGio(chiTiet.MaSanPham);
                HienThiGioHang();

                MessageBox.Show(
                    "Đã xóa sản phẩm khỏi giỏ hàng!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 7. Tìm kiếm sản phẩm
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                var ketQua = banHangBUS.TimKiemSanPham(
                    txtTimKiem.Text);

                dgvSanPham.DataSource = null;
                dgvSanPham.DataSource = ketQua;

                CauHinhBangSanPham();

                dgvSanPham.ClearSelection();
                dgvSanPham.CurrentCell = null;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy sản phẩm phù hợp!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 8. Thanh toán
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (banHangBUS.LayGioHang().Count == 0)
            {
                MessageBox.Show(
                    "Giỏ hàng đang trống! Vui lòng thêm sản phẩm.");
                return;
            }

            if (cboPhuongThucTT.SelectedItem == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn phương thức thanh toán!");
                return;
            }

            if (!Session.DaDangNhap || Session.MaNV <= 0)
            {
                MessageBox.Show(
                    "Vui lòng đăng nhập trước khi thanh toán!");
                return;
            }

            string phuongThucTT =
                cboPhuongThucTT.SelectedItem.ToString();

            decimal tongTien = banHangBUS.TinhTongTien();

            DialogResult ketQua = MessageBox.Show(
                "Tổng tiền: " + tongTien.ToString("N0") + " đ\n" +
                "Phương thức thanh toán: " + phuongThucTT +
                "\n\nBạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            int maHD;

            try
            {
                maHD = banHangBUS.ThanhToan(
                    Session.MaNV, phuongThucTT);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể hoàn tất thanh toán!\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Thanh toán thành công!\n" +
                "Mã hóa đơn: " + maHD + "\n" +
                "Tổng tiền: " + tongTien.ToString("N0") + " đ",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            try
            {
                HienThiGioHang();

                txtTimKiem.Clear();
                nudSoLuong.Value = 0;

                TaiDanhSachSanPham();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hóa đơn đã được lưu nhưng chưa thể " +
                    "làm mới giao diện.\n" + ex.Message);
            }
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }
    }
}
