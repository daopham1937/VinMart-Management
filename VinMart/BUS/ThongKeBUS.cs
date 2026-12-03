using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

using VinMart.DAL;

namespace VinMart.BUS
{
    internal class ThongKeBUS
    {
        private readonly ThongKeDAL _thongKeDAL;

        public ThongKeBUS()
        {
            _thongKeDAL = new ThongKeDAL();
        }

        public DataTable LayThongKeTongQuan()
        {
            return _thongKeDAL.LayThongKeTongQuan();
        }

        public DataTable LayDoanhThuTheoNgay()
        {
            return _thongKeDAL.LayDoanhThuTheoNgay();
        }

        public DataTable LayDoanhThuTheoThang()
        {
            return _thongKeDAL.LayDoanhThuTheoThang();
        }

        public DataTable LayDoanhThuTheoNam()
        {
            return _thongKeDAL.LayDoanhThuTheoNam();
        }

        public DataTable LayTop10SanPham()
        {
            return _thongKeDAL.LayTop10SanPham();
        }

        public DataTable LayTop10SanPhamDoanhThu()
        {
            return _thongKeDAL.LayTop10SanPhamDoanhThu();
        }

        public DataTable LayThongKeTheoDanhMuc()
        {
            return _thongKeDAL.LayThongKeTheoDanhMuc();
        }

        public DataTable LayThongKePhuongThucThanhToan()
        {
            return _thongKeDAL.LayThongKePhuongThucThanhToan();
        }

        public DataTable LayThongKeHoaDonTheoNgay()
        {
            return _thongKeDAL.LayThongKeHoaDonTheoNgay();
        }

        public DataTable LaySanPhamChuaBan()
        {
            return _thongKeDAL.LaySanPhamChuaBan();
        }

        public DataTable LayKhachHangMuaNhieuNhat()
        {
            return _thongKeDAL.LayKhachHangMuaNhieuNhat();
        }

        public DataTable LayDoanhThuTheoNhanVien()
        {
            return _thongKeDAL.LayDoanhThuTheoNhanVien();
        }
    }
}
