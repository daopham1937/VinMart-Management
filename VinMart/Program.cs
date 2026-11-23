
using System;
using System.Windows.Forms;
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

            var sw = System.Diagnostics.Stopwatch.StartNew();

            bool ketNoi = VinMart.DAL.DbConnection.TestConnection();

            sw.Stop();

            MessageBox.Show(
                "Thời gian kết nối SQL: " +
                sw.ElapsedMilliseconds + " ms"
            );

            if (ketNoi)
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
