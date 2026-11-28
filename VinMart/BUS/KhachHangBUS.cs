
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using VinMart.DAL;

namespace VinMart.BUS
{
    internal class KhachHangBUS
    {
        private readonly KhachHangDAL dal = new KhachHangDAL();

        // 1. CHUẨN HÓA DỮ LIỆU KHÔNG BẮT BUỘC

        private string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        // 2. KIỂM TRA SỐ ĐIỆN THOẠI

        private string ValidatePhone(string soDienThoai)
        {
            soDienThoai = NormalizeOptional(soDienThoai);

            if (soDienThoai != null && soDienThoai.Length > 15)
            {
                throw new Exception(
                    "Số điện thoại không được vượt quá 15 ký tự."
                );
            }

            return soDienThoai;
        }

        // 3. KIỂM TRA THÔNG TIN KHÁCH HÀNG

        private void ValidateCustomer(string hoTen, string diaChi)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
            {
                throw new Exception(
                    "Họ tên khách hàng không được để trống."
                );
            }

            if (hoTen.Trim().Length > 100)
            {
                throw new Exception(
                    "Họ tên không được vượt quá 100 ký tự."
                );
            }

            if (!string.IsNullOrWhiteSpace(diaChi)
                && diaChi.Trim().Length > 255)
            {
                throw new Exception(
                    "Địa chỉ không được vượt quá 255 ký tự."
                );
            }
        }

        // 4. LẤY TOÀN BỘ DANH SÁCH KHÁCH HÀNG

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        // 5. TÌM KIẾM KHÁCH HÀNG

        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return dal.GetAll();
            }

            return dal.Search(keyword.Trim());
        }

        // 6. THÊM KHÁCH HÀNG

        public bool Insert(string hoTen, string soDienThoai, string diaChi)
        {
            ValidateCustomer(hoTen, diaChi);

            return dal.Insert(
                hoTen.Trim(),
                ValidatePhone(soDienThoai),
                NormalizeOptional(diaChi)
            );
        }

        // 7. CẬP NHẬT KHÁCH HÀNG

        public bool Update(int maKH, string hoTen, string soDienThoai, string diaChi)
        {
            if (maKH <= 0)
            {
                throw new Exception(
                    "Mã khách hàng không hợp lệ."
                );
            }

            ValidateCustomer(hoTen, diaChi);

            return dal.Update(
                maKH,
                hoTen.Trim(),
                ValidatePhone(soDienThoai),
                NormalizeOptional(diaChi)
            );
        }

        // 8. XÓA KHÁCH HÀNG

        public bool Delete(int maKH)
        {
            if (maKH <= 0)
            {
                throw new Exception(
                    "Mã khách hàng không hợp lệ."
                );
            }

            return dal.Delete(maKH);
        }
    }
}
