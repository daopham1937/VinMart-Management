using System;
using System.Data;

namespace VinMart.Helpers
{
    public static class Session
    {
        public static int MaTK { get; private set; }
        public static int MaNV { get; private set; }
        public static string TenDangNhap { get; private set; }
        public static string VaiTro { get; private set; }

        // Kiểm tra đã đăng nhập chưa
        public static bool DaDangNhap
        {
            get { return MaTK > 0; }
        }

        // Kiểm tra quyền Admin
        public static bool LaAdmin
        {
            get
            {
                return DaDangNhap &&
                       VaiTro == "Admin";
            }
        }

        // Lưu thông tin khi đăng nhập thành công
        public static void DangNhap(DataRow taiKhoan)
        {
            if (taiKhoan == null)
                throw new ArgumentNullException("taiKhoan");

            MaTK = Convert.ToInt32(taiKhoan["MaTK"]);
            MaNV = Convert.ToInt32(taiKhoan["MaNV"]);
            TenDangNhap = taiKhoan["TenDangNhap"].ToString();
            VaiTro = taiKhoan["VaiTro"].ToString();
        }

        // Xóa thông tin khi đăng xuất
        public static void DangXuat()
        {
            MaTK = 0;
            MaNV = 0;
            TenDangNhap = null;
            VaiTro = null;
        }
        public static bool LaThuNgan
        {
            get
            {
                return DaDangNhap &&
                       VaiTro == "ThuNgan";
            }
        }

        public static bool LaNhanVien
        {
            get
            {
                return DaDangNhap &&
                       VaiTro == "NhanVien";
            }
        }
    }
}


