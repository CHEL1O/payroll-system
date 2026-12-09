using System;
using System.Data;
using System.Data.SqlClient;

namespace PayrollSystem
{
    public static class Lookups
    {
        public static DataTable Employees()
        {
            return Query(
                "SELECT EmployeeId, LastName + N' ' + FirstName + ISNULL(N' ' + MiddleName, N'') AS FullName " +
                "FROM dbo.Employees ORDER BY LastName, FirstName");
        }

        public static DataTable Periods()
        {
            return Query(
                "SELECT PeriodId, CAST(Year AS nvarchar(4)) + N'-' + " +
                "RIGHT(N'0' + CAST(Month AS nvarchar(2)), 2) AS PeriodName, WorkDaysNorm " +
                "FROM dbo.PayPeriods ORDER BY Year, Month");
        }

        public static DataTable Query(string sql)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }
    }
}
