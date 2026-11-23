using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.Models;

namespace VinMart.BUS
{
    internal class BanHangBUS
    {
        private SanPhamBUS sanPhamBUS = new SanPhamBUS();

        public DataTable LayDanhSachSanPham()
        {
            return sanPhamBUS.LayDanhSach();
        }
        // 2. Danh sách sản phẩm trong hóa đơn đang lập
        private List<ChiTietHoaDon> gioHang =
            new List<ChiTietHoaDon>();

        // 3. Lấy danh sách giỏ hàng
        public List<ChiTietHoaDon> LayGioHang()
        {
            return gioHang.ToList();
        }

        // 4. Thêm sản phẩm vào giỏ hàng
        public void ThemVaoGio(SanPham sanPham, int soLuong)
        {
            if (sanPham == null)
            {
                throw new Exception("Bạn chưa chọn sản phẩm!");
            }

            if (soLuong <= 0)
            {
                throw new Exception("Hãy thêm số lượng của sản phẩm");
            }

            ChiTietHoaDon chiTiet = gioHang.FirstOrDefault(
                x => x.MaSanPham == sanPham.MaSP
            );

            int soLuongDaThem =
                chiTiet == null ? 0 : chiTiet.SoLuong;

            if (soLuong + soLuongDaThem > sanPham.SoLuongTon)
            {
                throw new Exception(
                    "Số lượng mua vượt quá số lượng tồn kho!"
                );
            }

            if (chiTiet != null)
            {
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

        // 5. Tính tổng tiền hóa đơn
        public decimal TinhTongTien()
        {
            return gioHang.Sum(x => x.ThanhTien);
        }
        public void XoaKhoiGio(int maSanPham)
        {
            ChiTietHoaDon chiTiet = gioHang.FirstOrDefault(
                x => x.MaSanPham == maSanPham
            );

            if (chiTiet == null)
            {
                throw new Exception("Không tìm thấy sản phẩm trong giỏ hàng!");
            }

            gioHang.Remove(chiTiet);
        }
        public DataTable TimKiemSanPham(string tuKhoa)
        {
            DataTable dt = LayDanhSachSanPham();

            if (string.IsNullOrWhiteSpace(tuKhoa))
                return dt;

            string timKiem = tuKhoa.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            DataView dv = dt.DefaultView;

            dv.RowFilter = "TenSP LIKE '%" + timKiem + "%'";

            return dv.ToTable();
        }

    }
}
