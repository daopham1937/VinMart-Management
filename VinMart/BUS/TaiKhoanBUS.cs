
using System;
using System.Data;
using VinMart.DAL;
using VinMart.Helpers;

namespace VinMart.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        public bool TaoAdminDauTien(int maNV, string matKhau)
        {
            if (maNV <= 0)
                throw new ArgumentException("Mã nhân viên không hợp lệ.");

            if (string.IsNullOrWhiteSpace(matKhau) ||
                matKhau.Length < 6)
            {
                throw new ArgumentException(
                    "Mật khẩu phải có ít nhất 6 ký tự.");
            }

            return taiKhoanDAL.TaoAdminDauTien(maNV, matKhau);
        }

        public DataRow DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            DataRow taiKhoan = taiKhoanDAL
                .LayTaiKhoanTheoTenDangNhap(tenDangNhap.Trim());

            if (taiKhoan == null)
                return null;

            bool trangThai = Convert.ToBoolean(taiKhoan["TrangThai"]);

            if (!trangThai)
                return null;

            string matKhauHash = taiKhoan["MatKhauHash"].ToString();

            if (!PasswordHelper.VerifyPassword(matKhau, matKhauHash))
                return null;

            return taiKhoan;
        }

        public DataTable LayDanhSachTaiKhoan()
        {
            TaiKhoanDAL dal = new TaiKhoanDAL();
            return dal.LayDanhSachTaiKhoan();
        }


    }
}
