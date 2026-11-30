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

namespace VinMart.GUI.NhanVien
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
            Load += frmNhanVien_Load;
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            TaiDanhSachNhanVien();
        }
        private readonly NhanVienBUS nhanVienBUS = new NhanVienBUS();
        private int maNhanVienDangChon = -1;

        private void TaiDanhSachNhanVien()
        {
            try
            {
                dgvNhanVien.DataSource = nhanVienBUS.LayDanhSachNhanVien();

                dgvNhanVien.ReadOnly = true;
                dgvNhanVien.AllowUserToAddRows = false;
                dgvNhanVien.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;
                dgvNhanVien.MultiSelect = false;
                dgvNhanVien.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
                dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvNhanVien.Columns["ChucVu"].HeaderText = "Chức vụ";
                dgvNhanVien.Columns["TrangThai"].HeaderText = "Trạng thái";

                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách nhân viên:\n" + ex.Message);
            }
        }
        private void KhoiTaoComboBox()
        {
            // Giới tính
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");

            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.SelectedIndex = -1;

            // Chức vụ
            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Quản lý");
            cboChucVu.Items.Add("Thu ngân");
            cboChucVu.Items.Add("Nhân viên");

            cboChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChucVu.SelectedIndex = -1;
        }

        private void dgvNhanVien_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

            // Mã nhân viên
            maNhanVienDangChon =
                Convert.ToInt32(row.Cells["MaNV"].Value);

            txtMaNV.Text = maNhanVienDangChon.ToString();

            // Họ tên
            txtHoTen.Text =
                Convert.ToString(row.Cells["HoTen"].Value);

            // Giới tính
            string gioiTinh =
                Convert.ToString(row.Cells["GioiTinh"].Value);

            cboGioiTinh.SelectedItem = gioiTinh;

            // Ngày sinh
            object ngaySinh = row.Cells["NgaySinh"].Value;

            if (ngaySinh != null && ngaySinh != DBNull.Value)
            {
                dtpNgaySinh.Value = Convert.ToDateTime(ngaySinh);
            }
            else
            {
                dtpNgaySinh.Value = DateTime.Today;
            }

            // Số điện thoại
            txtSDT.Text =
                Convert.ToString(row.Cells["SoDienThoai"].Value);

            // Địa chỉ
            txtDiaChi.Text =
                Convert.ToString(row.Cells["DiaChi"].Value);

            // Chức vụ
            string chucVu =
                Convert.ToString(row.Cells["ChucVu"].Value);

            cboChucVu.SelectedItem = chucVu;

            // Trạng thái
            chkTrangThai.Checked =
                Convert.ToBoolean(row.Cells["TrangThai"].Value);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string hoTen = txtHoTen.Text.Trim();

                string gioiTinh =
                    cboGioiTinh.SelectedItem?.ToString();

                DateTime? ngaySinh = dtpNgaySinh.Checked
                    ? (DateTime?)dtpNgaySinh.Value.Date
                    : null;

                string soDienThoai = txtSDT.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();

                string chucVu =
                    cboChucVu.SelectedItem?.ToString();

                bool trangThai = chkTrangThai.Checked;

                bool ketQua = nhanVienBUS.ThemNhanVien(
                    hoTen,
                    gioiTinh,
                    ngaySinh,
                    soDienThoai,
                    diaChi,
                    chucVu,
                    trangThai);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Thêm nhân viên thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    TaiDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Không thể thêm nhân viên!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm nhân viên:\n" + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maNhanVienDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            try
            {
                string hoTen = txtHoTen.Text.Trim();

                string gioiTinh =
                    cboGioiTinh.SelectedItem?.ToString();

                DateTime? ngaySinh = dtpNgaySinh.Checked
                    ? (DateTime?)dtpNgaySinh.Value.Date
                    : null;

                string soDienThoai = txtSDT.Text.Trim();
                string diaChi = txtDiaChi.Text.Trim();

                string chucVu =
                    cboChucVu.SelectedItem?.ToString();

                bool trangThai = chkTrangThai.Checked;

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn sửa nhân viên này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                bool ketQua = nhanVienBUS.SuaNhanVien(
                    maNhanVienDangChon,
                    hoTen,
                    gioiTinh,
                    ngaySinh,
                    soDienThoai,
                    diaChi,
                    chucVu,
                    trangThai);

                if (ketQua)
                {
                    MessageBox.Show("Cập nhật nhân viên thành công!");

                    TaiDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên cần sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi sửa nhân viên:\n" + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maNhanVienDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            try
            {
                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa nhân viên "
                    + txtHoTen.Text + " không?\n\n"
                    + "Dữ liệu sẽ bị xóa vĩnh viễn!",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (xacNhan != DialogResult.Yes)
                    return;

                bool ketQua = nhanVienBUS.XoaNhanVien(
                    maNhanVienDangChon);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Xóa nhân viên thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    btnLamMoi_Click(sender, e);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi xóa nhân viên:\n" + ex.Message,
                    "Thông báo lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Bỏ chọn nhân viên
            maNhanVienDangChon = -1;

            // Xóa dữ liệu nhập
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTimKiem.Clear();

            // Đặt lại ComboBox
            cboGioiTinh.SelectedIndex = -1;
            cboChucVu.SelectedIndex = -1;

            // Đặt lại ngày sinh
            dtpNgaySinh.Value = DateTime.Today;
            dtpNgaySinh.Checked = false;

            // Mặc định nhân viên đang hoạt động
            chkTrangThai.Checked = true;

            // Tải lại danh sách
            TaiDanhSachNhanVien();
            dgvNhanVien.ClearSelection();

            txtHoTen.Focus();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTimKiem.Text.Trim();

                dgvNhanVien.DataSource =
                    nhanVienBUS.TimKiemNhanVien(tuKhoa);

                maNhanVienDangChon = -1;
                dgvNhanVien.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tìm kiếm nhân viên:\n" + ex.Message);
            }
        }

    }
}
