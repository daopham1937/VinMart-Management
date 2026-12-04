using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using VinMart.DAL;
using VinMart.Models;

namespace VinMart.BUS
{
    internal class BanHangBUS
    {
        private readonly SanPhamDAL sanPhamDAL = new SanPhamDAL();
        private readonly HoaDonDAL hoaDonDAL = new HoaDonDAL();

        private readonly List<ChiTietHoaDon> gioHang =
            new List<ChiTietHoaDon>();

        // 1. Chuyển dữ liệu từ DataTable sang List
        private List<SanPham> ChuyenDanhSachSanPham(DataTable dt)
        {
            List<SanPham> danhSach = new List<SanPham>();

            foreach (DataRow row in dt.Rows)
            {
                if (!Convert.ToBoolean(row["TrangThai"]))
                    continue;

                danhSach.Add(new SanPham
                {
                    MaSP = Convert.ToInt32(row["MaSP"]),
                    MaDM = Convert.ToInt32(row["MaDM"]),
                    TenSP = row["TenSP"].ToString(),
                    DonViTinh = row["DonViTinh"].ToString(),
                    DonGia = Convert.ToDecimal(row["DonGia"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }

            return danhSach;
        }

        // 2. Lấy danh sách sản phẩm từ database
        public List<SanPham> LayDanhSachSanPham()
        {
            return ChuyenDanhSachSanPham(
                sanPhamDAL.LayDanhSach());
        }

        // 3. Tìm kiếm sản phẩm
        public List<SanPham> TimKiemSanPham(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return LayDanhSachSanPham();

            return ChuyenDanhSachSanPham(
                sanPhamDAL.TimKiem(tuKhoa.Trim()));
        }

        // 4. Lấy danh sách giỏ hàng
        public List<ChiTietHoaDon> LayGioHang()
        {
            return gioHang.Select(item => new ChiTietHoaDon
            {
                MaSanPham = item.MaSanPham,
                TenSanPham = item.TenSanPham,
                DonGia = item.DonGia,
                SoLuong = item.SoLuong
            }).ToList();
        }

        // 5. Thêm sản phẩm vào giỏ hàng
        public void ThemVaoGio(SanPham sanPham, int soLuong)
        {
            if (sanPham == null)
                throw new Exception("Bạn chưa chọn sản phẩm!");

            if (soLuong <= 0)
                throw new Exception(
                    "Bạn hãy thêm số lượng sản phẩm!");

            if (sanPham.MaSP <= 0 ||
                sanPham.DonGia < 0 ||
                sanPham.SoLuongTon < 0)
            {
                throw new Exception(
                    "Dữ liệu sản phẩm không hợp lệ!");
            }

            if (!sanPham.TrangThai)
                throw new Exception("Sản phẩm đã ngừng bán!");

            ChiTietHoaDon chiTiet = gioHang.FirstOrDefault(
                x => x.MaSanPham == sanPham.MaSP);

            int soLuongDaThem =
                chiTiet == null ? 0 : chiTiet.SoLuong;

            if (soLuong > sanPham.SoLuongTon - soLuongDaThem)
            {
                throw new Exception(
                    "Số lượng mua vượt quá số lượng tồn kho!");
            }

            if (chiTiet != null)
            {
                if (chiTiet.DonGia != sanPham.DonGia)
                {
                    throw new Exception(
                        "Giá sản phẩm đã thay đổi. " +
                        "Vui lòng cập nhật lại giỏ hàng!");
                }

                chiTiet.SoLuong += soLuong;
            }
            else
            {
                gioHang.Add(new ChiTietHoaDon
                {
                    MaSanPham = sanPham.MaSP,
                    TenSanPham = sanPham.TenSP,
                    DonGia = sanPham.DonGia,
                    SoLuong = soLuong
                });
            }
        }
        public void LamMoiGioHang()
        {
            gioHang.Clear();
        }

        // 6. Xóa sản phẩm khỏi giỏ hàng
        public void XoaKhoiGio(int maSanPham)
        {
            if (maSanPham <= 0)
            {
                throw new Exception(
                    "Mã sản phẩm không hợp lệ!");
            }

            ChiTietHoaDon chiTiet = gioHang.FirstOrDefault(
                x => x.MaSanPham == maSanPham);

            if (chiTiet == null)
            {
                throw new Exception(
                    "Không tìm thấy sản phẩm trong giỏ hàng!");
            }

            gioHang.Remove(chiTiet);
        }

        // 7. Tính tổng tiền
        public decimal TinhTongTien()
        {
            return gioHang.Sum(x => x.ThanhTien);
        }

        // 8. Thanh toán
        public int ThanhToan(
            int maNV,
            string phuongThucTT,
            int? maKH = null)
        {
            if (maNV <= 0)
            {
                throw new Exception(
                    "Mã nhân viên không hợp lệ.");
            }

            if (maKH.HasValue && maKH.Value <= 0)
            {
                throw new Exception(
                    "Mã khách hàng không hợp lệ.");
            }

            if (gioHang.Count == 0)
            {
                throw new Exception(
                    "Giỏ hàng đang trống!");
            }

            if (phuongThucTT != "Tiền mặt" &&
                phuongThucTT != "Chuyển khoản")
            {
                throw new Exception(
                    "Phương thức thanh toán không hợp lệ!");
            }

            int maHD = hoaDonDAL.ThanhToan(
                maNV,
                phuongThucTT,
                LayGioHang(),
                maKH);

            gioHang.Clear();

            return maHD;
        }
    }
}