using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace VinMart.DAL
{
    internal class ThongKeDAL
    {
        private readonly string connectionString;

        public ThongKeDAL()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["VinMartDB"];

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    "Không tìm thấy chuỗi kết nối VinMartDB hoặc chuỗi kết nối không hợp lệ trong App.config.");
            }

            connectionString = settings.ConnectionString;
        }

        private DataTable ThucThiTruyVan(string sql)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(dt);
            }

            return dt;
        }

        public DataTable LayThongKeTongQuan()
        {
            string sql = @"
                SELECT
                    ISNULL(SUM(TongTien), 0) AS TongDoanhThu,
                    COUNT_BIG(*) AS TongHoaDon,
                    ISNULL(
                        (SELECT SUM(CONVERT(BIGINT, SoLuong))
                         FROM dbo.ChiTietHoaDon), 0
                    ) AS TongSanPhamDaBan,
                    ISNULL(AVG(TongTien), 0) AS DoanhThuBinhQuan
                FROM dbo.HoaDon;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayDoanhThuTheoNgay()
        {
            string sql = @"
                SELECT
                    CAST(NgayLap AS DATE) AS Ngay,
                    SUM(TongTien) AS DoanhThu
                FROM dbo.HoaDon
                GROUP BY CAST(NgayLap AS DATE)
                ORDER BY Ngay ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayDoanhThuTheoThang()
        {
            string sql = @"
                SELECT
                    YEAR(NgayLap) AS Nam,
                    MONTH(NgayLap) AS Thang,
                    SUM(TongTien) AS DoanhThu
                FROM dbo.HoaDon
                GROUP BY YEAR(NgayLap), MONTH(NgayLap)
                ORDER BY Nam ASC, Thang ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayDoanhThuTheoNam()
        {
            string sql = @"
                SELECT
                    YEAR(NgayLap) AS Nam,
                    SUM(TongTien) AS DoanhThu
                FROM dbo.HoaDon
                GROUP BY YEAR(NgayLap)
                ORDER BY Nam ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayTop10SanPham()
        {
            string sql = @"
                SELECT TOP (10)
                    sp.MaSP,
                    sp.TenSP,
                    SUM(CONVERT(BIGINT, ct.SoLuong)) AS SoLuongDaBan,
                    SUM(ct.ThanhTien) AS DoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.SanPham sp
                    ON ct.MaSP = sp.MaSP
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY
                    SoLuongDaBan DESC,
                    sp.TenSP ASC,
                    sp.MaSP ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayTop10SanPhamDoanhThu()
        {
            string sql = @"
                SELECT TOP (10)
                    sp.MaSP,
                    sp.TenSP,
                    SUM(ct.ThanhTien) AS DoanhThu,
                    SUM(CONVERT(BIGINT, ct.SoLuong)) AS SoLuongDaBan
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.SanPham sp
                    ON ct.MaSP = sp.MaSP
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY
                    DoanhThu DESC,
                    sp.TenSP ASC,
                    sp.MaSP ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayThongKeTheoDanhMuc()
        {
            string sql = @"
                SELECT
                    dm.MaDM,
                    dm.TenDM,
                    SUM(CONVERT(BIGINT, ct.SoLuong)) AS SoLuongDaBan,
                    SUM(ct.ThanhTien) AS DoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.SanPham sp
                    ON ct.MaSP = sp.MaSP
                INNER JOIN dbo.DanhMuc dm
                    ON sp.MaDM = dm.MaDM
                GROUP BY dm.MaDM, dm.TenDM
                ORDER BY
                    DoanhThu DESC,
                    dm.TenDM ASC,
                    dm.MaDM ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayThongKePhuongThucThanhToan()
        {
            string sql = @"
                SELECT
                    PhuongThucTT,
                    COUNT_BIG(*) AS SoHoaDon,
                    SUM(TongTien) AS TongDoanhThu
                FROM dbo.HoaDon
                GROUP BY PhuongThucTT
                ORDER BY
                    TongDoanhThu DESC,
                    PhuongThucTT ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayThongKeHoaDonTheoNgay()
        {
            string sql = @"
                SELECT
                    CAST(NgayLap AS DATE) AS Ngay,
                    COUNT_BIG(*) AS SoHoaDon
                FROM dbo.HoaDon
                GROUP BY CAST(NgayLap AS DATE)
                ORDER BY Ngay ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LaySanPhamChuaBan()
        {
            string sql = @"
                SELECT
                    sp.MaSP,
                    sp.TenSP,
                    sp.DonViTinh,
                    sp.DonGia,
                    sp.SoLuongTon
                FROM dbo.SanPham sp
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.ChiTietHoaDon ct
                    WHERE ct.MaSP = sp.MaSP
                )
                ORDER BY sp.TenSP ASC, sp.MaSP ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayKhachHangMuaNhieuNhat()
        {
            string sql = @"
                SELECT TOP (10)
                    kh.MaKH,
                    kh.HoTen,
                    kh.SoDienThoai,
                    COUNT_BIG(hd.MaHD) AS SoHoaDon,
                    SUM(hd.TongTien) AS TongTienMua
                FROM dbo.KhachHang kh
                INNER JOIN dbo.HoaDon hd
                    ON kh.MaKH = hd.MaKH
                GROUP BY
                    kh.MaKH,
                    kh.HoTen,
                    kh.SoDienThoai
                ORDER BY
                    TongTienMua DESC,
                    kh.MaKH ASC;";

            return ThucThiTruyVan(sql);
        }

        public DataTable LayDoanhThuTheoNhanVien()
        {
            string sql = @"
                SELECT
                    nv.MaNV,
                    nv.HoTen,
                    COUNT_BIG(hd.MaHD) AS SoHoaDon,
                    SUM(hd.TongTien) AS TongDoanhThu
                FROM dbo.NhanVien nv
                INNER JOIN dbo.HoaDon hd
                    ON nv.MaNV = hd.MaNV
                GROUP BY nv.MaNV, nv.HoTen
                ORDER BY
                    TongDoanhThu DESC,
                    nv.MaNV ASC;";

            return ThucThiTruyVan(sql);
        }
    }
}
