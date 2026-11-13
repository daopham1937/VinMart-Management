
using System;
using System.Data;
using System.Data.SqlClient;
using VinMart.Helpers;

namespace VinMart.DAL
{
    public class TaiKhoanDAL
    {
        public bool TaoAdminDauTien(int maNV, string matKhau)
        {
            string sql = @"
                INSERT INTO dbo.TaiKhoan
                    (MaNV, TenDangNhap, MatKhauHash, VaiTro, TrangThai)
                SELECT @MaNV, 'admin', @MatKhauHash, 'Admin', 1
                WHERE NOT EXISTS
                    (SELECT 1 FROM dbo.TaiKhoan);";

            string hash = PasswordHelper.HashPassword(matKhau);

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;
                    cmd.Parameters.Add("@MatKhauHash", SqlDbType.VarChar, 255)
                        .Value = hash;

                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        public DataRow LayTaiKhoanTheoTenDangNhap(string tenDangNhap)
        {
            string sql = @"
        SELECT
            MaTK,
            MaNV,
            TenDangNhap,
            MatKhauHash,
            VaiTro,
            TrangThai
        FROM dbo.TaiKhoan
        WHERE TenDangNhap = @TenDangNhap";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                        .Value = tenDangNhap;

                    DataTable dt = new DataTable();

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }

                    if (dt.Rows.Count == 0)
                        return null;

                    return dt.Rows[0];
                }
            }
        }

        public DataTable LayDanhSachTaiKhoan()
        {
            DataTable dt = new DataTable();

            string sql = @"
        SELECT
            tk.MaTK,
            tk.MaNV,
            nv.HoTen,
            tk.TenDangNhap,
            tk.VaiTro,
            tk.TrangThai
        FROM dbo.TaiKhoan tk
        INNER JOIN dbo.NhanVien nv
            ON tk.MaNV = nv.MaNV
        ORDER BY tk.MaTK";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }


    }
}
