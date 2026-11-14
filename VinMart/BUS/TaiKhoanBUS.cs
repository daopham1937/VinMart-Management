
using System;
using System.Data;
using System.Linq;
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

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            TaiKhoanDAL dal = new TaiKhoanDAL();

            return dal.LayNhanVienChuaCoTaiKhoan();
        }

        public bool ThemTaiKhoan(
            int maNV,
            string tenDangNhap,
            string matKhau,
            string vaiTro,
            bool trangThai)
        {
            TaiKhoanDAL dal = new TaiKhoanDAL();

            // 1. Kiểm tra tên đăng nhập
            tenDangNhap = tenDangNhap.Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Tên đăng nhập không được để trống!");

            if (tenDangNhap.Length > 50)
                throw new Exception("Tên đăng nhập tối đa 50 ký tự!");

            if (tenDangNhap.Any(char.IsWhiteSpace))
                throw new Exception("Tên đăng nhập không được chứa khoảng trắng!");

            // 2. Kiểm tra mật khẩu
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự!");

            // 3. Kiểm tra vai trò
            if (vaiTro != "Admin" && vaiTro != "NhanVien")
                throw new Exception("Vai trò không hợp lệ!");

            // 4. Kiểm tra tên đăng nhập trùng
            if (dal.KiemTraTenDangNhapTonTai(tenDangNhap))
                throw new Exception("Tên đăng nhập đã tồn tại!");

            // 5. Kiểm tra nhân viên đã có tài khoản
            if (dal.KiemTraNhanVienDaCoTaiKhoan(maNV))
                throw new Exception("Nhân viên này đã có tài khoản!");

            // 6. Băm mật khẩu trước khi lưu
            string matKhauHash = PasswordHelper.HashPassword(matKhau);

            // 7. Lưu tài khoản
            return dal.ThemTaiKhoan(
                maNV,
                tenDangNhap,
                matKhauHash,
                vaiTro,
                trangThai);
        }

        public bool SuaTaiKhoan(
            int maTK,
            string tenDangNhap,
            string vaiTro,
            bool trangThai)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();

            if (maTK <= 0)
                throw new Exception("Mã tài khoản không hợp lệ!");

            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập!");

            if (tenDangNhap.Length > 50 ||
                tenDangNhap.Any(char.IsWhiteSpace))
                throw new Exception("Tên đăng nhập không hợp lệ!");

            if (vaiTro != "Admin" && vaiTro != "NhanVien")
                throw new Exception("Vai trò không hợp lệ!");

            TaiKhoanDAL dal = new TaiKhoanDAL();

            return dal.SuaTaiKhoan(
                maTK,
                tenDangNhap,
                vaiTro,
                trangThai);
        }

        public bool CapNhatTrangThai(int maTK, bool trangThai)
        {
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền quản lý tài khoản!");

            if (maTK <= 0)
                throw new Exception("Vui lòng chọn tài khoản!");

            if (maTK == Session.MaTK && !trangThai)
                throw new Exception("Không thể tự khóa tài khoản đang đăng nhập!");

            TaiKhoanDAL dal = new TaiKhoanDAL();

            return dal.CapNhatTrangThai(maTK, trangThai);
        }

        public bool DatLaiMatKhau(int maTK, string matKhauMoi)
        {
            // 1. Kiểm tra quyền Admin
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền đặt lại mật khẩu!");

            // 2. Kiểm tra tài khoản được chọn
            if (maTK <= 0)
                throw new Exception("Vui lòng chọn tài khoản cần đặt lại mật khẩu!");

            // 3. Kiểm tra mật khẩu mới
            if (string.IsNullOrWhiteSpace(matKhauMoi))
                throw new Exception("Vui lòng nhập mật khẩu mới!");

            if (matKhauMoi.Length < 6)
                throw new Exception("Mật khẩu phải có ít nhất 6 ký tự!");

            // 4. Băm mật khẩu
            string matKhauHash = PasswordHelper.HashPassword(matKhauMoi);

            // 5. Gọi DAL cập nhật SQL Server
            TaiKhoanDAL dal = new TaiKhoanDAL();

            return dal.DatLaiMatKhau(maTK, matKhauHash);
        }


    }
}
