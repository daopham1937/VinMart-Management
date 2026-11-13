
using System;
using System.Windows.Forms;
using VinMart.GUI.DangNhap;
using VinMart.GUI.DangNhap;

namespace VinMart
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Giữ nguyên kiểm tra kết nối SQL Server
            if (VinMart.DAL.DbConnection.TestConnection())
            {
                MessageBox.Show("Kết nối SQL Server thành công!");
            }
            else
            {
                MessageBox.Show("Kết nối SQL Server thất bại!");
                return;
            }

            // Mở form đăng nhập
            Application.Run(new frmDangNhap());
        }
    }
}
