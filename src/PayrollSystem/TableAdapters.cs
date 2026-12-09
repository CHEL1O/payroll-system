using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace PayrollSystem
{
    public sealed class ColumnInfo
    {
        public string Name;
        public bool IsIdentity;
        public bool AllowNull;
        public SqlDbType SqlType;

        public ColumnInfo(string name, bool isIdentity, bool allowNull, SqlDbType sqlType)
        {
            Name = name;
            IsIdentity = isIdentity;
            AllowNull = allowNull;
            SqlType = sqlType;
        }
    }

    public class SqlTableAdapter
    {
        private readonly string tableName;
        private readonly string keyColumn;
        private readonly ColumnInfo[] columns;

        public SqlTableAdapter(string tableName, string keyColumn, params ColumnInfo[] columns)
        {
            this.tableName = tableName;
            this.keyColumn = keyColumn;
            this.columns = columns;
        }

        private string ColumnList
        {
            get { return string.Join(", ", columns.Select(c => "[" + c.Name + "]").ToArray()); }
        }

        public void Fill(DataTable table)
        {
            FillBy(table, null);
        }

        public void FillBy(DataTable table, string where, params SqlParameter[] parameters)
        {
            string sql = "SELECT " + ColumnList + " FROM dbo.[" + tableName + "]";
            if (!string.IsNullOrEmpty(where))
                sql += " WHERE " + where;
            sql += " ORDER BY [" + keyColumn + "]";
            using (SqlConnection cn = Db.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    table.Clear();
                    da.Fill(table);
                }
            }
        }

        public int Update(DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
                return 0;
            using (SqlConnection cn = Db.CreateConnection())
            using (SqlDataAdapter da = new SqlDataAdapter())
            {
                da.InsertCommand = BuildInsert(cn);
                da.UpdateCommand = BuildUpdate(cn);
                da.DeleteCommand = BuildDelete(cn);
                return da.Update(table);
            }
        }

        private SqlCommand BuildInsert(SqlConnection cn)
        {
            ColumnInfo[] cols = columns.Where(c => !c.IsIdentity).ToArray();
            string names = string.Join(", ", cols.Select(c => "[" + c.Name + "]").ToArray());
            string values = string.Join(", ", cols.Select(c => "@" + c.Name).ToArray());
            SqlCommand cmd = new SqlCommand("INSERT INTO dbo.[" + tableName + "] (" + names + ") VALUES (" + values + ")", cn);
            foreach (ColumnInfo c in cols)
            {
                SqlParameter p = new SqlParameter("@" + c.Name, c.SqlType);
                if (c.SqlType == SqlDbType.Decimal) { p.Precision = 18; p.Scale = 2; }
                p.SourceColumn = c.Name;
                p.SourceVersion = DataRowVersion.Current;
                cmd.Parameters.Add(p);
            }
            cmd.UpdatedRowSource = UpdateRowSource.None;
            return cmd;
        }

        private SqlCommand BuildUpdate(SqlConnection cn)
        {
            ColumnInfo[] cols = columns.Where(c => !c.IsIdentity).ToArray();
            string sets = string.Join(", ", cols.Select(c => "[" + c.Name + "] = @" + c.Name).ToArray());
            SqlCommand cmd = new SqlCommand("UPDATE dbo.[" + tableName + "] SET " + sets + " WHERE [" + keyColumn + "] = @Original_" + keyColumn, cn);
            foreach (ColumnInfo c in cols)
            {
                SqlParameter p = new SqlParameter("@" + c.Name, c.SqlType);
                if (c.SqlType == SqlDbType.Decimal) { p.Precision = 18; p.Scale = 2; }
                p.SourceColumn = c.Name;
                p.SourceVersion = DataRowVersion.Current;
                cmd.Parameters.Add(p);
            }
            SqlParameter key = new SqlParameter("@Original_" + keyColumn, SqlDbType.Int);
            key.SourceColumn = keyColumn;
            key.SourceVersion = DataRowVersion.Original;
            cmd.Parameters.Add(key);
            cmd.UpdatedRowSource = UpdateRowSource.None;
            return cmd;
        }

        private SqlCommand BuildDelete(SqlConnection cn)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM dbo.[" + tableName + "] WHERE [" + keyColumn + "] = @Original_" + keyColumn, cn);
            SqlParameter key = new SqlParameter("@Original_" + keyColumn, SqlDbType.Int);
            key.SourceColumn = keyColumn;
            key.SourceVersion = DataRowVersion.Original;
            cmd.Parameters.Add(key);
            cmd.UpdatedRowSource = UpdateRowSource.None;
            return cmd;
        }
    }

    public partial class RolesTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public RolesTableAdapter()
        {
            adapter = new SqlTableAdapter("Roles", "RoleId",
                new ColumnInfo("RoleId", true, false, SqlDbType.Int),
                new ColumnInfo("Code", false, false, SqlDbType.NVarChar),
                new ColumnInfo("Name", false, false, SqlDbType.NVarChar));
        }

        public void Fill(PayrollDataSet.RolesDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.RolesDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class DepartmentsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public DepartmentsTableAdapter()
        {
            adapter = new SqlTableAdapter("Departments", "DepartmentId",
                new ColumnInfo("DepartmentId", true, false, SqlDbType.Int),
                new ColumnInfo("Name", false, false, SqlDbType.NVarChar),
                new ColumnInfo("Description", false, true, SqlDbType.NVarChar));
        }

        public void Fill(PayrollDataSet.DepartmentsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.DepartmentsDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class PositionsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public PositionsTableAdapter()
        {
            adapter = new SqlTableAdapter("Positions", "PositionId",
                new ColumnInfo("PositionId", true, false, SqlDbType.Int),
                new ColumnInfo("Title", false, false, SqlDbType.NVarChar),
                new ColumnInfo("BaseSalary", false, false, SqlDbType.Decimal));
        }

        public void Fill(PayrollDataSet.PositionsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.PositionsDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class EmployeesTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public EmployeesTableAdapter()
        {
            adapter = new SqlTableAdapter("Employees", "EmployeeId",
                new ColumnInfo("EmployeeId", true, false, SqlDbType.Int),
                new ColumnInfo("LastName", false, false, SqlDbType.NVarChar),
                new ColumnInfo("FirstName", false, false, SqlDbType.NVarChar),
                new ColumnInfo("MiddleName", false, true, SqlDbType.NVarChar),
                new ColumnInfo("DepartmentId", false, false, SqlDbType.Int),
                new ColumnInfo("PositionId", false, false, SqlDbType.Int),
                new ColumnInfo("Salary", false, false, SqlDbType.Decimal),
                new ColumnInfo("HireDate", false, false, SqlDbType.Date),
                new ColumnInfo("DismissalDate", false, true, SqlDbType.Date),
                new ColumnInfo("ChildrenCount", false, false, SqlDbType.Int),
                new ColumnInfo("BonusPercent", false, false, SqlDbType.Decimal),
                new ColumnInfo("Allowance", false, false, SqlDbType.Decimal),
                new ColumnInfo("IsActive", false, false, SqlDbType.Bit));
        }

        public void Fill(PayrollDataSet.EmployeesDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.EmployeesDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class UsersTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public UsersTableAdapter()
        {
            adapter = new SqlTableAdapter("Users", "UserId",
                new ColumnInfo("UserId", true, false, SqlDbType.Int),
                new ColumnInfo("Login", false, false, SqlDbType.NVarChar),
                new ColumnInfo("PasswordHash", false, false, SqlDbType.NVarChar),
                new ColumnInfo("FullName", false, false, SqlDbType.NVarChar),
                new ColumnInfo("RoleId", false, false, SqlDbType.Int),
                new ColumnInfo("EmployeeId", false, true, SqlDbType.Int),
                new ColumnInfo("IsBlocked", false, false, SqlDbType.Bit));
        }

        public void Fill(PayrollDataSet.UsersDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.UsersDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class PayPeriodsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public PayPeriodsTableAdapter()
        {
            adapter = new SqlTableAdapter("PayPeriods", "PeriodId",
                new ColumnInfo("PeriodId", true, false, SqlDbType.Int),
                new ColumnInfo("Year", false, false, SqlDbType.Int),
                new ColumnInfo("Month", false, false, SqlDbType.Int),
                new ColumnInfo("StartDate", false, false, SqlDbType.Date),
                new ColumnInfo("EndDate", false, false, SqlDbType.Date),
                new ColumnInfo("WorkDaysNorm", false, false, SqlDbType.Int),
                new ColumnInfo("IsClosed", false, false, SqlDbType.Bit),
                new ColumnInfo("CreatedAt", false, false, SqlDbType.DateTime2));
        }

        public void Fill(PayrollDataSet.PayPeriodsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.PayPeriodsDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class TimesheetsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public TimesheetsTableAdapter()
        {
            adapter = new SqlTableAdapter("Timesheets", "TimesheetId",
                new ColumnInfo("TimesheetId", true, false, SqlDbType.Int),
                new ColumnInfo("PeriodId", false, false, SqlDbType.Int),
                new ColumnInfo("EmployeeId", false, false, SqlDbType.Int),
                new ColumnInfo("WorkedDays", false, false, SqlDbType.Int),
                new ColumnInfo("SickDays", false, false, SqlDbType.Int),
                new ColumnInfo("VacationDays", false, false, SqlDbType.Int),
                new ColumnInfo("OtherDeduction", false, false, SqlDbType.Decimal),
                new ColumnInfo("Note", false, true, SqlDbType.NVarChar));
        }

        public void Fill(PayrollDataSet.TimesheetsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.TimesheetsDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class PayrollsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public PayrollsTableAdapter()
        {
            adapter = new SqlTableAdapter("Payrolls", "PayrollId",
                new ColumnInfo("PayrollId", true, false, SqlDbType.Int),
                new ColumnInfo("PeriodId", false, false, SqlDbType.Int),
                new ColumnInfo("EmployeeId", false, false, SqlDbType.Int),
                new ColumnInfo("SalaryAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("BonusAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("AllowanceAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("GrossAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("NdflAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("OtherDeduction", false, false, SqlDbType.Decimal),
                new ColumnInfo("NetAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("ContributionsAmount", false, false, SqlDbType.Decimal),
                new ColumnInfo("Status", false, false, SqlDbType.TinyInt),
                new ColumnInfo("CalculatedAt", false, false, SqlDbType.DateTime2),
                new ColumnInfo("CalculatedBy", false, true, SqlDbType.Int));
        }

        public void Fill(PayrollDataSet.PayrollsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.PayrollsDataTable table)
        {
            return adapter.Update(table);
        }
    }

    public partial class PayrollDetailsTableAdapter
    {
        private readonly SqlTableAdapter adapter;

        public PayrollDetailsTableAdapter()
        {
            adapter = new SqlTableAdapter("PayrollDetails", "DetailId",
                new ColumnInfo("DetailId", true, false, SqlDbType.Int),
                new ColumnInfo("PayrollId", false, false, SqlDbType.Int),
                new ColumnInfo("DetailType", false, false, SqlDbType.NVarChar),
                new ColumnInfo("Name", false, false, SqlDbType.NVarChar),
                new ColumnInfo("Amount", false, false, SqlDbType.Decimal));
        }

        public void Fill(PayrollDataSet.PayrollDetailsDataTable table)
        {
            adapter.Fill(table);
        }

        public int Update(PayrollDataSet.PayrollDetailsDataTable table)
        {
            return adapter.Update(table);
        }
    }

}
