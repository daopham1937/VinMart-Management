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

namespace VinMart.GUI.TaiKhoan
{
    public partial class frmTaiKhoan : Form
    {
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        private string LayVaiTroSQL()
        {
            string vaiTro = cboVaiTro.SelectedItem.ToString().Trim();

            if (vaiTro == "Nhân Viên")
            {
                return "NhanVien";
            }

            return vaiTro;
        }
        private readonly TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        private void TaiDanhSachTaiKhoan()
        {
            try
            {
                DataTable dt = taiKhoanBUS.LayDanhSachTaiKhoan();

                dgvTaiKhoan.AutoGenerateColumns = true;
                dgvTaiKhoan.DataSource = dt;

                // Đặt tên cột hiển thị
                dgvTaiKhoan.Columns["MaTK"].HeaderText = "Mã TK";
                dgvTaiKhoan.Columns["MaNV"].HeaderText = "Mã NV";
                dgvTaiKhoan.Columns["HoTen"].HeaderText = "Họ tên";
                dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                dgvTaiKhoan.Columns["VaiTro"].HeaderText = "Vai trò";
                dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng thái";

                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách tài khoản!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            TaiDanhSachTaiKhoan();
            TaiDanhSachNhanVien();
        }


        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            // Bỏ tài khoản đang chọn
            maTaiKhoanDangChon = -1;

            // Xóa dữ liệu trên Form
            txtMaTK.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();

            cboVaiTro.SelectedIndex = -1;
            chkTrangThai.Checked = true;

            // Cho phép chọn nhân viên để thêm mới
            cboNhanVien.Enabled = true;

            // Tải lại danh sách
            TaiDanhSachTaiKhoan();
            TaiDanhSachNhanVien();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra dữ liệu nhập
            if (!KiemTraDuLieuThem())
            {
                return;
            }

            try
            {
                // 2. Lấy dữ liệu từ các Control
                int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);

                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text;
                string vaiTro = LayVaiTroSQL();
                bool trangThai = chkTrangThai.Checked;

                // 3. Gọi BUS thêm tài khoản
                bool ketQua = taiKhoanBUS.ThemTaiKhoan(
                    maNV,
                    tenDangNhap,
                    matKhau,
                    vaiTro,
                    trangThai);

                // 4. Kiểm tra kết quả
                if (ketQua)
                {
                    MessageBox.Show(
                        "Thêm tài khoản thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 5. Xóa dữ liệu vừa nhập
                    txtMaTK.Clear();
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();

                    cboVaiTro.SelectedIndex = -1;
                    chkTrangThai.Checked = true;

                    // 6. Tải lại danh sách
                    TaiDanhSachTaiKhoan();
                    TaiDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show(
                        "Thêm tài khoản thất bại!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm tài khoản!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maTaiKhoanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            try
            {
                string tenDangNhap = txtTenDangNhap.Text.Trim();

                if (cboVaiTro.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn vai trò!");
                    return;
                }

                string vaiTro = LayVaiTroSQL();
                bool trangThai = chkTrangThai.Checked;

                if (maTaiKhoanDangChon == Session.MaTK)
                {
                    if (vaiTro != "Admin")
                    {
                        MessageBox.Show(
                            "Bạn không thể tự hạ quyền Admin của mình!");
                        return;
                    }

                    if (!trangThai)
                    {
                        MessageBox.Show(
                            "Bạn không thể tự khóa tài khoản đang đăng nhập!");
                        return;
                    }
                }

                // Không cho tự vô hiệu hóa tài khoản đang đăng nhập.
                // Cần so sánh với mã tài khoản trong Session.
                // Chúng ta sẽ bổ sung kiểm tra này khi xác nhận
                // tên thuộc tính mã tài khoản hiện có của Session.

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn sửa tài khoản này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                bool ketQua = taiKhoanBUS.SuaTaiKhoan(
                    maTaiKhoanDangChon,
                    tenDangNhap,
                    vaiTro,
                    trangThai);

                if (ketQua)
                {
                    MessageBox.Show("Cập nhật tài khoản thành công!");

                    maTaiKhoanDangChon = -1;
                    txtMaTK.Clear();
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();
                    cboVaiTro.SelectedIndex = -1;
                    chkTrangThai.Checked = true;
                    cboNhanVien.Enabled = true;

                    TaiDanhSachTaiKhoan();
                    TaiDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản cần sửa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi cập nhật tài khoản:\n" + ex.Message);
            }
        }
        private void btnKhoa_Click(object sender, EventArgs e)
        {
            if (maTaiKhoanDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần khóa hoặc mở khóa!");
                return;
            }

            try
            {
                // Trạng thái hiện tại trên Form
                bool dangHoatDong = chkTrangThai.Checked;

                // Đảo trạng thái
                bool trangThaiMoi = !dangHoatDong;

                string hanhDong = trangThaiMoi ? "mở khóa" : "khóa";

                DialogResult xacNhan = MessageBox.Show(
                    "Bạn có chắc chắn muốn " + hanhDong + " tài khoản này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan != DialogResult.Yes)
                    return;

                bool ketQua = taiKhoanBUS.CapNhatTrangThai(
                    maTaiKhoanDangChon,
                    trangThaiMoi);

                if (ketQua)
                {
                    MessageBox.Show(
                        (trangThaiMoi ? "Mở khóa" : "Khóa")
                        + " tài khoản thành công!");

                    // Xóa lựa chọn hiện tại
                    maTaiKhoanDangChon = -1;
                    txtMaTK.Clear();
                    txtTenDangNhap.Clear();
                    txtMatKhau.Clear();
                    cboVaiTro.SelectedIndex = -1;
                    chkTrangThai.Checked = true;
                    cboNhanVien.Enabled = true;

                    // Cập nhật giao diện
                    TaiDanhSachTaiKhoan();
                    TaiDanhSachNhanVien();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy tài khoản!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thay đổi trạng thái tài khoản!\n" + ex.Message);
            }
        }

        private void btnDatLaiMatKhau_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn tài khoản chưa
            if (maTaiKhoanDangChon <= 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn tài khoản cần đặt lại mật khẩu!");
                return;
            }

            // 2. Lấy mật khẩu mới
            string matKhauMoi = txtMatKhau.Text;

            // 3. Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!");
                txtMatKhau.Focus();
                return;
            }

            if (matKhauMoi.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!");
                txtMatKhau.Focus();
                return;
            }

            // 4. Xác nhận đặt lại mật khẩu
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đặt lại mật khẩu cho tài khoản "
                + txtTenDangNhap.Text + "?",
                "Xác nhận đặt lại mật khẩu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                // 5. Gọi BUS xử lý
                bool ketQua = taiKhoanBUS.DatLaiMatKhau(
                    maTaiKhoanDangChon,
                    matKhauMoi);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Đặt lại mật khẩu thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Xóa mật khẩu khỏi giao diện
                    txtMatKhau.Clear();
                }
                else
                {
                    MessageBox.Show(
                        "Không tìm thấy tài khoản cần đặt lại mật khẩu!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi đặt lại mật khẩu:\n" + ex.Message);
            }
        }


        private void TaiDanhSachNhanVien()
        {
            try
            {
                DataTable dt =
                    taiKhoanBUS.LayNhanVienChuaCoTaiKhoan();

                cboNhanVien.DataSource = null;

                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNV";
                cboNhanVien.DataSource = dt;

                // Ban đầu chưa chọn nhân viên
                cboNhanVien.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách nhân viên!\n"
                    + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool KiemTraDuLieuThem()
        {
            // 1. Kiểm tra nhân viên
            if (cboNhanVien.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn nhân viên!",
                    "Thông báo");

                cboNhanVien.Focus();
                return false;
            }

            // 2. Kiểm tra tên đăng nhập
            string tenDangNhap = txtTenDangNhap.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên đăng nhập!",
                    "Thông báo");

                txtTenDangNhap.Focus();
                return false;
            }

            if (tenDangNhap.Any(char.IsWhiteSpace))
            {
                MessageBox.Show(
                    "Tên đăng nhập không được chứa khoảng trắng!",
                    "Thông báo");

                txtTenDangNhap.Focus();
                return false;
            }

            // 3. Kiểm tra mật khẩu
            string matKhau = txtMatKhau.Text;

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                MessageBox.Show(
                    "Vui lòng nhập mật khẩu!",
                    "Thông báo");

                txtMatKhau.Focus();
                return false;
            }

            if (matKhau.Length < 6)
            {
                MessageBox.Show(
                    "Mật khẩu phải có ít nhất 6 ký tự!",
                    "Thông báo");

                txtMatKhau.Focus();
                return false;
            }

            // 4. Kiểm tra vai trò
            if (cboVaiTro.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Vui lòng chọn vai trò!",
                    "Thông báo");

                cboVaiTro.Focus();
                return false;
            }

            string vaiTro = cboVaiTro.SelectedItem.ToString().Trim();

            if (vaiTro != "Admin" && vaiTro != "Nhân Viên")
            {
                MessageBox.Show(
                    "Vai trò không hợp lệ!",
                    "Thông báo");

                return false;
            }

            return true;
        }


        

        private int maTaiKhoanDangChon = -1;

        private void dgvTaiKhoan_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            // Bỏ qua khi nhấn vào tiêu đề cột
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            // 1. Lấy mã tài khoản
            maTaiKhoanDangChon =
                Convert.ToInt32(row.Cells["MaTK"].Value);

            txtMaTK.Text = maTaiKhoanDangChon.ToString();

            // 2. Hiển thị tên đăng nhập
            txtTenDangNhap.Text =
                Convert.ToString(row.Cells["TenDangNhap"].Value);

            // 3. Không hiển thị mật khẩu đã băm
            txtMatKhau.Clear();

            // 4. Hiển thị vai trò
            string vaiTro =
                Convert.ToString(row.Cells["VaiTro"].Value);

            if (vaiTro == "NhanVien")
            {
                cboVaiTro.SelectedItem = "Nhân Viên";
            }
            else
            {
                cboVaiTro.SelectedItem = "Admin";
            }

            // 5. Hiển thị trạng thái
            chkTrangThai.Checked =
                Convert.ToBoolean(row.Cells["TrangThai"].Value);

            // 6. Hiển thị nhân viên
            int maNV = Convert.ToInt32(row.Cells["MaNV"].Value);

            HienThiNhanVienDangChon(maNV);
        }

        private void HienThiNhanVienDangChon(int maNV)
        {
            // Lấy họ tên từ dòng tài khoản đang chọn
            DataGridViewRow row = dgvTaiKhoan.CurrentRow;

            if (row == null)
                return;

            string hoTen =
                Convert.ToString(row.Cells["HoTen"].Value);

            // Tạm thời không dùng DataSource của danh sách
            // nhân viên chưa có tài khoản
            cboNhanVien.DataSource = null;
            cboNhanVien.Items.Clear();

            cboNhanVien.Items.Add(hoTen);
            cboNhanVien.SelectedIndex = 0;

            // Không cho thay đổi nhân viên của tài khoản
            cboNhanVien.Enabled = false;
        }

    }
}
