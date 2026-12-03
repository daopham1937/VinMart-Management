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

namespace VinMart.GUI.Kho
{
    public partial class frmKho : Form
    {
        private readonly KhoBUS khoBUS = new KhoBUS();
        private int maSPDangChon = 0;
        public frmKho()
        {
            InitializeComponent();
        }
        private void TaiDanhSachTonKho()
        {
            try
            {
                dgvTonKho.AutoGenerateColumns = false;

                // Liên kết dữ liệu với 6 cột đã thiết kế
                dgvTonKho.Columns[0].DataPropertyName = "MaSP";
                dgvTonKho.Columns[1].DataPropertyName = "TenSP";
                dgvTonKho.Columns[2].DataPropertyName = "TenDM";
                dgvTonKho.Columns[3].DataPropertyName = "SoLuongTon";
                dgvTonKho.Columns[4].DataPropertyName = "TrangThai";
                dgvTonKho.Columns[5].DataPropertyName = "DonViTinh";

                // Tải dữ liệu
                dgvTonKho.DataSource = null;
                dgvTonKho.DataSource = khoBUS.LayDanhSachTonKho();

                dgvTonKho.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }
        private void dgvTonKho_CellClick(
        object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua khi bấm vào tiêu đề cột
            if (e.RowIndex < 0)
                return;

            // Lấy dòng sản phẩm được chọn
            DataGridViewRow row = dgvTonKho.Rows[e.RowIndex];

            // Lấy mã sản phẩm
            maSPDangChon = Convert.ToInt32(row.Cells[0].Value);

            // Hiển thị thông tin sản phẩm
            txtMaSp.Text = row.Cells[0].Value.ToString();

            txtTenSP.Text = row.Cells[1].Value.ToString();

            txtSoLuongTonKho.Text = row.Cells[3].Value.ToString();

            // Xóa số lượng nhập trước đó
            txtSoLuongNhap.Clear();

            // Đưa con trỏ vào ô nhập số lượng
            if (Session.LaAdmin)
            {
                txtSoLuongNhap.Focus();
            }
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMaSP_Click(object sender, EventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void lblTenSP_Click(object sender, EventArgs e)
        {

        }

        private void lblTimKiem_Click(object sender, EventArgs e)
        {

        }

        private void frmKho_Load(object sender, EventArgs e)
        {
            TaiDanhSachTonKho();
            PhanQuyen();
        }
        private void TimKiemSanPham()
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();

                dgvTonKho.DataSource = null;
                dgvTonKho.DataSource =
                    khoBUS.TimKiemTonKho(tuKhoa);

                XoaThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemSanPham();
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            TimKiemSanPham();
        }
        private void txtSoLuongNhap_KeyPress(
        object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và các phím điều khiển
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void btnCapNhatKho_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra sản phẩm đã chọn
                if (maSPDangChon <= 0)
                {
                    MessageBox.Show(
                        "Vui lòng chọn sản phẩm cần nhập kho!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // 2. Kiểm tra số lượng nhập
                int soLuongNhap;

                if (!int.TryParse(txtSoLuongNhap.Text.Trim(),
                    out soLuongNhap) || soLuongNhap <= 0)
                {
                    MessageBox.Show(
                        "Số lượng nhập phải là số nguyên lớn hơn 0!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtSoLuongNhap.Focus();
                    return;
                }

                // 3. Xác nhận nhập kho
                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có muốn nhập thêm " + soLuongNhap +
                    " sản phẩm " + txtTenSP.Text + " không?",
                    "Xác nhận nhập kho",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                // 4. Cập nhật số lượng tồn kho
                if (khoBUS.CapNhatKho(maSPDangChon, soLuongNhap))
                {
                    MessageBox.Show(
                        "Cập nhật kho thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 5. Xóa thông tin sản phẩm đã chọn
                    txtTimKiem.Clear();
                    TaiDanhSachTonKho();
                    XoaThongTin();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi cập nhật kho",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void XoaThongTin()
        {
            maSPDangChon = 0;

            txtMaSp.Clear();
            txtTenSP.Clear();
            txtSoLuongTonKho.Clear();
            txtSoLuongNhap.Clear();

            dgvTonKho.ClearSelection();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Xóa từ khóa tìm kiếm
            txtTimKiem.Clear();

            // Tải lại danh sách tồn kho
            TaiDanhSachTonKho();

            // Xóa thông tin sản phẩm đã chọn
            XoaThongTin();

            // Đưa con trỏ về ô tìm kiếm
            txtTimKiem.Focus();
        }
        private void PhanQuyen()
        {
            bool laAdmin = Session.LaAdmin;

            // Chỉ Admin được nhập thêm hàng
            txtSoLuongNhap.Enabled = laAdmin;

            // Chỉ Admin được cập nhật kho
            btnCapNhatKho.Enabled = laAdmin;
        }
    }
}
