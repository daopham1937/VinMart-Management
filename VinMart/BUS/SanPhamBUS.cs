using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using VinMart.DAL;
using VinMart.Models;

namespace VinMart.BUS
{
    public class SanPhamBUS
    {
        private SanPhamDAL dal = new SanPhamDAL();

        // 1. Lấy danh sách sản phẩm 
        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        // 2. Thêm sản phẩm 
        public bool Them(SanPham sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) ||
                string.IsNullOrWhiteSpace(sp.DonViTinh) ||  // Kiểm tra các điều kiện trước khi thực thi    
                sp.MaDM <= 0 ||
                sp.DonGia < 0 ||
                sp.SoLuongTon < 0)
            {
                return false;
            }

            sp.TenSP = sp.TenSP.Trim();
            sp.DonViTinh = sp.DonViTinh.Trim(); // Loại bỏ khoảng trắng nếu có 
            return dal.Them(sp); // Trả về kết quả
        }

        // 3. Sửa sản phẩm 
        public bool Sua(SanPham sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP) ||
               string.IsNullOrWhiteSpace(sp.DonViTinh) ||
               sp.MaDM <= 0 ||
               sp.DonGia < 0 ||
               sp.SoLuongTon < 0)
            {
                return false;
            }

            sp.TenSP = sp.TenSP.Trim();
            sp.DonViTinh = sp.DonViTinh.Trim();
            return dal.Sua(sp);
        }

        // 4. Xóa sản phẩm 
        public bool Xoa(SanPham sp)
        {
            if (sp.MaSP <= 0)
            {
                return false;
            }

            return dal.Xoa(sp);
        }

        // 5. Tìm kiếm sản phẩm 
        public DataTable TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return dal.LayDanhSach(); // Nếu không có gì khi tìm kiếm trả về bảng 
            }

            return dal.TimKiem(tuKhoa.Trim());
        }

        // 6. Kiểm tra trùng tên sản phẩm
        public bool KiemTraTrungTen(string tenSP, int maSP = 0)
        {
            return dal.KiemTraTrungTen(tenSP.Trim(), maSP);
        }
    }
}
