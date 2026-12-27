using System;
using System.Data.SqlClient;

namespace HRManagementSystem.Data
{
    public class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Data Source=DESKTOP-U64M9A6\SQL_2014;
              Initial Catalog=HRManagementDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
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