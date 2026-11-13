using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using VinMart.GUI.DangNhap;
using VinMart.GUI.DangNhap;

namespace VinMart
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (VinMart.DAL.DbConnection.TestConnection())
            {
                MessageBox.Show("Kết nối SQL Server thành công!");
            }
            else
            {
                MessageBox.Show("Kết nối SQL Server thất bại!");
            }

            Application.Run(new frmDangNhap());
        }
    }
}
