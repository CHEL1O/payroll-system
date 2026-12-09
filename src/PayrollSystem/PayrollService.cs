using System;
using System.Data;
using System.Data.SqlClient;

namespace PayrollSystem
{
    public static class PayrollService
    {
        public static void Calculate(int periodId, int userId,
            out int employeeCount, out decimal totalGross, out decimal totalNdfl,
            out decimal totalNet, out decimal totalContributions)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand("dbo.sp_CalculatePayroll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;

                command.Parameters.Add("@PeriodId", SqlDbType.Int).Value = periodId;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                SqlParameter count = command.Parameters.Add("@EmployeeCount", SqlDbType.Int);
                count.Direction = ParameterDirection.Output;

                SqlParameter gross = command.Parameters.Add("@TotalGross", SqlDbType.Decimal);
                gross.Direction = ParameterDirection.Output;
                gross.Precision = 12;
                gross.Scale = 2;

                SqlParameter ndfl = command.Parameters.Add("@TotalNdfl", SqlDbType.Decimal);
                ndfl.Direction = ParameterDirection.Output;
                ndfl.Precision = 12;
                ndfl.Scale = 2;

                SqlParameter net = command.Parameters.Add("@TotalNet", SqlDbType.Decimal);
                net.Direction = ParameterDirection.Output;
                net.Precision = 12;
                net.Scale = 2;

                SqlParameter contributions = command.Parameters.Add("@TotalContributions", SqlDbType.Decimal);
                contributions.Direction = ParameterDirection.Output;
                contributions.Precision = 12;
                contributions.Scale = 2;

                command.ExecuteNonQuery();

                employeeCount = Convert.ToInt32(count.Value);
                totalGross = Convert.ToDecimal(gross.Value);
                totalNdfl = Convert.ToDecimal(ndfl.Value);
                totalNet = Convert.ToDecimal(net.Value);
                totalContributions = Convert.ToDecimal(contributions.Value);
            }
        }

        public static int Approve(int periodId, int userId)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand("dbo.sp_ApprovePayroll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@PeriodId", SqlDbType.Int).Value = periodId;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                SqlParameter updated = command.Parameters.Add("@Updated", SqlDbType.Int);
                updated.Direction = ParameterDirection.Output;

                command.ExecuteNonQuery();
                return Convert.ToInt32(updated.Value);
            }
        }

        public static int MarkPaid(int periodId, int userId)
        {
            using (SqlConnection connection = Db.CreateConnection())
            using (SqlCommand command = new SqlCommand("dbo.sp_MarkPayrollPaid", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@PeriodId", SqlDbType.Int).Value = periodId;
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                SqlParameter updated = command.Parameters.Add("@Updated", SqlDbType.Int);
                updated.Direction = ParameterDirection.Output;

                command.ExecuteNonQuery();
                return Convert.ToInt32(updated.Value);
            }
        }
    }
}
