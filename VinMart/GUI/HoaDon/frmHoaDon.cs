using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VinMart.BUS;

namespace VinMart.GUI.HoaDon
{
    public partial class frmHoaDon : Form
    {
        private readonly HoaDonBUS hoaDonBUS
           = new HoaDonBUS();

        public frmHoaDon()
        {
            InitializeComponent();
        }

        // 1. Tải danh sách hóa đơn
        private void TaiDanhSachHoaDon()
        {
            try
            {
                HienThiDanhSach(
                    hoaDonBUS.LayDanhSachHoaDon());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hóa đơn: " + ex.Message);
            }
        }

        // 2. Hiển thị và định dạng danh sách
        private void HienThiDanhSach(DataTable dt)
        {
            dgvHoaDon.DataSource = dt;

            // Đặt tên các cột
            dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HĐ";

            dgvHoaDon.Columns["TenKhachHang"].HeaderText =
                "Khách hàng";

            dgvHoaDon.Columns["NgayLap"].HeaderText =
                "Ngày lập";

            dgvHoaDon.Columns["TongTien"].HeaderText =
                "Tổng tiền";

            // Ẩn các cột không cần hiển thị
            dgvHoaDon.Columns["MaKH"].Visible = false;
            dgvHoaDon.Columns["TenNhanVien"].Visible = false;
            dgvHoaDon.Columns["PhuongThucTT"].Visible = false;
            dgvHoaDon.Columns["SoDienThoai"].Visible = false;
            dgvHoaDon.Columns["DiaChi"].Visible = false;

            // Sắp xếp thứ tự các cột
            dgvHoaDon.Columns["MaHD"].DisplayIndex = 0;
            dgvHoaDon.Columns["TenKhachHang"].DisplayIndex = 1;
            dgvHoaDon.Columns["NgayLap"].DisplayIndex = 2;
            dgvHoaDon.Columns["TongTien"].DisplayIndex = 3;

            // Phân chia chiều rộng
            dgvHoaDon.Columns["MaHD"].FillWeight = 18;
            dgvHoaDon.Columns["TenKhachHang"].FillWeight = 34;
            dgvHoaDon.Columns["NgayLap"].FillWeight = 27;
            dgvHoaDon.Columns["TongTien"].FillWeight = 21;

            dgvHoaDon.Columns["MaHD"].MinimumWidth = 75;

            // Định dạng ngày và tiền
            dgvHoaDon.Columns["NgayLap"]
                .DefaultCellStyle.Format = "dd/MM/yyyy";

            dgvHoaDon.Columns["TongTien"]
                .DefaultCellStyle.Format = "N0";

            // Căn giữa mã hóa đơn
            dgvHoaDon.Columns["MaHD"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Căn phải tổng tiền
            dgvHoaDon.Columns["TongTien"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            // Bỏ lựa chọn mặc định
            dgvHoaDon.ClearSelection();
            dgvHoaDon.CurrentCell = null;

            XoaThongTinChiTiet();
        }

        // 3. Hiển thị chi tiết hóa đơn
        private void dgvHoaDon_CellClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.RowIndex >= dgvHoaDon.Rows.Count)
            {
                return;
            }

            try
            {
                XoaThongTinChiTiet();

                DataGridViewRow row =
                    dgvHoaDon.Rows[e.RowIndex];

                // 1. Lấy thông tin hóa đơn
                int maHD = Convert.ToInt32(
                    row.Cells["MaHD"].Value);

                decimal tongTien = Convert.ToDecimal(
                    row.Cells["TongTien"].Value);

                DateTime ngayLap = Convert.ToDateTime(
                    row.Cells["NgayLap"].Value);

                string tenNhanVien = Convert.ToString(
                    row.Cells["TenNhanVien"].Value);

                string phuongThucTT = Convert.ToString(
                    row.Cells["PhuongThucTT"].Value);

                // 2. Lấy thông tin khách hàng
                string tenKhachHang = Convert.ToString(
                    row.Cells["TenKhachHang"].Value);

                string soDienThoai = Convert.ToString(
                    row.Cells["SoDienThoai"].Value);

                string diaChi = Convert.ToString(
                    row.Cells["DiaChi"].Value);

                // 3. Tải chi tiết sản phẩm
                dgvChiTietHoaDon.DataSource =
                    hoaDonBUS.LayChiTietHoaDon(maHD);

                dgvChiTietHoaDon.Columns["MaSP"]
                    .HeaderText = "Mã SP";

                dgvChiTietHoaDon.Columns["TenSP"]
                    .HeaderText = "Tên sản phẩm";

                dgvChiTietHoaDon.Columns["SoLuong"]
                    .HeaderText = "SL";

                dgvChiTietHoaDon.Columns["DonGia"]
                    .HeaderText = "Đơn giá";

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .HeaderText = "Thành tiền";

                // 4. Định dạng bảng chi tiết
                dgvChiTietHoaDon.Columns["DonGia"]
                    .DefaultCellStyle.Format = "N0";

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .DefaultCellStyle.Format = "N0";

                dgvChiTietHoaDon.Columns["MaSP"]
                    .FillWeight = 12;

                dgvChiTietHoaDon.Columns["TenSP"]
                    .FillWeight = 38;

                dgvChiTietHoaDon.Columns["SoLuong"]
                    .FillWeight = 10;

                dgvChiTietHoaDon.Columns["DonGia"]
                    .FillWeight = 18;

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .FillWeight = 22;
                dgvChiTietHoaDon.Columns["MaSP"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

                dgvChiTietHoaDon.Columns["SoLuong"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgvChiTietHoaDon.Columns["DonGia"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                // 5. Hiển thị thông tin hóa đơn
                lblMaHoaDon.Text = "Mã hóa đơn: " + maHD;

                lblNgayLap.Text = "Ngày lập: " +
                    ngayLap.ToString("dd/MM/yyyy HH:mm");

                lblNhanVien.Text = "Nhân viên: " +
                    tenNhanVien;

                lblPhuongThucTT.Text = "Thanh toán: " +
                    phuongThucTT;

                // 6. Hiển thị thông tin khách hàng
                lblTenKhachHang.Text = "Khách hàng: " +
                    tenKhachHang;

                lblSDTKH.Text = "SĐT: " +
                    (string.IsNullOrWhiteSpace(soDienThoai)
                    ? "---" : soDienThoai);

                lblDiaChiKH.Text = "Địa chỉ: " +
                    (string.IsNullOrWhiteSpace(diaChi)
                    ? "---" : diaChi);

                // 7. Hiển thị tổng tiền
                lblTongTien.Text = "Tổng tiền: " +
                    tongTien.ToString("N0") + " đ";

                dgvChiTietHoaDon.ClearSelection();
                dgvChiTietHoaDon.CurrentCell = null;
            }
            catch (Exception ex)
            {
                XoaThongTinChiTiet();

                MessageBox.Show(
                    "Lỗi tải chi tiết hóa đơn: " + ex.Message);
            }
        }

        // 4. Tìm kiếm theo mã hóa đơn
        private void btnTimKiem_Click(
    object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();

                if (string.IsNullOrWhiteSpace(tuKhoa))
                {
                    MessageBox.Show(
                        "Vui lòng nhập mã hóa đơn, tên khách hàng hoặc số điện thoại.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtTimKiem.Focus();
                    return;
                }

                DataTable dt =
                    hoaDonBUS.TimKiemHoaDon(tuKhoa);

                HienThiDanhSach(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy hóa đơn phù hợp.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm hóa đơn: " + ex.Message);
            }
        }

        // 5. Lọc hóa đơn theo ngày
        private void btnLoc_Click(
            object sender, EventArgs e)
        {
            try
            {
                DataTable dt =
                    hoaDonBUS.LocHoaDonTheoNgay(
                        dtpTuNgay.Value,
                        dtpDenNgay.Value);

                HienThiDanhSach(dt);

                txtTimKiem.Clear();

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không có hóa đơn trong khoảng thời gian này.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 6. Làm mới giao diện
        private void btnLamMoi_Click(
            object sender, EventArgs e)
        {
            txtTimKiem.Clear();

            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            TaiDanhSachHoaDon();
        }
        private void ThietKeDataGridView(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.MultiSelect = false;
            dgv.AllowUserToOrderColumns = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.GridColor = Color.FromArgb(229, 231, 235);

            dgv.EnableHeadersVisualStyles = false;

            // Tiêu đề cột
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(33, 132, 33);

            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(33, 132, 33);

            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgv.ColumnHeadersHeight = 38;

            // Nội dung bảng
            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            dgv.DefaultCellStyle.BackColor = Color.White;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(213, 245, 223);

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 245);

            dgv.RowTemplate.Height = 32;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void XoaThongTinChiTiet()
        {
            dgvChiTietHoaDon.DataSource = null;

            lblMaHoaDon.Text = "Mã hóa đơn: ---";
            lblNgayLap.Text = "Ngày lập: ---";
            lblNhanVien.Text = "Nhân viên: ---";
            lblPhuongThucTT.Text = "Thanh toán: ---";

            lblTenKhachHang.Text = "Khách hàng: ---";
            lblSDTKH.Text = "SĐT: ---";
            lblDiaChiKH.Text = "Địa chỉ: ---";

            lblTongTien.Text = "Tổng tiền: 0 đ";
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        { 
            ThietKeDataGridView(dgvHoaDon);
            ThietKeDataGridView(dgvChiTietHoaDon);

            dgvHoaDon.AutoGenerateColumns = true;
            dgvChiTietHoaDon.AutoGenerateColumns = true;

            txtTimKiem.MaxLength = 100;

            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            TaiDanhSachHoaDon();
        }
    }
}

