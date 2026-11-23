using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using VinMart.BUS;
using VinMart.Models;


namespace VinMart.GUI.DanhMuc
{
    
    public partial class frmDanhMuc : Form
    {
        private DanhMucBUS bus = new DanhMucBUS();
        public frmDanhMuc()
        {
            InitializeComponent();
        }
     

        // Hàm tải dữ liệu 
        private void LoadData()
        {
            dgvDanhMuc.DataSource = bus.LayDanhSach();
            // Kiểm tra và đổi tên tiêu đề cột 
            if (dgvDanhMuc.Columns["MaDM"] != null)
                dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã danh mục";
            if (dgvDanhMuc.Columns["TenDM"] != null)
                dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục ";
            if (dgvDanhMuc.Columns["MoTa"] != null)
                dgvDanhMuc.Columns["MoTa"].HeaderText = "Mô tả";
        }

        
        // Hàm xóa trắng các ô nhập 
        private void LamMoi()
        {
            txtMaDanhMuc.Clear();
            txtTenDanhMuc.Clear();
            txtMoTa.Clear();
            epr.Clear();
            txtTenDanhMuc.Focus();
        }

        // Kiểm tra dữ liệu nhập bằng ErrorProvider
        private bool KiemTraNhap()
        {
            epr.Clear(); // xóa epr cũ trước khi thực thi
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

        // DataGridView 
        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Kiểm tra vị trí con trỏ đang bấm 
            {
                DataGridViewRow row = dgvDanhMuc.Rows[e.RowIndex]; // Hiển thị hàng 
                txtMaDanhMuc.Text = row.Cells["MaDM"].Value?.ToString();
                txtTenDanhMuc.Text = row.Cells["TenDM"].Value?.ToString(); // Ép kiểu để đẩy lên TextBox
                txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
                epr.Clear();
            }
        }

        // Button Thêm, Sửa, Xóa, Làm mới
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhap()) return;

            try
            {
                Models.DanhMuc dm = new Models.DanhMuc  // Đóng gói và gửi 
                {
                    TenDM = txtTenDanhMuc.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim()
                };

                if (bus.Them(dm))
                {
                    MessageBox.Show("Thêm danh mục thành công!", "Thông báo");
                    LoadData(); // Load lại bảng view và focus về tên danh mục 
                    LamMoi();  
                }

            }
            catch(SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                epr.SetError(txtTenDanhMuc, "Tên danh mục này đã tồn tại!");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi"); 
                // Hiển thị lỗi còn lại thay vì tắt đột ngột 
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDanhMuc.Text))
            // Tránh người dùng sửa khi chưa có dữ liệu hiển thị
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo");
                return;
            }
            if (!KiemTraNhap()) return;

            try
            {
                Models.DanhMuc dm = new Models.DanhMuc
                {
                    MaDM = int.Parse(txtMaDanhMuc.Text), //Ép sang kiểu số tránh Crash
                    TenDM = txtTenDanhMuc.Text.Trim(),
                    MoTa = txtMoTa.Text.Trim(),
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
            catch(Exception ex)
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
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            try
            {
                Models.DanhMuc dm = new Models.DanhMuc
                {
                    MaDM = int.Parse(txtMaDanhMuc.Text), 
                };

                if (bus.Xoa(dm))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch(SqlException ex) when (ex.Number == 547)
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
