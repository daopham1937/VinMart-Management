using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.Models;
using VinMart.DAL;

namespace VinMart.BUS
{
    internal class BanHangBUS
    {
        private SanPhamDAL sanPhamDAL = new SanPhamDAL();

        public List<SanPham> LayDanhSachSanPham()
        {
            return sanPhamDAL.LayDanhSachSanPham();
        }
        public List<SanPham> LaySanPhamMau()
        {
            List<SanPham> danhSach = new List<SanPham>();

            danhSach.Add(new SanPham
            {
                MaSanPham = 1,
                TenSanPham = "Sữa Vinamilk",
                DonGia = 12000,
                SoLuongTon = 50
            });

            danhSach.Add(new SanPham
            {
                MaSanPham = 2,
                TenSanPham = "Mì Hảo Hảo",
                DonGia = 4000,
                SoLuongTon = 100
            });

            danhSach.Add(new SanPham
            {
                MaSanPham = 3,
                TenSanPham = "Coca Cola",
                DonGia = 10000,
                SoLuongTon = 30
            });

            return danhSach;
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
                x => x.MaSanPham == sanPham.MaSanPham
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
                    MaSanPham = sanPham.MaSanPham,
                    TenSanPham = sanPham.TenSanPham,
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
        public List<SanPham> TimKiemSanPham(string tuKhoa)
        {
            List<SanPham> danhSach = LayDanhSachSanPham();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                return danhSach;
            }

            tuKhoa = tuKhoa.Trim();

            return danhSach.Where(sp =>
                sp.MaSanPham.ToString().Contains(tuKhoa)
                ||
                sp.TenSanPham.IndexOf(
                    tuKhoa,
                    StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        private HoaDonDAL hoaDonDAL = new HoaDonDAL();

        public int ThanhToan(int maNV, string phuongThucTT)
        {
            if (gioHang.Count == 0)
            {
                throw new Exception("Giỏ hàng đang trống!");
            }

            int maHD = hoaDonDAL.ThanhToan(
                maNV,
                phuongThucTT,
                gioHang.ToList()
            );

            // Chỉ xóa giỏ hàng sau khi SQL Server lưu thành công
            gioHang.Clear();

            return maHD;
        }
    }
}
