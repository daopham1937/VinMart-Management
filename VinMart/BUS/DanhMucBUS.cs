using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VinMart.DAL;
using VinMart.Models;

namespace VinMart.BUS
{
    public class DanhMucBUS
    {
        private DanhMucDAL dal = new DanhMucDAL();

        // 1. Lấy danh sách 
        public DataTable LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        // 2. Thêm danh mục 

        public bool Them(DanhMuc dm)
        {
            if (string.IsNullOrWhiteSpace(dm.TenDM)) 
            {
                return false;
            }
            dm.TenDM = dm.TenDM.Trim(); // loại space nếu có 
            return dal.Them(dm);
        }

        // 3. Sửa danh mục 

        public bool  Sua(DanhMuc dm)
        {
            if (dm.MaDM <= 0 || string.IsNullOrWhiteSpace(dm.TenDM))
            {
                return false;
            }
            dm.TenDM = dm.TenDM.Trim();
            return dal.Sua(dm);
        }

        // 4. Xóa danh mục 
        public bool Xoa(DanhMuc dm)
        {
            if(dm.MaDM <= 0)
            {
                return false;
            }
            return dal.Xoa(dm);
        }
    }
}
