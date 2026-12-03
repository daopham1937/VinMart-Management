using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using VinMart.Models;

namespace VinMart.DAL
{
    internal class HoaDonDAL
    {
        public int ThanhToan(
            int maNV,
            string phuongThucTT,
            List<ChiTietHoaDon> gioHang,
            int? maKH = null)
        {
            if (maNV <= 0)
            {
                throw new Exception("Mã nhân viên không hợp lệ.");
            }
            if (maKH.HasValue && maKH.Value <= 0)
                throw new Exception("Mã khách hàng không hợp lệ.");
            if (phuongThucTT != "Tiền mặt" &&
                phuongThucTT != "Chuyển khoản")
                throw new Exception("Phương thức thanh toán không hợp lệ.");

            if (gioHang == null || gioHang.Count == 0)
                throw new Exception("Giỏ hàng đang trống.");

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        decimal tongTien = 0;

                        // 1. Tạo hóa đơn mới
                        string sqlHoaDon = @"
                            INSERT INTO dbo.HoaDon
                                (MaNV, MaKH, TongTien, PhuongThucTT)
                            OUTPUT INSERTED.MaHD
                            VALUES (@MaNV, @MaKH, 0, @PhuongThucTT)";

                        int maHD;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoaDon, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                            cmd.Parameters.Add("@PhuongThucTT", SqlDbType.NVarChar, 30)
                                .Value = phuongThucTT;
                            cmd.Parameters.Add("@MaKH", SqlDbType.Int)
                                .Value = maKH.HasValue
                                ? (object)maKH.Value
                                : DBNull.Value;
                            maHD = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Lưu từng sản phẩm và trừ tồn kho
                        foreach (ChiTietHoaDon item in
                                gioHang.OrderBy(x => x.MaSanPham))
                        {
                            if (item.MaSanPham <= 0 ||
                                item.SoLuong <= 0 ||
                                item.DonGia < 0)
                            {
                                throw new Exception("Dữ liệu giỏ hàng không hợp lệ.");
                            }

                            string sqlKiemTra = @"
                                SELECT DonGia, SoLuongTon
                                FROM dbo.SanPham WITH (UPDLOCK, HOLDLOCK)
                                WHERE MaSP = @MaSP AND TrangThai = 1";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlKiemTra, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.Int)
                                    .Value = item.MaSanPham;

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        throw new Exception(
                                            "Sản phẩm mã " + item.MaSanPham +
                                            " không tồn tại hoặc đã ngừng bán.");
                                    }

                                    decimal giaHienTai =
                                        Convert.ToDecimal(reader["DonGia"]);

                                    int tonKhoHienTai =
                                        Convert.ToInt32(reader["SoLuongTon"]);

                                    if (giaHienTai != item.DonGia)
                                    {
                                        throw new Exception(
                                            "Giá sản phẩm " + item.TenSanPham +
                                            " đã thay đổi. Vui lòng tải lại sản phẩm " +
                                            "và cập nhật giỏ hàng trước khi thanh toán.");
                                    }

                                    if (tonKhoHienTai < item.SoLuong)
                                    {
                                        throw new Exception(
                                            "Sản phẩm " + item.TenSanPham +
                                            " không đủ tồn kho. Hiện còn " +
                                            tonKhoHienTai + " sản phẩm.");
                                    }
                                }
                            }

                            string sqlTruKho = @"
                                UPDATE dbo.SanPham
                                SET SoLuongTon = SoLuongTon - @SoLuong
                                WHERE MaSP = @MaSP
                                  AND TrangThai = 1
                                  AND SoLuongTon >= @SoLuong";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlTruKho, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaSP", SqlDbType.Int)
                                    .Value = item.MaSanPham;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = item.SoLuong;

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new Exception(
                                        "Sản phẩm mã " + item.MaSanPham +
                                        " không còn đủ hàng hoặc đã ngừng bán.");
                                }
                            }
                            string sqlChiTiet = @"
                                INSERT INTO dbo.ChiTietHoaDon
                                    (MaHD, MaSP, SoLuong, DonGia)
                                VALUES
                                    (@MaHD, @MaSP, @SoLuong, @DonGia)";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlChiTiet, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaHD", SqlDbType.Int)
                                    .Value = maHD;
                                cmd.Parameters.Add("@MaSP", SqlDbType.Int)
                                    .Value = item.MaSanPham;
                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = item.SoLuong;

                                SqlParameter gia = cmd.Parameters.Add(
                                    "@DonGia", SqlDbType.Decimal);
                                gia.Precision = 18;
                                gia.Scale = 2;
                                gia.Value = item.DonGia;

                                cmd.ExecuteNonQuery();
                            }

                            tongTien += item.DonGia * item.SoLuong;
                        }

                        // 3. Cập nhật tổng tiền hóa đơn
                        string sqlTongTien = @"
                            UPDATE dbo.HoaDon
                            SET TongTien = @TongTien
                            WHERE MaHD = @MaHD";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlTongTien, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaHD", SqlDbType.Int)
                                .Value = maHD;

                            SqlParameter tong = cmd.Parameters.Add(
                                "@TongTien", SqlDbType.Decimal);
                            tong.Precision = 18;
                            tong.Scale = 2;
                            tong.Value = tongTien;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return maHD;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                "Lỗi Rollback: " + rollbackEx.Message);
                        }

                        throw;
                    }
                }
            }
        }
        public DataTable LayDanhSachHoaDon()
        {
            string sql = @"
        SELECT
            hd.MaHD,
            nv.HoTen AS TenNhanVien,
            hd.NgayLap,
            hd.TongTien,
            hd.PhuongThucTT,
            hd.MaKH,
            ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
            ISNULL(kh.SoDienThoai, '') AS SoDienThoai,
            ISNULL(kh.DiaChi, N'') AS DiaChi
        FROM dbo.HoaDon hd
        INNER JOIN dbo.NhanVien nv
            ON hd.MaNV = nv.MaNV
        LEFT JOIN dbo.KhachHang kh
            ON hd.MaKH = kh.MaKH
        ORDER BY hd.NgayLap DESC, hd.MaHD DESC";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable LayChiTietHoaDon(int maHD)
        {
            string sql = @"
        SELECT
            ct.MaSP,
            sp.TenSP,
            ct.SoLuong,
            ct.DonGia,
            ct.ThanhTien
        FROM dbo.ChiTietHoaDon ct
        INNER JOIN dbo.SanPham sp
            ON ct.MaSP = sp.MaSP
        WHERE ct.MaHD = @MaHD
        ORDER BY ct.MaSP";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.Int)
                        .Value = maHD;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public DataTable TimKiemHoaDon(int maHD)
        {
            string sql = @"
        SELECT
            hd.MaHD,
            nv.HoTen AS TenNhanVien,
            hd.NgayLap,
            hd.TongTien,
            hd.PhuongThucTT,
            hd.MaKH,
            ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
            ISNULL(kh.SoDienThoai, '') AS SoDienThoai,
            ISNULL(kh.DiaChi, N'') AS DiaChi
        FROM dbo.HoaDon hd
        INNER JOIN dbo.NhanVien nv
            ON hd.MaNV = nv.MaNV
        LEFT JOIN dbo.KhachHang kh
            ON hd.MaKH = kh.MaKH
        WHERE hd.MaHD = @MaHD";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaHD", SqlDbType.Int)
                        .Value = maHD;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public DataTable TimKiemHoaDon(string tuKhoa)
        {
            string sql = @"
        SELECT
            hd.MaHD,
            nv.HoTen AS TenNhanVien,
            hd.NgayLap,
            hd.TongTien,
            hd.PhuongThucTT,
            hd.MaKH,
            ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
            ISNULL(kh.SoDienThoai, '') AS SoDienThoai,
            ISNULL(kh.DiaChi, N'') AS DiaChi
        FROM dbo.HoaDon hd
        INNER JOIN dbo.NhanVien nv
            ON hd.MaNV = nv.MaNV
        LEFT JOIN dbo.KhachHang kh
            ON hd.MaKH = kh.MaKH
        WHERE hd.MaHD = TRY_CONVERT(INT, @TuKhoa)
           OR ISNULL(kh.HoTen, N'Khách lẻ') LIKE @TimKiem
           OR kh.SoDienThoai LIKE @TimKiem
        ORDER BY hd.NgayLap DESC, hd.MaHD DESC";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 100)
                        .Value = tuKhoa;

                    string mauTimKiem = tuKhoa
                        .Replace("[", "[[]")
                        .Replace("%", "[%]")
                        .Replace("_", "[_]");

                    cmd.Parameters.Add("@TimKiem", SqlDbType.NVarChar, 302)
                        .Value = "%" + mauTimKiem + "%";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public DataTable LocHoaDonTheoNgay(
    DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
        SELECT
            hd.MaHD,
            nv.HoTen AS TenNhanVien,
            hd.NgayLap,
            hd.TongTien,
            hd.PhuongThucTT,
            hd.MaKH,
            ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
            ISNULL(kh.SoDienThoai, '') AS SoDienThoai,
            ISNULL(kh.DiaChi, N'') AS DiaChi
        FROM dbo.HoaDon hd
        INNER JOIN dbo.NhanVien nv
            ON hd.MaNV = nv.MaNV
        LEFT JOIN dbo.KhachHang kh
            ON hd.MaKH = kh.MaKH
        WHERE hd.NgayLap >= @TuNgay
          AND hd.NgayLap < @DenNgay
        ORDER BY hd.NgayLap DESC, hd.MaHD DESC";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TuNgay", SqlDbType.DateTime2)
                        .Value = tuNgay.Date;

                    cmd.Parameters.Add("@DenNgay", SqlDbType.DateTime2)
                        .Value = denNgay.Date.AddDays(1);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
