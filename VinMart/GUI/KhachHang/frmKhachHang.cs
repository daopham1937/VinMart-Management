
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using VinMart.BUS;

namespace VinMart.GUI.KhachHang
{
    public partial class frmKhachHang : Form
    {
        private readonly KhachHangBUS bus = new KhachHangBUS();

        public frmKhachHang()
        {
            InitializeComponent();

            // Gắn sự kiện cho các nút
            btnThem.Click -= btnThem_Click;
            btnThem.Click += btnThem_Click;

            btnSua.Click -= btnSua_Click;
            btnSua.Click += btnSua_Click;

            btnXoa.Click -= btnXoa_Click;
            btnXoa.Click += btnXoa_Click;

            btnLamMoi.Click -= btnLamMoi_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            btnTimKiem.Click -= button1_Click;
            btnTimKiem.Click += button1_Click;

            // Gắn sự kiện tìm kiếm khi nhập từ khóa
            txtTimKiem.TextChanged -= txtTimKiem_TextChanged;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            // Gắn sự kiện chọn dòng
            dgvKhachHang.CellContentClick -= dgvKhachHang_CellContentClick;
            dgvKhachHang.CellClick -= dgvKhachHang_CellClick;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;

            // Gắn sự kiện khi mở Form
            this.Load -= frmKhachHang_Load;
            this.Load += frmKhachHang_Load;
        }

        // 1. THIẾT LẬP DATAGRIDVIEW

        private void CauHinhDataGridView()
        {
            dgvKhachHang.AutoGenerateColumns = false;

            dgvKhachHang.Columns["colMaKH"].DataPropertyName = "MaKH";
            dgvKhachHang.Columns["colTenKH"].DataPropertyName = "HoTen";
            dgvKhachHang.Columns["colSDT"].DataPropertyName = "SoDienThoai";
            dgvKhachHang.Columns["colDiaChi"].DataPropertyName = "DiaChi";

            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = false;
        }

        // 2. TẢI DANH SÁCH KHÁCH HÀNG

        private void LoadDanhSachKhachHang()
        {
            dgvKhachHang.DataSource = bus.GetAll();
            dgvKhachHang.ClearSelection();
        }

        // 3. XÓA THÔNG TIN NHẬP LIỆU

        private void ClearInputs()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            dgvKhachHang.ClearSelection();

            txtTenKH.Focus();
        }

        // 4. HIỂN THỊ THÔNG TIN KHÁCH HÀNG

        private void HienThiThongTin(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvKhachHang.Rows.Count)
            {
                return;
            }

            DataGridViewRow row = dgvKhachHang.Rows[rowIndex];

            if (row.IsNewRow)
            {
                return;
            }

            txtMaKH.Text = Convert.ToString(row.Cells["colMaKH"].Value);
            txtTenKH.Text = Convert.ToString(row.Cells["colTenKH"].Value);
            txtSDT.Text = Convert.ToString(row.Cells["colSDT"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["colDiaChi"].Value);
        }

        // 5. KIỂM TRA MÃ KHÁCH HÀNG

        private bool KiemTraMaKH(out int maKH)
        {
            maKH = 0;

            if (!int.TryParse(txtMaKH.Text, out maKH) || maKH <= 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn khách hàng hợp lệ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        // 6. XỬ LÝ LỖI CƠ SỞ DỮ LIỆU

        private void HienThiLoi(Exception ex, string thaoTac)
        {
            string thongBao = thaoTac + " thất bại.";

            SqlException sqlEx = ex as SqlException;

            if (sqlEx != null)
            {
                if (sqlEx.Number == 2601)
                {
                    thongBao = "Số điện thoại này đã tồn tại.";
                }
                else if (sqlEx.Number == 547 && thaoTac == "Xóa khách hàng")
                {
                    thongBao = "Không thể xóa khách hàng vì khách hàng đã phát sinh hóa đơn.";
                }
                else
                {
                    thongBao += "\nChi tiết: " + sqlEx.Message;
                }
            }
            else
            {
                thongBao += "\nChi tiết: " + ex.Message;
            }

            MessageBox.Show(
                thongBao,
                "Lỗi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }

        // 7. FORM LOAD

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                txtMaKH.ReadOnly = true;

                CauHinhDataGridView();
                LoadDanhSachKhachHang();
                ClearInputs();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Tải danh sách khách hàng");
            }
        }

        // 8. THÊM KHÁCH HÀNG

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bool ketQua = bus.Insert(
                    txtTenKH.Text,
                    txtSDT.Text,
                    txtDiaChi.Text
                );

                if (ketQua)
                {
                    MessageBox.Show(
                        "Thêm khách hàng thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadDanhSachKhachHang();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không thể thêm khách hàng.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Thêm khách hàng");
            }
        }

        // 9. SỬA KHÁCH HÀNG

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraMaKH(out int maKH))
            {
                return;
            }

            try
            {
                bool ketQua = bus.Update(
                    maKH,
                    txtTenKH.Text,
                    txtSDT.Text,
                    txtDiaChi.Text
                );

                if (ketQua)
                {
                    MessageBox.Show(
                        "Cập nhật khách hàng thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadDanhSachKhachHang();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần cập nhật.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Cập nhật khách hàng");
            }
        }

        // 10. XÓA KHÁCH HÀNG

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraMaKH(out int maKH))
            {
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (xacNhan != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool ketQua = bus.Delete(maKH);

                if (ketQua)
                {
                    MessageBox.Show(
                        "Xóa khách hàng thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadDanhSachKhachHang();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy khách hàng cần xóa.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Xóa khách hàng");
            }
        }

        // 11. LÀM MỚI

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtTimKiem.Text))
                {
                    txtTimKiem.Clear();
                }
                else
                {
                    LoadDanhSachKhachHang();
                }

                ClearInputs();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Làm mới danh sách");
            }
        }

        // 12. TÌM KIẾM KHÁCH HÀNG

        private void TimKiemKhachHang()
        {
            try
            {
                dgvKhachHang.DataSource = bus.Search(txtTimKiem.Text);
                dgvKhachHang.ClearSelection();

                ClearThongTinKhachHang();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Tìm kiếm khách hàng");
            }
        }

        private void ClearThongTinKhachHang()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
        }

        // 13. NÚT TÌM KIẾM

        private void button1_Click(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        // 14. TÌM KIẾM KHI NHẬP TỪ KHÓA

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        // 15. CHỌN DÒNG TRONG DATAGRIDVIEW

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            HienThiThongTin(e.RowIndex);
        }

        // 16. GIỮ LẠI CÁC SỰ KIỆN CŨ

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Sự kiện cũ, không sử dụng nữa.
        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void lblDiaChi_Click(object sender, EventArgs e)
        {
        }

        private void lblTimKiem_Click(object sender, EventArgs e)
        {
        }

        private void lblMaKH_Click(object sender, EventArgs e)
        {
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
        }
    }
}
