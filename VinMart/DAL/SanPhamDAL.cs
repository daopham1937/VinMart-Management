using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VinMart.Models;

namespace VinMart.DAL
{
    internal class SanPhamDAL
    {
        public List<SanPham> LayDanhSachSanPham()
        {
            List<SanPham> danhSach = new List<SanPham>();

            string sql = @"
                SELECT MaSP, TenSP, DonGia, SoLuongTon
                FROM dbo.SanPham
                WHERE TrangThai = 1
                ORDER BY MaSP";

            using (SqlConnection conn = DbConnection.GetConnection())
            {
                conn.Open();

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SanPham sanPham = new SanPham
                        {
                            MaSanPham = Convert.ToInt32(reader["MaSP"]),
                            TenSanPham = reader["TenSP"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            SoLuongTon = Convert.ToInt32(reader["SoLuongTon"])
                        };

                        danhSach.Add(sanPham);
                    }
                }
            }

            return danhSach;
        }
    }
}
