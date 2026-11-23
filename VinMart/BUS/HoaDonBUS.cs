using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.DAL;

namespace VinMart.BUS
{
    internal class HoaDonBUS
    {
            private readonly HoaDonDAL hoaDonDAL
                = new HoaDonDAL();

            public DataTable LayDanhSachHoaDon()
            {
                return hoaDonDAL.LayDanhSachHoaDon();
            }

            public DataTable LayChiTietHoaDon(int maHD)
            {
                if (maHD <= 0)
                    throw new Exception("Mã hóa đơn không hợp lệ.");

                return hoaDonDAL.LayChiTietHoaDon(maHD);
            }

            public DataTable TimKiemHoaDon(string tuKhoa)
            {
                int maHD;

                if (!int.TryParse(tuKhoa, out maHD) || maHD <= 0)
                {
                    throw new Exception(
                        "Vui lòng nhập mã hóa đơn hợp lệ.");
                }

                return hoaDonDAL.TimKiemHoaDon(maHD);
            }

            public DataTable LocHoaDonTheoNgay(
                DateTime tuNgay, DateTime denNgay)
            {
                if (tuNgay.Date > denNgay.Date)
                {
                    throw new Exception(
                        "Từ ngày không được lớn hơn đến ngày.");
                }

                return hoaDonDAL.LocHoaDonTheoNgay(
                    tuNgay, denNgay);
            }
    }
}
