using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace VinMart.DAL
{
    internal class KhachHangDAL
    {
        public DataTable GetAll()
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"
            SELECT MaKH, HoTen, SoDienThoai, DiaChi
            FROM KhachHang
            ORDER BY MaKH DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }
        public DataTable Search(string keyword)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"
            SELECT MaKH, HoTen, SoDienThoai, DiaChi
            FROM KhachHang
            WHERE HoTen LIKE @Keyword
               OR SoDienThoai LIKE @Keyword
            ORDER BY MaKH DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public bool Insert(string hoTen, string soDienThoai, string diaChi)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"
            IF @SoDienThoai IS NOT NULL
             AND EXISTS (SELECT 1 FROM KhachHang WHERE SoDienThoai = @SoDienThoai)
              THROW 50001, N'Số điện thoại này đã tồn tại.', 1;

            INSERT INTO KhachHang (HoTen, SoDienThoai, DiaChi)
              VALUES (@HoTen, @SoDienThoai, @DiaChi)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmd.Parameters.AddWithValue("@SoDienThoai",
                        string.IsNullOrWhiteSpace(soDienThoai)
                            ? (object)DBNull.Value
                            : soDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi",
                        string.IsNullOrWhiteSpace(diaChi)
                            ? (object)DBNull.Value
                            : diaChi);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Update(int maKH, string hoTen, string soDienThoai, string diaChi)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"
            UPDATE KhachHang
            SET HoTen = @HoTen,
                SoDienThoai = @SoDienThoai,
                DiaChi = @DiaChi
            WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.Parameters.AddWithValue("@HoTen", hoTen);
                    cmd.Parameters.AddWithValue("@SoDienThoai",
                        string.IsNullOrWhiteSpace(soDienThoai)
                            ? (object)DBNull.Value
                            : soDienThoai);
                    cmd.Parameters.AddWithValue("@DiaChi",
                        string.IsNullOrWhiteSpace(diaChi)
                            ? (object)DBNull.Value
                            : diaChi);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Delete(int maKH)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string query = @"
            DELETE FROM KhachHang
            WHERE MaKH = @MaKH";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);

                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }

}
