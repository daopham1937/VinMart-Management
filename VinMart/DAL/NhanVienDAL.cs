
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace VinMart.DAL
{
    internal class NhanVienDAL
    {
        // Lấy danh sách tất cả nhân viên từ SQL Server
        public DataTable LayDanhSachNhanVien()
        {
            string sql = @"
                SELECT MaNV, HoTen, GioiTinh, NgaySinh,
                       SoDienThoai, DiaChi, ChucVu, TrangThai
                FROM dbo.NhanVien
                ORDER BY MaNV DESC";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, conn))
            {
                DataTable dt = new DataTable();

                adapter.Fill(dt);

                return dt;
            }
        }
        public bool ThemNhanVien(
            string hoTen,
            string gioiTinh,
            DateTime? ngaySinh,
            string soDienThoai,
            string diaChi,
            string chucVu,
            bool trangThai)
        {
            string sql = @"
        INSERT INTO dbo.NhanVien
        (HoTen, GioiTinh, NgaySinh, SoDienThoai,
         DiaChi, ChucVu, TrangThai)
        VALUES
        (@HoTen, @GioiTinh, @NgaySinh, @SoDienThoai,
         @DiaChi, @ChucVu, @TrangThai)";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                    .Value = hoTen;

                cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10)
                    .Value = (object)gioiTinh ?? DBNull.Value;

                cmd.Parameters.Add("@NgaySinh", SqlDbType.Date)
                    .Value = ngaySinh.HasValue
                        ? (object)ngaySinh.Value.Date
                        : DBNull.Value;

                cmd.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15)
                    .Value = (object)soDienThoai ?? DBNull.Value;

                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 255)
                    .Value = (object)diaChi ?? DBNull.Value;

                cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50)
                    .Value = chucVu;

                cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                    .Value = trangThai;

                conn.Open();

                return cmd.ExecuteNonQuery() == 1;
            }
        }


        public bool SuaNhanVien(
            int maNV,
            string hoTen,
            string gioiTinh,
            DateTime? ngaySinh,
            string soDienThoai,
            string diaChi,
            string chucVu,
            bool trangThai)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string sql = @"
                    UPDATE dbo.NhanVien
                    SET HoTen = @HoTen,
                        GioiTinh = @GioiTinh,
                        NgaySinh = @NgaySinh,
                        SoDienThoai = @SoDienThoai,
                        DiaChi = @DiaChi,
                        ChucVu = @ChucVu,
                        TrangThai = @TrangThai
                    WHERE MaNV = @MaNV";

                        int soDong;

                        using (SqlCommand cmd = new SqlCommand(
                            sql, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                                .Value = maNV;

                            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                                .Value = hoTen;

                            cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10)
                                .Value = (object)gioiTinh ?? DBNull.Value;

                            cmd.Parameters.Add("@NgaySinh", SqlDbType.Date)
                                .Value = ngaySinh.HasValue
                                    ? (object)ngaySinh.Value.Date
                                    : DBNull.Value;

                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.VarChar, 15)
                                .Value = (object)soDienThoai ?? DBNull.Value;

                            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 255)
                                .Value = (object)diaChi ?? DBNull.Value;

                            cmd.Parameters.Add("@ChucVu", SqlDbType.NVarChar, 50)
                                .Value = chucVu;

                            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                                .Value = trangThai;

                            soDong = cmd.ExecuteNonQuery();
                        }

                        if (soDong != 1)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // Nếu nhân viên ngừng hoạt động,
                        // tự động khóa tài khoản liên kết
                        if (!trangThai)
                        {
                            string sqlTaiKhoan = @"
                        UPDATE dbo.TaiKhoan
                        SET TrangThai = 0
                        WHERE MaNV = @MaNV";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlTaiKhoan, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                                    .Value = maNV;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public bool CapNhatTrangThai(int maNV, bool trangThai)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Cập nhật trạng thái nhân viên
                        string sqlNhanVien = @"
                    UPDATE dbo.NhanVien
                    SET TrangThai = @TrangThai
                    WHERE MaNV = @MaNV";

                        int soDong;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlNhanVien, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                                .Value = maNV;

                            cmd.Parameters.Add("@TrangThai", SqlDbType.Bit)
                                .Value = trangThai;

                            soDong = cmd.ExecuteNonQuery();
                        }

                        if (soDong != 1)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        // 2. Nếu ngừng hoạt động nhân viên
                        // thì khóa tài khoản liên kết
                        if (!trangThai)
                        {
                            string sqlTaiKhoan = @"
                        UPDATE dbo.TaiKhoan
                        SET TrangThai = 0
                        WHERE MaNV = @MaNV";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlTaiKhoan, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                                    .Value = maNV;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Xác nhận cả hai cập nhật
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public bool XoaNhanVien(int maNV)
        {
            string sql = @"
        IF EXISTS (
            SELECT 1 FROM dbo.HoaDon
            WHERE MaNV = @MaNV
        )
        BEGIN
            THROW 50001,
            N'Nhân viên đã lập hóa đơn, không thể xóa!', 1;
        END;

        IF EXISTS (
            SELECT 1 FROM dbo.TaiKhoan
            WHERE MaNV = @MaNV
        )
        BEGIN
            THROW 50002,
            N'Vui lòng xóa tài khoản liên kết trước!', 1;
        END;

        DELETE FROM dbo.NhanVien
        WHERE MaNV = @MaNV;";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaNV", SqlDbType.Int)
                    .Value = maNV;

                conn.Open();

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public DataTable TimKiemNhanVien(string tuKhoa)
        {
            string sql = @"
        SELECT MaNV, HoTen, GioiTinh, NgaySinh,
               SoDienThoai, DiaChi, ChucVu, TrangThai
        FROM dbo.NhanVien
        WHERE HoTen LIKE @TuKhoa
           OR SoDienThoai LIKE @TuKhoa
        ORDER BY MaNV DESC";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 200)
                    .Value = "%" + tuKhoa + "%";

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

    }
}
