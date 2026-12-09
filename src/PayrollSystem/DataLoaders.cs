using System.Data;
using System.Data.SqlClient;

namespace PayrollSystem
{
    public static class DataLoaders
    {
        public static void FillTimesheets(PayrollDataSet dataSet, int periodId)
        {
            const string sql =
                "SELECT TimesheetId, PeriodId, EmployeeId, WorkedDays, SickDays, " +
                "VacationDays, OtherDeduction, Note FROM dbo.Timesheets " +
                "WHERE PeriodId = @PeriodId ORDER BY EmployeeId";
            Fill(dataSet.Timesheets, sql, "@PeriodId", periodId);
        }

        public static void FillPayrolls(PayrollDataSet dataSet, int periodId)
        {
            const string sql =
                "SELECT PayrollId, PeriodId, EmployeeId, SalaryAmount, BonusAmount, AllowanceAmount, " +
                "GrossAmount, NdflAmount, OtherDeduction, NetAmount, ContributionsAmount, Status, " +
                "CalculatedAt, CalculatedBy FROM dbo.Payrolls WHERE PeriodId = @PeriodId ORDER BY EmployeeId";
            Fill(dataSet.Payrolls, sql, "@PeriodId", periodId);
        }

        public static void FillPayrollsForEmployee(PayrollDataSet dataSet, int employeeId)
        {
            const string sql =
                "SELECT PayrollId, PeriodId, EmployeeId, SalaryAmount, BonusAmount, AllowanceAmount, " +
                "GrossAmount, NdflAmount, OtherDeduction, NetAmount, ContributionsAmount, Status, " +
                "CalculatedAt, CalculatedBy FROM dbo.Payrolls WHERE EmployeeId = @EmployeeId ORDER BY PeriodId DESC";
            Fill(dataSet.Payrolls, sql, "@EmployeeId", employeeId);
        }

        public static void FillPayrollDetails(PayrollDataSet dataSet, int payrollId)
        {
            const string sql =
                "SELECT DetailId, PayrollId, DetailType, Name, Amount FROM dbo.PayrollDetails " +
                "WHERE PayrollId = @PayrollId ORDER BY DetailId";
            Fill(dataSet.PayrollDetails, sql, "@PayrollId", payrollId);
        }

        private static void Fill(DataTable table, string sql, string parameterName, int parameterValue)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add(parameterName, SqlDbType.Int).Value = parameterValue;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    table.Clear();
                    adapter.Fill(table);
                }
            }
        }
    }
}
