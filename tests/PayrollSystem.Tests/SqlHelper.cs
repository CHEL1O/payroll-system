using System;
using System.Data;
using System.Data.SqlClient;

namespace PayrollSystem.Tests
{
    internal static class SqlHelper
    {
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                return command.ExecuteScalar();
            }
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                return command.ExecuteNonQuery();
            }
        }

        public static int Count(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        public static decimal Sum(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }

        public static SqlParameter Int(string name, int value)
        {
            return new SqlParameter(name, SqlDbType.Int) { Value = value };
        }

        public static int PeriodId(int year, int month)
        {
            object value = Scalar(
                "SELECT PeriodId FROM dbo.PayPeriods WHERE Year = @Year AND Month = @Month",
                Int("@Year", year), Int("@Month", month));

            if (value == null || value == DBNull.Value)
                throw new InvalidOperationException("Расчетный период " + year + "-" + month + " не найден.");

            return Convert.ToInt32(value);
        }

        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters == null)
                return;

            foreach (SqlParameter parameter in parameters)
                command.Parameters.Add(parameter);
        }
    }
}
