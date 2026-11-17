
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
            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(tenDangNhap) ||
                string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            // 2. Lấy thông tin tài khoản
            DataRow taiKhoan = taiKhoanDAL
                .LayTaiKhoanTheoTenDangNhap(tenDangNhap.Trim());

            if (taiKhoan == null)
                return null;

            // 3. Kiểm tra trạng thái tài khoản
            bool trangThaiTaiKhoan =
                Convert.ToBoolean(taiKhoan["TrangThai"]);

            if (!trangThaiTaiKhoan)
                return null;

            // 4. Kiểm tra trạng thái nhân viên
            bool trangThaiNhanVien =
                Convert.ToBoolean(taiKhoan["TrangThaiNhanVien"]);

            if (!trangThaiNhanVien)
                return null;

            // 5. Kiểm tra mật khẩu
            string matKhauHash =
                taiKhoan["MatKhauHash"].ToString();

            if (!PasswordHelper.VerifyPassword(matKhau, matKhauHash))
                return null;

            // 6. Đăng nhập thành công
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
            // 1. Kiểm tra quyền Admin
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền thêm tài khoản!");

            TaiKhoanDAL dal = new TaiKhoanDAL();

            // 2. Kiểm tra nhân viên
            if (maNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên!");

            if (!dal.NhanVienDangHoatDong(maNV))
                throw new Exception(
                    "Không thể tạo tài khoản vì nhân viên " +
                    "không tồn tại hoặc đã ngừng hoạt động!");

            // 3. Kiểm tra tên đăng nhập
            tenDangNhap = (tenDangNhap ?? "").Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Tên đăng nhập không được để trống!");

            if (tenDangNhap.Length > 50)
                throw new Exception("Tên đăng nhập tối đa 50 ký tự!");

            if (tenDangNhap.Any(char.IsWhiteSpace))
                throw new Exception(
                    "Tên đăng nhập không được chứa khoảng trắng!");

            // 4. Kiểm tra mật khẩu
            if (string.IsNullOrWhiteSpace(matKhau) ||
                matKhau.Length < 6)
            {
                throw new Exception(
                    "Mật khẩu phải có ít nhất 6 ký tự!");
            }

            // 5. Kiểm tra vai trò
            if (vaiTro != "Admin" && vaiTro != "NhanVien")
                throw new Exception("Vai trò không hợp lệ!");

            // 6. Kiểm tra tên đăng nhập trùng
            if (dal.KiemTraTenDangNhapTonTai(tenDangNhap))
                throw new Exception("Tên đăng nhập đã tồn tại!");

            // 7. Kiểm tra nhân viên đã có tài khoản
            if (dal.KiemTraNhanVienDaCoTaiKhoan(maNV))
                throw new Exception("Nhân viên này đã có tài khoản!");

            // 8. Băm mật khẩu
            string matKhauHash =
                PasswordHelper.HashPassword(matKhau);

            // 9. Lưu tài khoản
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
            // 1. Kiểm tra quyền Admin
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền sửa tài khoản!");

            // 2. Kiểm tra mã tài khoản
            if (maTK <= 0)
                throw new Exception("Mã tài khoản không hợp lệ!");

            // 3. Kiểm tra tên đăng nhập
            tenDangNhap = (tenDangNhap ?? "").Trim();

            if (string.IsNullOrWhiteSpace(tenDangNhap))
                throw new Exception("Vui lòng nhập tên đăng nhập!");

            if (tenDangNhap.Length > 50 ||
                tenDangNhap.Any(char.IsWhiteSpace))
                throw new Exception("Tên đăng nhập không hợp lệ!");

            // 4. Kiểm tra vai trò
            if (vaiTro != "Admin" && vaiTro != "NhanVien")
                throw new Exception("Vai trò không hợp lệ!");

            // 5. Không cho Admin tự khóa hoặc hạ quyền
            if (maTK == Session.MaTK)
            {
                if (!trangThai)
                    throw new Exception(
                        "Không thể tự khóa tài khoản đang đăng nhập!");

                if (vaiTro != "Admin")
                    throw new Exception(
                        "Không thể tự thay đổi quyền Admin!");
            }

            TaiKhoanDAL dal = new TaiKhoanDAL();
            // Kiểm tra trùng tên đăng nhập với tài khoản khác
            if (dal.KiemTraTenDangNhapTrungKhiSua(maTK, tenDangNhap))
            {
                throw new Exception(
                    "Tên đăng nhập đã được tài khoản khác sử dụng!");
            }

            // 6. Kiểm tra nhân viên trước khi kích hoạt tài khoản
            if (trangThai &&
                !dal.NhanVienDangHoatDongTheoTaiKhoan(maTK))
            {
                throw new Exception(
                    "Không thể kích hoạt tài khoản vì nhân viên " +
                    "đã ngừng hoạt động!");
            }

            // 7. Cập nhật tài khoản
            return dal.SuaTaiKhoan(
                maTK,
                tenDangNhap,
                vaiTro,
                trangThai);
        }



        public bool CapNhatTrangThai(int maTK, bool trangThai)
        {
            // 1. Kiểm tra quyền Admin
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền quản lý tài khoản!");

            // 2. Kiểm tra tài khoản được chọn
            if (maTK <= 0)
                throw new Exception("Vui lòng chọn tài khoản!");

            // 3. Không cho Admin tự khóa tài khoản
            if (maTK == Session.MaTK && !trangThai)
                throw new Exception(
                    "Không thể tự khóa tài khoản đang đăng nhập!");

            TaiKhoanDAL dal = new TaiKhoanDAL();

            // 4. Kiểm tra khi MỞ KHÓA tài khoản
            if (trangThai)
            {
                bool nhanVienHoatDong =
                    dal.NhanVienDangHoatDongTheoTaiKhoan(maTK);

                if (!nhanVienHoatDong)
                {
                    throw new Exception(
                        "Không thể mở khóa tài khoản vì nhân viên " +
                        "đã ngừng hoạt động hoặc không tồn tại!");
                }
            }

            // 5. Cập nhật trạng thái tài khoản
            return dal.CapNhatTrangThai(maTK, trangThai);
        }

        public bool DatLaiMatKhau(int maTK, string matKhauMoi)
        {
            // 1. Kiểm tra quyền Admin
            if (!Session.LaAdmin)
                throw new Exception(
                    "Bạn không có quyền đặt lại mật khẩu!");

            // 2. Kiểm tra tài khoản được chọn
            if (maTK <= 0)
                throw new Exception(
                    "Vui lòng chọn tài khoản cần đặt lại mật khẩu!");

            // 3. Không cho Admin tự đặt lại mật khẩu
            if (maTK == Session.MaTK)
                throw new Exception(
                    "Không thể tự đặt lại mật khẩu bằng chức năng quản lý tài khoản!");

            // 4. Kiểm tra mật khẩu mới
            if (string.IsNullOrWhiteSpace(matKhauMoi))
                throw new Exception("Vui lòng nhập mật khẩu mới!");

            if (matKhauMoi.Length < 6)
                throw new Exception(
                    "Mật khẩu phải có ít nhất 6 ký tự!");

            // 5. Băm mật khẩu
            string matKhauHash =
                PasswordHelper.HashPassword(matKhauMoi);

            // 6. Gọi DAL cập nhật mật khẩu
            TaiKhoanDAL dal = new TaiKhoanDAL();

            return dal.DatLaiMatKhau(maTK, matKhauHash);
        }

    }
}
