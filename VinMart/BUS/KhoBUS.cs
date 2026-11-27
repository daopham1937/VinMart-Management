using System;
using System.Data;
using VinMart.DAL;
using VinMart.Helpers;

namespace VinMart.BUS
{
    public class KhoBUS
    {
        private readonly KhoDAL khoDAL = new KhoDAL();

        // 1. Lấy danh sách tồn kho
        public DataTable LayDanhSachTonKho()
        {
            return khoDAL.LayDanhSachTonKho();
        }

        // 2. Tìm kiếm sản phẩm trong kho
        public DataTable TimKiemTonKho(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return khoDAL.LayDanhSachTonKho();
            }

            return khoDAL.TimKiemTonKho(tuKhoa.Trim());
        }

        // 3. Cập nhật số lượng tồn kho
        public bool CapNhatKho(int maSP, int soLuongNhap)
        {

            // Kiểm tra quyền Admin
            if (!Session.LaAdmin)
            {
                throw new Exception(
                    "Bạn không có quyền cập nhật kho!");
            }

            // Kiểm tra mã sản phẩm
            if (maSP <= 0)
            {
                throw new Exception(
                    "Vui lòng chọn sản phẩm cần nhập kho!");
            }

            // Kiểm tra số lượng nhập
            if (soLuongNhap <= 0)
            {
                throw new Exception(
                    "Số lượng nhập phải lớn hơn 0!");
            }

            // Cập nhật tồn kho
            bool ketQua = khoDAL.CapNhatKho(
                maSP, soLuongNhap);

            if (!ketQua)
            {
                throw new Exception(
                    "Sản phẩm không tồn tại hoặc đã ngừng hoạt động!");
            }

            return true;
        }
    }
}