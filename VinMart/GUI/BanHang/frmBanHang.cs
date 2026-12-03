using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VinMart.BUS;
using VinMart.Helpers;
using VinMart.Models;
using SanPhamModel = VinMart.Models.SanPham;

namespace VinMart.GUI.BanHang
{
    public partial class frmBanHang : Form
    {
        private readonly BanHangBUS banHangBUS =
            new BanHangBUS();
        private readonly KhachHangBUS khachHangBUS = new KhachHangBUS();

        public frmBanHang()
        {
            InitializeComponent();
            pnlThemKhachHang.Visible = false;
        }

        // 1. Khởi tạo Form
        private void frmBanHang_Load(object sender, EventArgs e)
        {
            try
            {
                TaiDanhSachSanPham();
                HienThiGioHang();
                TaiDanhSachKhachHang();

                cboPhuongThucTT.Items.Clear();
                cboPhuongThucTT.Items.Add("Tiền mặt");
                cboPhuongThucTT.Items.Add("Chuyển khoản");

                cboPhuongThucTT.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cboPhuongThucTT.SelectedIndex = 0;

                cboKhachHang.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                nudSoLuong.Minimum = 0;
                nudSoLuong.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải dữ liệu: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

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
            // Xác định thông tin khách hàng
            int? maKH = null;
            string tenKhachHang = "Khách lẻ";

            if (!chkKhachLe.Checked)
            {
                if (cboKhachHang.SelectedIndex == -1 ||
                    cboKhachHang.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Vui lòng chọn khách hàng hoặc tích chọn Khách lẻ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    cboKhachHang.Focus();
                    return;
                }

                if (!int.TryParse(
                    Convert.ToString(cboKhachHang.SelectedValue),
                    out int maKhachHang) || maKhachHang <= 0)
                {
                    MessageBox.Show(
                        "Mã khách hàng không hợp lệ!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                maKH = maKhachHang;
                tenKhachHang = cboKhachHang.Text;
            }
            string phuongThucTT =
                cboPhuongThucTT.SelectedItem.ToString();

            decimal tongTien = banHangBUS.TinhTongTien();

            DialogResult ketQua = MessageBox.Show(
                "Khách hàng: " + tenKhachHang + "\n" +
                "Tổng tiền: " + tongTien.ToString("N0") + " đ\n" +
                "Phương thức thanh toán: " + phuongThucTT +
                "\n\nBạn có chắc chắn muốn thanh toán?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (ketQua != DialogResult.Yes)
                return;

            int maHD;

            try
            {
                maHD = banHangBUS.ThanhToan(
                    Session.MaNV, phuongThucTT, maKH);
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
                "Khách hàng: " + tenKhachHang + "\n" +
                "Tổng tiền: " + tongTien.ToString("N0") + " đ",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            try
            {
                LamMoiDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hóa đơn đã được lưu nhưng chưa thể " +
                    "làm mới giao diện.\n" + ex.Message);
            }
        }
        // Tải danh sách khách hàng từ database
        private void TaiDanhSachKhachHang()
        {
            DataTable dt = khachHangBUS.GetAll();

            cboKhachHang.DisplayMember = "HoTen";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.DataSource = dt;

            cboKhachHang.SelectedIndex = -1;
        }

        private void cboKhachHang_SelectedIndexChanged(
    object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedItem is DataRowView row)
            {
                string hoTen = row["HoTen"].ToString();
                string soDienThoai = row["SoDienThoai"].ToString();
                string diaChi = row["DiaChi"].ToString();

                lblHoTenKH.Text = "Họ tên: " + hoTen;

                lblSDTKH.Text = "SĐT: " +
                    (string.IsNullOrWhiteSpace(soDienThoai)
                        ? "---" : soDienThoai);

                lblDiaChiKH.Text = "Địa chỉ: " +
                    (string.IsNullOrWhiteSpace(diaChi)
                        ? "---" : diaChi);
            }
            else
            {
                lblHoTenKH.Text = chkKhachLe.Checked
                    ? "Họ tên: Khách lẻ"
                    : "Họ tên: ---";

                lblSDTKH.Text = "SĐT: ---";
                lblDiaChiKH.Text = "Địa chỉ: ---";
            }
        }

        private void btnTimKhachHang_Click(object sender, EventArgs e)
        {
            string soDienThoai = txtTimSDT.Text.Trim();

            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(soDienThoai))
            {
                MessageBox.Show(
                    "Bạn hãy nhập số điện thoại khách hàng!");

                txtTimSDT.Focus();
                return;
            }

            try
            {
                // 2. Tìm kiếm khách hàng từ database
                DataTable dt = khachHangBUS.Search(soDienThoai);

                // 3. Kiểm tra số điện thoại chính xác
                foreach (DataRow row in dt.Rows)
                {
                    if (row["SoDienThoai"].ToString() == soDienThoai)
                    {
                        int maKH = Convert.ToInt32(row["MaKH"]);

                        // Tự động chọn khách hàng trong ComboBox
                        cboKhachHang.SelectedValue = maKH;

                        // Nếu danh sách chưa có khách hàng này
                        if (cboKhachHang.SelectedIndex == -1)
                        {
                            TaiDanhSachKhachHang();
                            cboKhachHang.SelectedValue = maKH;
                        }

                        if (cboKhachHang.SelectedIndex != -1)
                        {
                            return;
                        }
                    }
                }

                // 4. Không tìm thấy khách hàng
                cboKhachHang.SelectedIndex = -1;

                MessageBox.Show(
                    "Không tìm thấy khách hàng có số điện thoại này!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtTimSDT.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm khách hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkKhachLe_CheckedChanged(object sender, EventArgs e)
        {
            if (chkKhachLe.Checked == true)
            {
                // Xóa thông tin khách hàng đang chọn
                cboKhachHang.SelectedIndex = -1;
                txtTimSDT.Clear();

                // Vô hiệu hóa các chức năng khách hàng
                cboKhachHang.Enabled = false;
                txtTimSDT.Enabled = false;
                btnTimKhachHang.Enabled = false;
                btnThemKhachHang.Enabled = false;

                // Hiển thị thông tin khách lẻ
                lblHoTenKH.Text = "Họ tên: Khách lẻ";
                lblSDTKH.Text = "SĐT: ---";
                lblDiaChiKH.Text = "Địa chỉ: ---";
            }
            else
            {
                // Kích hoạt lại các chức năng khách hàng
                cboKhachHang.Enabled = true;
                txtTimSDT.Enabled = true;
                btnTimKhachHang.Enabled = true;
                btnThemKhachHang.Enabled = true;

                // Đặt lại thông tin khách hàng
                cboKhachHang.SelectedIndex = -1;

                lblHoTenKH.Text = "Họ tên: ---";
                lblSDTKH.Text = "SĐT: ---";
                lblDiaChiKH.Text = "Địa chỉ: ---";
            }
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            // Xóa dữ liệu nhập trước đó
            txtHoTenKH.Clear();
            txtSDTKH.Clear();
            txtDiaChiKH.Clear();

            // Lấy số điện thoại từ ô tìm kiếm
            txtSDTKH.Text = txtTimSDT.Text.Trim();

            // Đưa Panel ra giữa form
            pnlThemKhachHang.Location = new Point(
                (this.ClientSize.Width - pnlThemKhachHang.Width) / 2,
                (this.ClientSize.Height - pnlThemKhachHang.Height) / 2
            );

            // Hiển thị Panel
            pnlThemKhachHang.Visible = true;
            pnlThemKhachHang.BringToFront();

            // Tạm khóa giao diện bán hàng phía sau
            tlpBanHang.Enabled = false;

            txtHoTenKH.Focus();
        }

        private void btnHuyThemKH_Click(object sender, EventArgs e)
        {
            txtHoTenKH.Clear();
            txtSDTKH.Clear();
            txtDiaChiKH.Clear();

            pnlThemKhachHang.Visible = false;

            // Mở khóa giao diện bán hàng
            tlpBanHang.Enabled = true;
        }

        private void btnLuuKhachHang_Click(
                object sender, EventArgs e)
        {
            string hoTen = txtHoTenKH.Text.Trim();
            string soDienThoai = txtSDTKH.Text.Trim();
            string diaChi = txtDiaChiKH.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show(
                    "Bạn hãy nhập họ tên khách hàng!");

                txtHoTenKH.Focus();
                return;
            }

            // 1. Kiểm tra và lưu khách hàng
            try
            {
                if (!string.IsNullOrWhiteSpace(soDienThoai))
                {
                    DataTable dt =
                        khachHangBUS.Search(soDienThoai);

                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["SoDienThoai"].ToString()
                            == soDienThoai)
                        {
                            MessageBox.Show(
                                "Số điện thoại này đã tồn tại!");

                            txtSDTKH.Focus();
                            return;
                        }
                    }
                }

                bool ketQua = khachHangBUS.Insert(
                    hoTen, soDienThoai, diaChi);

                if (!ketQua)
                {
                    MessageBox.Show(
                        "Thêm khách hàng thất bại!");
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm khách hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // 2. Đóng Panel sau khi lưu thành công
            pnlThemKhachHang.Visible = false;
            tlpBanHang.Enabled = true;

            txtHoTenKH.Clear();
            txtSDTKH.Clear();
            txtDiaChiKH.Clear();
            txtTimSDT.Clear();

            // 3. Tải lại danh sách khách hàng
            try
            {
                TaiDanhSachKhachHang();

                if (!string.IsNullOrWhiteSpace(soDienThoai))
                {
                    foreach (DataRowView row in cboKhachHang.Items)
                    {
                        if (row["SoDienThoai"].ToString()
                            == soDienThoai)
                        {
                            cboKhachHang.SelectedValue =
                                row["MaKH"];

                            break;
                        }
                    }
                }

                MessageBox.Show(
                    "Thêm khách hàng thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Khách hàng đã được lưu nhưng chưa thể " +
                    "tải lại danh sách.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
        private void LamMoiDonHang()
        {
            // 1. Xóa toàn bộ giỏ hàng
            banHangBUS.LamMoiGioHang();
            HienThiGioHang();

            // 2. Đặt lại thông tin sản phẩm
            txtTimKiem.Clear();
            nudSoLuong.Value = 0;

            // 3. Đặt lại thông tin khách hàng
            chkKhachLe.Checked = false;
            cboKhachHang.SelectedIndex = -1;
            txtTimSDT.Clear();

            lblHoTenKH.Text = "Họ tên: ---";
            lblSDTKH.Text = "SĐT: ---";
            lblDiaChiKH.Text = "Địa chỉ: ---";

            // 4. Đặt lại phương thức thanh toán
            cboPhuongThucTT.SelectedIndex = 0;

            // 5. Tải lại danh sách sản phẩm
            TaiDanhSachSanPham();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Kiểm tra giỏ hàng có sản phẩm hay không
            if (banHangBUS.LayGioHang().Count > 0)
            {
                DialogResult ketQua = MessageBox.Show(
                    "Giỏ hàng đang có sản phẩm.\n" +
                    "Bạn có chắc chắn muốn làm mới đơn hàng không?",
                    "Xác nhận làm mới",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (ketQua != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                LamMoiDonHang();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi làm mới đơn hàng: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
