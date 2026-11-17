using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.Models;

namespace VinMart.DAL
{
    internal class HoaDonDAL
    {
        public int ThanhToan(
            int maNV,
            string phuongThucTT,
            List<ChiTietHoaDon> gioHang)
        {
            if (maNV <= 0)
                throw new Exception("Mã nhân viên không hợp lệ.");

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
                            VALUES (@MaNV, NULL, 0, @PhuongThucTT)";

                        int maHD;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoaDon, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                            cmd.Parameters.Add("@PhuongThucTT", SqlDbType.NVarChar, 30)
                                .Value = phuongThucTT;

                            maHD = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Lưu từng sản phẩm và trừ tồn kho
                        foreach (ChiTietHoaDon item in gioHang)
                        {
                            if (item.MaSanPham <= 0 ||
                                item.SoLuong <= 0 ||
                                item.DonGia < 0)
                            {
                                throw new Exception("Dữ liệu giỏ hàng không hợp lệ.");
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
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
