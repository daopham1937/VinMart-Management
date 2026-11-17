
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
                tk.MaTK,
                tk.MaNV,
                tk.TenDangNhap,
                tk.MatKhauHash,
                tk.VaiTro,
                tk.TrangThai,
                nv.TrangThai AS TrangThaiNhanVien
            FROM dbo.TaiKhoan tk
            INNER JOIN dbo.NhanVien nv
                ON tk.MaNV = nv.MaNV
            WHERE tk.TenDangNhap = @TenDangNhap";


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

        public DataTable LayNhanVienChuaCoTaiKhoan()
        {
            DataTable dt = new DataTable();

            string sql = @"
        SELECT
            nv.MaNV,
            nv.HoTen,
            nv.ChucVu
        FROM dbo.NhanVien nv
        WHERE nv.TrangThai = 1
          AND NOT EXISTS
          (
              SELECT 1
              FROM dbo.TaiKhoan tk
              WHERE tk.MaNV = nv.MaNV
          )
        ORDER BY nv.MaNV";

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

        public bool ThemTaiKhoan(
            int maNV,
            string tenDangNhap,
            string matKhauHash,
            string vaiTro,
            bool trangThai)
        {
            string sql = @"
        INSERT INTO dbo.TaiKhoan
            (MaNV, TenDangNhap, MatKhauHash, VaiTro, TrangThai)
        VALUES
            (@MaNV, @TenDangNhap, @MatKhauHash, @VaiTro, @TrangThai)";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;

                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                        .Value = tenDangNhap;

                    cmd.Parameters.Add("@MatKhauHash", SqlDbType.VarChar, 255)
                        .Value = matKhauHash;

                    cmd.Parameters.Add("@VaiTro", SqlDbType.VarChar, 20)
                        .Value = vaiTro;

                    cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                        .Value = trangThai;

                    conn.Open();

                    return cmd.ExecuteNonQuery() == 1;
                }
            }
        }

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM dbo.TaiKhoan
        WHERE TenDangNhap = @TenDangNhap";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                        .Value = tenDangNhap;

                    conn.Open();

                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());

                    return soLuong > 0;
                }
            }
        }
        public bool KiemTraTenDangNhapTrungKhiSua(
            int maTK,
            string tenDangNhap)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM dbo.TaiKhoan
        WHERE TenDangNhap = @TenDangNhap
          AND MaTK <> @MaTK";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;

                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                    .Value = tenDangNhap;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }


        public bool KiemTraNhanVienDaCoTaiKhoan(int maNV)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM dbo.TaiKhoan
        WHERE MaNV = @MaNV";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;

                    conn.Open();

                    int soLuong = Convert.ToInt32(cmd.ExecuteScalar());

                    return soLuong > 0;
                }
            }
        }
        public bool NhanVienDangHoatDong(int maNV)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM dbo.NhanVien
        WHERE MaNV = @MaNV
          AND TrangThai = 1";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int).Value = maNV;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }


        public bool SuaTaiKhoan(
            int maTK,
            string tenDangNhap,
            string vaiTro,
            bool trangThai)
        {
            string sql = @"
        UPDATE dbo.TaiKhoan
        SET TenDangNhap = @TenDangNhap,
            VaiTro = @VaiTro,
            TrangThai = @TrangThai
        WHERE MaTK = @MaTK";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;

                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 50)
                    .Value = tenDangNhap;

                cmd.Parameters.Add("@VaiTro", SqlDbType.VarChar, 20)
                    .Value = vaiTro;

                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                    .Value = trangThai;

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool CapNhatTrangThai(int maTK, bool trangThai)
        {
            string sql = @"
        UPDATE dbo.TaiKhoan
        SET TrangThai = @TrangThai
        WHERE MaTK = @MaTK";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;
                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit).Value = trangThai;

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }
        public bool NhanVienDangHoatDongTheoTaiKhoan(int maTK)
        {
            string sql = @"
        SELECT COUNT(*)
        FROM dbo.TaiKhoan tk
        INNER JOIN dbo.NhanVien nv
            ON tk.MaNV = nv.MaNV
        WHERE tk.MaTK = @MaTK
          AND nv.TrangThai = 1";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.Int).Value = maTK;

                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }


        public bool DatLaiMatKhau(int maTK, string matKhauHash)
        {
            string sql = @"
        UPDATE dbo.TaiKhoan
        SET MatKhauHash = @MatKhauHash
        WHERE MaTK = @MaTK";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTK", SqlDbType.Int)
                    .Value = maTK;

                cmd.Parameters.Add("@MatKhauHash", SqlDbType.VarChar, 255)
                    .Value = matKhauHash;

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }


    }
}
