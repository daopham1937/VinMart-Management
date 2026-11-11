using System;
using System.Configuration;
using System.Data.SqlClient;

namespace VinMart.DAL
{
    public static class DbConnection
    {
        private static readonly string connectionString =
            ConfigurationManager.ConnectionStrings["VinMartDB"]
            .ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}