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
using VinMart.Models;
using VinMart.DAL;

namespace VinMart.GUI.SanPham
{
    public partial class frmSanPham : Form
    {
        private SanPhamBUS spBus = new SanPhamBUS();
        private DanhMucBUS dmBus = new DanhMucBUS();
        public frmSanPham()
        {
            InitializeComponent();
        }

        // 1. Đổ danh sách Danh mục vào ComboBox
        private void LoadDanhMuc()
        {
            cboDanhMuc.DataSource = dmBus.LayDanhSach();
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
        }

        // 2. Đổ danh sách Sản phẩm vào DataGridView

        private void LoadData(DataTable dt = null)
        {
            dgvSanPham.DataSource = dt ?? spBus.LayDanhSach();

            if (dgvSanPham.Columns["MaDM"] != null)
                dgvSanPham.Columns["MaDM"].Visible = false; // Ẩn mã DM
            if (dgvSanPham.Columns["MaSP"] != null)
                dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
            if (dgvSanPham.Columns["TenSP"] != null)
                dgvSanPham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            if (dgvSanPham.Columns["TenDM"] != null)
                dgvSanPham.Columns["TenDM"].HeaderText = "Tên danh mục";
            if (dgvSanPham.Columns["DonGia"] != null)
                dgvSanPham.Columns["DonGia"].HeaderText = "Đơn giá";
            if (dgvSanPham.Columns["SoLuongTon"] != null)
                dgvSanPham.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
            if (dgvSanPham.Columns["DonViTinh"] != null)
                dgvSanPham.Columns["DonViTinh"].HeaderText = "ĐVT";
            if (dgvSanPham.Columns["TrangThai"] != null)
                dgvSanPham.Columns["TrangThai"].HeaderText = "Trạng thái";
        }
        // 3. Làm mới
        private void LamMoi()
        {
            txtMaSanPham.Clear();
            txtTenSanPham.Clear();
            txtDonGia.Clear();
            txtSoLuongTon.Clear();
            txtDonViTinh.Clear();
            txtTimKiem.Clear();
            if (cboDanhMuc.Items.Count > 0) cboDanhMuc.SelectedIndex = 0;
            epr.Clear();
            txtTenSanPham.Focus();
        }

        // 4. Kiểm tra dữ liệu nhập bẳng ErrorProvider 
        private bool KiemTraNhap()
        {
            epr.Clear();
            bool hopLe = true; // Vì có 5 test lên phải tạo biến kiểm tra từng lần 

            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
            {
                epr.SetError(txtTenSanPham, "Vui lòng nhập tên sản phẩm!");
                hopLe = false;
            }
            if(cboDanhMuc.SelectedValue == null)
            {
                epr.SetError(cboDanhMuc, "Vui lòng chọn danh mục!");
                hopLe = false;
            }
            if(!decimal.TryParse(txtDonGia.Text, out decimal gia) || gia < 0)
            {
                epr.SetError(txtDonGia, "Vui lòng nhập đơn giá >= 0!");
                hopLe = false;
            }
            if (!int.TryParse(txtSoLuongTon.Text, out int ton) || ton < 0)
            {
                epr.SetError(txtSoLuongTon, "Vui lòng nhập số lượng tồn >= 0!");
                hopLe = false;
            }
            if (string.IsNullOrWhiteSpace(txtDonViTinh.Text))
            {
                epr.SetError(txtDonViTinh, "Vui lòng nhập đơn vị tính!");
                hopLe = false;
            }
            return hopLe;
        }

        // Load 
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            LoadDanhMuc();
            LoadData();
            dgvSanPham.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dgvSanPham.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
        }


        // DataGridView 
        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSanPham.Rows[e.RowIndex]; // Hiển thị hàng đang trỏ 
                txtMaSanPham.Text = row.Cells["MaSP"].Value?.ToString(); // Ép kiểu để đẩy sang textBox 
                txtTenSanPham.Text = row.Cells["TenSP"].Value?.ToString();
                cboDanhMuc.SelectedValue = row.Cells["MaDM"].Value;
                txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
                txtSoLuongTon.Text = row.Cells["SoLuongTon"].Value?.ToString();
                txtDonViTinh.Text = row.Cells["DonViTinh"].Value?.ToString();
                epr.Clear();
            }
        }


        // Các nút Button 

        private void btnThem_Click(object sender, EventArgs e)
        {

            if (!KiemTraNhap()) return;
            if (spBus.KiemTraTrungTen(txtTenSanPham.Text))
            {
                epr.SetError(txtTenSanPham, "Tên sản phẩm này đã tồn tại!");
                return;
            }
            
            try
            {
                Models.SanPham sp = new Models.SanPham
                {
                    TenSP = txtTenSanPham.Text.Trim(),
                    MaDM = Convert.ToInt32(cboDanhMuc.SelectedValue), // Ép object -> int với bộ nhớ 32 bit (giá trị int)
                    DonGia = decimal.Parse(txtDonGia.Text),
                    SoLuongTon = int.Parse(txtSoLuongTon.Text),
                    DonViTinh = txtDonViTinh.Text.Trim(),
                    TrangThai = true
                };

                if (spBus.Them(sp))
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Lỗi : " + ex.Message, "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Thông báo");
                return;
            }
            if (spBus.KiemTraTrungTen(txtTenSanPham.Text, int.Parse(txtMaSanPham.Text)))
            {
                epr.SetError(txtTenSanPham, "Tên sản phẩm này đã tồn tại!");
                return;
            }
            if (!KiemTraNhap()) return;

            try
            {
                Models.SanPham sp = new Models.SanPham 
                {
                    MaSP = int.Parse(txtMaSanPham.Text),
                    TenSP = txtTenSanPham.Text.Trim(),
                    MaDM = Convert.ToInt32(cboDanhMuc.SelectedValue),
                    DonGia = decimal.Parse(txtDonGia.Text),
                    SoLuongTon = int.Parse(txtSoLuongTon.Text),
                    DonViTinh = txtDonViTinh.Text.Trim(),
                    TrangThai = true
                };

                if (spBus.Sua(sp))
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi");
            } 

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSanPham.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này? ", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;
            try
            {
                Models.SanPham sp = new Models.SanPham
                {
                    MaSP = int.Parse(txtMaSanPham.Text)
                };

                if (spBus.Xoa(sp))
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo");
                    LoadData();
                    LamMoi();
                }

            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Không thể xóa sản phẩm này vì đã có trong hóa đơn hàng bán!",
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
            LoadData();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadData(spBus.TimKiem(txtTimKiem.Text));
        }
    }
}