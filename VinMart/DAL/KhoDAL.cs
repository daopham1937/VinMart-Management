using System;
using System.Data;
using System.Data.SqlClient;

namespace VinMart.DAL
{
    public class KhoDAL
    {
        // 1. Lấy danh sách sản phẩm trong kho
        public DataTable LayDanhSachTonKho()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"
                    SELECT
                        sp.MaSP,
                        sp.TenSP,
                        dm.TenDM,
                        sp.SoLuongTon,
                        sp.TrangThai,
                        sp.DonViTinh
                    FROM SanPham sp
                    LEFT JOIN DanhMuc dm
                        ON sp.MaDM = dm.MaDM
                    ORDER BY sp.MaSP";

                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // 2. Tìm kiếm sản phẩm trong kho
        public DataTable TimKiemTonKho(string tuKhoa)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"
                    SELECT
                        sp.MaSP,
                        sp.TenSP,
                        dm.TenDM,
                        sp.SoLuongTon,
                        sp.TrangThai,
                        sp.DonViTinh
                    FROM SanPham sp
                    LEFT JOIN DanhMuc dm
                        ON sp.MaDM = dm.MaDM
                    WHERE CAST(sp.MaSP AS NVARCHAR(20)) LIKE @TuKhoa
                        OR sp.TenSP LIKE @TuKhoa
                    ORDER BY sp.MaSP";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(
                        "@TuKhoa", SqlDbType.NVarChar, 255
                    ).Value = "%" + tuKhoa + "%";

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 3. Cập nhật số lượng tồn kho
        public bool CapNhatKho(int maSP, int soLuongNhap)
        {
            if (soLuongNhap <= 0)
                return false;

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"
                    UPDATE SanPham
                    SET SoLuongTon = SoLuongTon + @SoLuongNhap
                    WHERE MaSP = @MaSP
                        AND TrangThai = 1";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add(
                        "@MaSP", SqlDbType.Int
                    ).Value = maSP;

                    cmd.Parameters.Add(
                        "@SoLuongNhap", SqlDbType.Int
                    ).Value = soLuongNhap;

                    if (conn.State != ConnectionState.Open)
                        conn.Open();

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}