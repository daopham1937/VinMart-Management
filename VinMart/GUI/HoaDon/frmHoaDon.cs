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

namespace VinMart.GUI.HoaDon
{
    public partial class frmHoaDon : Form
    {

        private void lblTuNgay_Click(object sender, EventArgs e)
        {

        }
        private readonly HoaDonBUS hoaDonBUS
           = new HoaDonBUS();

        public frmHoaDon()
        {
            InitializeComponent();

            ThietKeDataGridView(dgvHoaDon);
            ThietKeDataGridView(dgvChiTietHoaDon);

            dgvHoaDon.AutoGenerateColumns = true;
            dgvChiTietHoaDon.AutoGenerateColumns = true;

            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;

            TaiDanhSachHoaDon();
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

            dgvHoaDon.Columns["MaHD"].HeaderText = "Mã hóa đơn";
            dgvHoaDon.Columns["TenNhanVien"].HeaderText = "Nhân viên";
            dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvHoaDon.Columns["PhuongThucTT"].HeaderText = "Thanh toán";

            dgvHoaDon.Columns["NgayLap"]
                .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dgvHoaDon.Columns["TongTien"]
                .DefaultCellStyle.Format = "N0";

            dgvHoaDon.ClearSelection();
            dgvHoaDon.CurrentCell = null;

            dgvChiTietHoaDon.DataSource = null;

            lblMaHoaDon.Text = "Mã hóa đơn: ---";
            lblTongTien.Text = "Tổng tiền: 0 đ";
        }

        // 3. Hiển thị chi tiết hóa đơn
        private void dgvHoaDon_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row =
                    dgvHoaDon.Rows[e.RowIndex];

                int maHD = Convert.ToInt32(
                    row.Cells["MaHD"].Value);

                decimal tongTien = Convert.ToDecimal(
                    row.Cells["TongTien"].Value);

                dgvChiTietHoaDon.DataSource =
                    hoaDonBUS.LayChiTietHoaDon(maHD);

                dgvChiTietHoaDon.Columns["MaSP"]
                    .HeaderText = "Mã sản phẩm";

                dgvChiTietHoaDon.Columns["TenSP"]
                    .HeaderText = "Tên sản phẩm";

                dgvChiTietHoaDon.Columns["SoLuong"]
                    .HeaderText = "Số lượng";

                dgvChiTietHoaDon.Columns["DonGia"]
                    .HeaderText = "Đơn giá";

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .HeaderText = "Thành tiền";

                dgvChiTietHoaDon.Columns["DonGia"]
                    .DefaultCellStyle.Format = "N0";

                dgvChiTietHoaDon.Columns["ThanhTien"]
                    .DefaultCellStyle.Format = "N0";

                lblMaHoaDon.Text = "Mã hóa đơn: " + maHD;

                lblTongTien.Text = "Tổng tiền: " +
                    tongTien.ToString("N0") + " đ";
            }
            catch (Exception ex)
            {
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
                    MessageBox.Show("Vui lòng nhập mã hóa đơn.");
                    return;
                }

                DataTable dt =
                    hoaDonBUS.TimKiemHoaDon(tuKhoa);

                HienThiDanhSach(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hóa đơn.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgv.GridColor = Color.FromArgb(229, 231, 235);

            dgv.EnableHeadersVisualStyles = false;

            // Tiêu đề cột
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(33, 132, 33);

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

    }
}

