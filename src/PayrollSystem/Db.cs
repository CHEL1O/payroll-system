using System;
using System.Configuration;
using System.Data.SqlClient;

namespace PayrollSystem
{
    public static class Db
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["PayrollConnection"];
                if (settings != null && !string.IsNullOrEmpty(settings.ConnectionString))
                    return settings.ConnectionString;

                return @"Data Source=(localdb)\PayrollInstance;Initial Catalog=PayrollDB;Integrated Security=True";
            }
        }

        public static SqlConnection CreateConnection()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }
    }
}
