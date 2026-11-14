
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

    }
}
