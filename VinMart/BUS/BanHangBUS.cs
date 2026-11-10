using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.Models;

namespace VinMart.BUS
{
    internal class BanHangBUS
    {
        public List<SanPham> LaySanPhamMau()
        {
            List<SanPham> danhSach = new List<SanPham>();

            danhSach.Add(new SanPham
            {
                MaSanPham = "SP01",
                TenSanPham = "Sữa Vinamilk",
                DonGia = 12000,
                SoLuongTon = 50
            });

            danhSach.Add(new SanPham
            {
                MaSanPham = "SP02",
                TenSanPham = "Mì Hảo Hảo",
                DonGia = 4000,
                SoLuongTon = 100
            });

            danhSach.Add(new SanPham
            {
                MaSanPham = "SP03",
                TenSanPham = "Coca Cola",
                DonGia = 10000,
                SoLuongTon = 30
            });

            return danhSach;
        }
    }
}
