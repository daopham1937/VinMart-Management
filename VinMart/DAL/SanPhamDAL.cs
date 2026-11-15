using System;
using System.Data;
using System.Data.SqlClient;
using VinMart.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VinMart.DAL
{
     public class SanPhamDAL
     {  
        // 1. Lấy danh sách sản phẩm 
        public DataTable LayDanhSach()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConnection.GetConnection()) // Tạo bảng kết nối 
            {
                string sql = @"Select sp.MaSP , sp.TenSP, sp.MaDM, dm.TenDM,
                                      sp.DonGia, sp.SoLuongTon, sp.DonViTinh, sp.TrangThai
                               From SanPham sp
                               Inner join DanhMuc dm on sp.MaDM = dm.MaDM
                               Order by sp.MaSP"; // Nối bảng SanPham với DanhMuc để lấy dm.TenDM và oder theo MaSP
                SqlDataAdapter da = new SqlDataAdapter(sql, conn); // tạo đối tượng lưu địa chỉ và câu lệnh
                // mở và chạy lệnh sql lấy thông tin 
                da.Fill(dt);
            }
            return dt;
        }

        // 2. Thêm sản phẩm
        public bool Them(SanPham sp)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"Insert into SanPham(MaDM, TenSP, DonViTinh, DonGia, SoLuongTon, TrangThai)
                               Values (@MaDM, @TenSP, @DonViTinh, @DonGia, @SoLuongTon, @TrangThai)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDM", sp.MaDM);
                cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
                cmd.Parameters.AddWithValue("@DonViTinh", sp.DonViTinh);
                cmd.Parameters.AddWithValue("@DonGia", sp.DonGia);
                cmd.Parameters.AddWithValue("@SoLuongTon", sp.SoLuongTon);
                cmd.Parameters.AddWithValue("@TrangThai", sp.TrangThai);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 3. Sửa thông tin sản phẩm 
        public bool Sua(SanPham sp)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"Update SanPham set MaDM = @MaDM, TenSP = @TenSP, DonViTinh = @DonViTinh,
                                      DonGia = @DonGia, SoLuongTon = @SoLuongTon, TrangThai = @TrangThai
                               Where MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                // Truyền tham số
                cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);
                cmd.Parameters.AddWithValue("@MaDM", sp.MaDM);
                cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
                cmd.Parameters.AddWithValue("@DonViTinh", sp.DonViTinh);
                cmd.Parameters.AddWithValue("@DonGia", sp.DonGia);
                cmd.Parameters.AddWithValue("@SoLuongTon", sp.SoLuongTon);
                cmd.Parameters.AddWithValue("@TrangThai", sp.TrangThai);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // 4. Xóa sản phẩm - MaSP
        public bool Xoa(SanPham sp)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"Delete from SanPham where MaSP = @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }    
        }

        // 5. Tìm kiếm theo Tên hoặc Mã sản phẩm 
        public DataTable TimKiem(string tuKhoa)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = @"Select sp.MaSP, sp.TenSP, sp.MaDM, dm.TenDM, sp.DonGia, 
                                      sp.SoLuongTon, sp.DonViTinh, sp.TrangThai from SanPham sp
                               Inner join DanhMuc dm On sp.MaDM = dm.MaDM 
                               Where sp.TenSP Like @TuKhoa Or Cast(sp.MaSP as nvarchar) like @TuKhoa
                               Order by sp.MaSP ";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // 6. Kiểm tra trùng tên sản phẩm (khi Sửa sẽ bỏ qua chính MaSP đang sửa)
        public bool KiemTraTrungTen(string tenSP, int maSP = 0)
        {
            using (SqlConnection conn = DbConnection.GetConnection())
            {
                string sql = "SELECT COUNT(*) FROM SanPham WHERE TenSP = @TenSP AND MaSP <> @MaSP";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                cmd.Parameters.AddWithValue("@MaSP", maSP);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }


    }
}
