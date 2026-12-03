using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.DAL;
using VinMart.Helpers;

namespace VinMart.BUS
{
    internal class NhanVienBUS
    {

        public DataTable LayDanhSachNhanVien()
        {
            NhanVienDAL dal = new NhanVienDAL();
            return dal.LayDanhSachNhanVien();
        }

        public bool ThemNhanVien(
            string hoTen,
            string gioiTinh,
            DateTime? ngaySinh,
            string soDienThoai,
            string diaChi,
            string chucVu,
            bool trangThai)
        {
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền thêm nhân viên!");

            hoTen = (hoTen ?? "").Trim();
            soDienThoai = (soDienThoai ?? "").Trim();
            diaChi = (diaChi ?? "").Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Vui lòng nhập họ tên!");

            if (hoTen.Length > 100)
                throw new Exception("Họ tên không được vượt quá 100 ký tự!");

            if (gioiTinh != "Nam" &&
                gioiTinh != "Nữ" &&
                gioiTinh != "Khác" &&
                !string.IsNullOrEmpty(gioiTinh))
                throw new Exception("Giới tính không hợp lệ!");

            if (ngaySinh.HasValue &&
                ngaySinh.Value.Date > DateTime.Today)
                throw new Exception("Ngày sinh không được lớn hơn ngày hiện tại!");

            if (!string.IsNullOrEmpty(soDienThoai))
            {
                if (soDienThoai.Length != 10 ||
                    !soDienThoai.All(char.IsDigit))
                    throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
            }

            if (diaChi.Length > 255)
                throw new Exception("Địa chỉ không được vượt quá 255 ký tự!");

            if (chucVu != "Quản lý" &&
                chucVu != "Thu ngân" &&
                chucVu != "Nhân viên")
                throw new Exception("Vui lòng chọn chức vụ hợp lệ!");

            NhanVienDAL dal = new NhanVienDAL();

            return dal.ThemNhanVien(
                hoTen,
                string.IsNullOrEmpty(gioiTinh) ? null : gioiTinh,
                ngaySinh,
                string.IsNullOrEmpty(soDienThoai) ? null : soDienThoai,
                string.IsNullOrEmpty(diaChi) ? null : diaChi,
                chucVu,
                trangThai);
        }

        public bool SuaNhanVien(
            int maNV,
            string hoTen,
            string gioiTinh,
            DateTime? ngaySinh,
            string soDienThoai,
            string diaChi,
            string chucVu,
            bool trangThai)
        {
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền sửa nhân viên!");

            if (maNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên cần sửa!");

            if (maNV == Session.MaNV && !trangThai)
            {
                throw new Exception(
                    "Bạn không thể tự ngừng hoạt động nhân viên của mình!");
            }
            hoTen = (hoTen ?? "").Trim();
            soDienThoai = (soDienThoai ?? "").Trim();
            diaChi = (diaChi ?? "").Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Vui lòng nhập họ tên!");

            if (hoTen.Length > 100)
                throw new Exception("Họ tên không được vượt quá 100 ký tự!");

            if (!string.IsNullOrEmpty(gioiTinh) &&
                gioiTinh != "Nam" &&
                gioiTinh != "Nữ" &&
                gioiTinh != "Khác")
                throw new Exception("Giới tính không hợp lệ!");

            if (ngaySinh.HasValue &&
                ngaySinh.Value.Date > DateTime.Today)
                throw new Exception("Ngày sinh không hợp lệ!");

            if (!string.IsNullOrEmpty(soDienThoai))
            {
                if (soDienThoai.Length != 10 ||
                    !soDienThoai.All(char.IsDigit))
                    throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
            }

            if (diaChi.Length > 255)
                throw new Exception("Địa chỉ không được vượt quá 255 ký tự!");

            if (chucVu != "Quản lý" &&
                chucVu != "Thu ngân" &&
                chucVu != "Nhân viên")
                throw new Exception("Chức vụ không hợp lệ!");

            NhanVienDAL dal = new NhanVienDAL();

            return dal.SuaNhanVien(
                maNV,
                hoTen,
                gioiTinh,
                ngaySinh,
                soDienThoai,
                diaChi,
                chucVu,
                trangThai);
        }

        public bool CapNhatTrangThai(int maNV, bool trangThai)
        {
            if (!Session.LaAdmin)
                throw new Exception("Bạn không có quyền thay đổi trạng thái nhân viên!");

            if (maNV <= 0)
                throw new Exception("Vui lòng chọn nhân viên!");

            if (maNV == Session.MaNV && !trangThai)
                throw new Exception(
                    "Bạn không thể tự ngừng hoạt động tài khoản nhân viên của mình!");

            NhanVienDAL dal = new NhanVienDAL();

            return dal.CapNhatTrangThai(maNV, trangThai);
        }

        public DataTable TimKiemNhanVien(string tuKhoa)
        {
            tuKhoa = (tuKhoa ?? "").Trim();

            NhanVienDAL dal = new NhanVienDAL();

            if (string.IsNullOrEmpty(tuKhoa))
                return dal.LayDanhSachNhanVien();

            return dal.TimKiemNhanVien(tuKhoa);
        }
        public bool XoaNhanVien(int maNV)
        {
            if (!Session.LaAdmin)
                throw new Exception(
                    "Bạn không có quyền xóa nhân viên!");

            if (maNV <= 0)
                throw new Exception(
                    "Vui lòng chọn nhân viên cần xóa!");

            if (maNV == Session.MaNV)
                throw new Exception(
                    "Bạn không thể xóa chính mình!");

            NhanVienDAL dal = new NhanVienDAL();

            return dal.XoaNhanVien(maNV);
        }

    }
}
