using System;
using System.Data;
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
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                throw new Exception(
                    "Vui lòng nhập từ khóa tìm kiếm.");
            }

            tuKhoa = tuKhoa.Trim();

            if (tuKhoa.Length > 100)
            {
                throw new Exception(
                    "Từ khóa không được vượt quá 100 ký tự.");
            }

            return hoaDonDAL.TimKiemHoaDon(tuKhoa);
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
