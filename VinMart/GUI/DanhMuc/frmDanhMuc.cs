using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using VinMart.BUS;

namespace VinMart.GUI.DanhMuc
{
    public partial class frmDanhMuc : Form
    {
        private readonly DanhMucBUS bus = new DanhMucBUS();

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        // Tải dữ liệu danh mục lên bảng
        private void LoadData()
        {
            dgvDanhMuc.DataSource = bus.LayDanhSach();

            if (dgvDanhMuc.Columns["MaDM"] != null)
                dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã danh mục";
            if (dgvDanhMuc.Columns["TenDM"] != null)
                dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục";
            if (dgvDanhMuc.Columns["MoTa"] != null)
                dgvDanhMuc.Columns["MoTa"].HeaderText = "Mô tả";
        }

        private void LamMoi()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtMoTa.Clear();
            epr.Clear();
            txtTenDanhMuc.Focus();
        }

        private bool KiemTraNhap()
        {
            epr.Clear();
            if (string.IsNullOrWhiteSpace(txtTenDanhMuc.Text))
            {
                epr.SetError(txtTenDanhMuc, "Vui lòng nhập tên danh mục!");
                txtTenDanhMuc.Focus();
                return false;
            }
            return true;
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex];
            txtMaDanhMuc.Text = row.Cells["MaDM"].Value?.ToString();
            txtTenDanhMuc.Text = row.Cells["TenDM"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value == DBNull.Value
                ? string.Empty
                : row.Cells["MoTa"].Value?.ToString();
            epr.Clear();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            try
            {
                var dm = new VinMart.Models.DanhMuc
                {
                    TenDM = txtTenDanhMuc.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim()
                };

                if (bus.Them(dm))
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                epr.SetError(txtTenDanhMuc, "Tên danh mục này đã tồn tại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo");
                return;
            }
            if (!KiemTraNhap()) return;

            try
            {
                var dm = new VinMart.Models.DanhMuc
                {
                    MaDM = int.Parse(txtMaDanhMuc.Text),
                    TenDM = txtTenDanhMuc.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim()
                };

                if (bus.Sua(dm))
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                epr.SetError(txtTenDanhMuc, "Tên danh mục đã tồn tại!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                var dm = new VinMart.Models.DanhMuc
                {
                    MaDM = int.Parse(txtMaDanhMuc.Text)
                };

                if (bus.Xoa(dm))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Không thể xóa danh mục này vì đang có sản phẩm thuộc danh mục!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
        }
    }
}
