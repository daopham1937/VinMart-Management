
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

            txtTimKiem.TextChanged -= txtTimKiem_TextChanged;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;

            dgvKhachHang.CellContentClick -= dgvKhachHang_CellContentClick;
            dgvKhachHang.CellClick -= dgvKhachHang_CellClick;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;

            this.Load -= frmKhachHang_Load;
            this.Load += frmKhachHang_Load;
        }

        private void CauHinhDataGridView()
        {
            dgvKhachHang.AutoGenerateColumns = false;

            dgvKhachHang.Columns["colMaKH"].DataPropertyName = "MaKH";
            dgvKhachHang.Columns["colHoTen"].DataPropertyName = "HoTen";
            dgvKhachHang.Columns["colSDT"].DataPropertyName = "SoDienThoai";
            dgvKhachHang.Columns["colDiaChi"].DataPropertyName = "DiaChi";

            dgvKhachHang.ReadOnly = true;
            dgvKhachHang.AllowUserToAddRows = false;
            dgvKhachHang.AllowUserToDeleteRows = false;
            dgvKhachHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhachHang.MultiSelect = false;
        }

        private void LoadDanhSachKhachHang()
        {
            dgvKhachHang.DataSource = bus.GetAll();
            dgvKhachHang.ClearSelection();
        }

        private void ClearInputs()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();

            dgvKhachHang.ClearSelection();
            txtTenKH.Focus();
        }

        private void HienThiThongTin(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvKhachHang.Rows.Count)
                return;

            DataGridViewRow row = dgvKhachHang.Rows[rowIndex];

            if (row.IsNewRow)
                return;

            txtMaKH.Text = Convert.ToString(row.Cells["colMaKH"].Value);
            txtTenKH.Text = Convert.ToString(row.Cells["colHoTen"].Value);
            txtSDT.Text = Convert.ToString(row.Cells["colSDT"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["colDiaChi"].Value);
        }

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


        private void HienThiLoi(Exception ex, string thaoTac)
        {
            string thongBao = thaoTac + " thất bại.";

            SqlException sqlEx = ex as SqlException;

            if (sqlEx != null)
            {
                if ((sqlEx.Number == 2601 || sqlEx.Number == 2627)
                    && sqlEx.Message.Contains("UX_KH_SDT"))
                {
                    thongBao = "Số điện thoại này đã tồn tại.";
                }
                else if (sqlEx.Number == 547 && thaoTac == "Xóa khách hàng")
                {
                    thongBao = "Không thể xóa khách hàng vì khách hàng đã phát sinh hóa đơn.";
                }
                else if (sqlEx.Number == 50001)
                {
                    thongBao = sqlEx.Message;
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
                    MessageBox.Show("Thêm khách hàng thất bại.");
                }
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Thêm khách hàng");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraMaKH(out int maKH))
                return;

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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraMaKH(out int maKH))
                return;

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (xacNhan != DialogResult.Yes)
                return;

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

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                txtTimKiem.Clear();

                LoadDanhSachKhachHang();
                ClearInputs();
            }
            catch (Exception ex)
            {
                HienThiLoi(ex, "Làm mới danh sách");
            }
        }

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

        private void button1_Click(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TimKiemKhachHang();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            HienThiThongTin(e.RowIndex);
        }

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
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
    }
}
