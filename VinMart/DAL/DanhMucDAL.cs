using Microsoft.Win32.SafeHandles;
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
    public class DanhMucDAL
    {
        // 1. Lấy toàn bộ danh sách danh mục 
        public DataTable LayDanhSach()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "Select MaDM, TenDM, Mota From DanhMuc order by MaDM"; // sắp xếp MaDM lên đầu 
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // 2. Thêm danh mục mới - MaDM tự tăng
        public bool Them(DanhMuc dm)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "Insert into DanhMuc(TenDM,MoTa) values (@TenDM, @MoTa)";        
                SqlCommand cmd = new SqlCommand(sql,conn); // đóng gói câu lệnh và truyền về conn
                // truyền tham số 
                cmd.Parameters.AddWithValue("@TenDM", dm.TenDM);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(dm.MoTa) 
                    ? (object)DBNull.Value : dm.MoTa); // 3 ngoi
                conn.Open();
                return cmd.ExecuteNonQuery() > 0; //kiểm thử nếu thêm được + 1

            }
        }

        // 3. Sửa danh mục - Cần cả MaDM để xác định cần sửa 
        public bool Sua(DanhMuc dm)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "Update DanhMuc set TenDM = @TenDM , MoTa = @MoTa where MaDM = @MaDM";
                SqlCommand cmd = new SqlCommand(sql,conn);
                cmd.Parameters.AddWithValue("@MaDM", dm.MaDM);
                cmd.Parameters.AddWithValue("@TenDM", dm.TenDM);
                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(dm.MoTa) ?
                    (object)DBNull.Value : dm.MoTa);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }       
        }

        // 4. Xóa danh mục - Chỉ cần MaDM 
        public bool Xoa(DanhMuc dm)
        {
            using (SqlConnection conn = DbConnection.GetConnection()) 
            {
                string sql = "Delete from DanhMuc where MaDM = @MaDM";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDM", dm.MaDM);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;

            }
        }
    }        
}
