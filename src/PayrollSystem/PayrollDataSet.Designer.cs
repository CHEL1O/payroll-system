//------------------------------------------------------------------------------
// Набор данных PayrollDataSet
// Создан для информационной системы начисления зарплаты
//------------------------------------------------------------------------------

namespace PayrollSystem
{
    [global::System.Serializable()]
    [global::System.ComponentModel.DesignerCategoryAttribute("code")]
    [global::System.ComponentModel.ToolboxItem(true)]
    public partial class PayrollDataSet : global::System.Data.DataSet
    {
        private RolesDataTable tableRoles;
        private DepartmentsDataTable tableDepartments;
        private PositionsDataTable tablePositions;
        private EmployeesDataTable tableEmployees;
        private UsersDataTable tableUsers;
        private PayPeriodsDataTable tablePayPeriods;
        private TimesheetsDataTable tableTimesheets;
        private PayrollsDataTable tablePayrolls;
        private PayrollDetailsDataTable tablePayrollDetails;

        public PayrollDataSet()
        {
            this.DataSetName = "PayrollDataSet";
            this.Prefix = "";
            this.Namespace = "http://tempuri.org/PayrollDataSet.xsd";
            this.EnforceConstraints = true;
            this.InitClass();
        }

        public RolesDataTable Roles
        {
            get { return this.tableRoles; }
        }

        public DepartmentsDataTable Departments
        {
            get { return this.tableDepartments; }
        }

        public PositionsDataTable Positions
        {
            get { return this.tablePositions; }
        }

        public EmployeesDataTable Employees
        {
            get { return this.tableEmployees; }
        }

        public UsersDataTable Users
        {
            get { return this.tableUsers; }
        }

        public PayPeriodsDataTable PayPeriods
        {
            get { return this.tablePayPeriods; }
        }

        public TimesheetsDataTable Timesheets
        {
            get { return this.tableTimesheets; }
        }

        public PayrollsDataTable Payrolls
        {
            get { return this.tablePayrolls; }
        }

        public PayrollDetailsDataTable PayrollDetails
        {
            get { return this.tablePayrollDetails; }
        }

        private void InitClass()
        {
            this.tableRoles = new RolesDataTable();
            this.Tables.Add(this.tableRoles);
            this.tableDepartments = new DepartmentsDataTable();
            this.Tables.Add(this.tableDepartments);
            this.tablePositions = new PositionsDataTable();
            this.Tables.Add(this.tablePositions);
            this.tableEmployees = new EmployeesDataTable();
            this.Tables.Add(this.tableEmployees);
            this.tableUsers = new UsersDataTable();
            this.Tables.Add(this.tableUsers);
            this.tablePayPeriods = new PayPeriodsDataTable();
            this.Tables.Add(this.tablePayPeriods);
            this.tableTimesheets = new TimesheetsDataTable();
            this.Tables.Add(this.tableTimesheets);
            this.tablePayrolls = new PayrollsDataTable();
            this.Tables.Add(this.tablePayrolls);
            this.tablePayrollDetails = new PayrollDetailsDataTable();
            this.Tables.Add(this.tablePayrollDetails);

            this.Relations.Add(new global::System.Data.DataRelation("FK_Employees_Departments", this.tableDepartments.DepartmentIdColumn, this.tableEmployees.DepartmentIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Employees_Positions", this.tablePositions.PositionIdColumn, this.tableEmployees.PositionIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Users_Roles", this.tableRoles.RoleIdColumn, this.tableUsers.RoleIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Users_Employees", this.tableEmployees.EmployeeIdColumn, this.tableUsers.EmployeeIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Timesheets_PayPeriods", this.tablePayPeriods.PeriodIdColumn, this.tableTimesheets.PeriodIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Timesheets_Employees", this.tableEmployees.EmployeeIdColumn, this.tableTimesheets.EmployeeIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Payrolls_PayPeriods", this.tablePayPeriods.PeriodIdColumn, this.tablePayrolls.PeriodIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Payrolls_Employees", this.tableEmployees.EmployeeIdColumn, this.tablePayrolls.EmployeeIdColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_Payrolls_Users", this.tableUsers.UserIdColumn, this.tablePayrolls.CalculatedByColumn, false));
            this.Relations.Add(new global::System.Data.DataRelation("FK_PayrollDetails_Payrolls", this.tablePayrolls.PayrollIdColumn, this.tablePayrollDetails.PayrollIdColumn, false));
        }

    public partial class RolesDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnRoleId;
        private global::System.Data.DataColumn columnCode;
        private global::System.Data.DataColumn columnName;

        public RolesDataTable()
        {
            this.TableName = "Roles";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnRoleId = new global::System.Data.DataColumn("RoleId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnRoleId.AllowDBNull = false;
            this.columnRoleId.AutoIncrement = true;
            this.columnRoleId.AutoIncrementSeed = -1;
            this.columnRoleId.AutoIncrementStep = -1;
            this.columnRoleId.Unique = true;
            this.Columns.Add(this.columnRoleId);
            this.columnCode = new global::System.Data.DataColumn("Code", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnCode.AllowDBNull = false;
            this.columnCode.DefaultValue = "";
            this.columnCode.MaxLength = 20;
            this.Columns.Add(this.columnCode);
            this.columnName = new global::System.Data.DataColumn("Name", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnName.AllowDBNull = false;
            this.columnName.DefaultValue = "";
            this.columnName.MaxLength = 50;
            this.Columns.Add(this.columnName);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnRoleId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new RolesRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(RolesRow);
        }

        public global::System.Data.DataColumn RoleIdColumn
        {
            get { return this.columnRoleId; }
        }

        public global::System.Data.DataColumn CodeColumn
        {
            get { return this.columnCode; }
        }

        public global::System.Data.DataColumn NameColumn
        {
            get { return this.columnName; }
        }

        public RolesRow NewRolesRow()
        {
            return (RolesRow)this.NewRow();
        }

        public RolesRow FindByRoleId(int RoleId)
        {
            return (RolesRow)this.Rows.Find(new object[] { RoleId });
        }

        public override global::System.Data.DataTable Clone()
        {
            RolesDataTable clon = new RolesDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class RolesRow : global::System.Data.DataRow
    {
        private RolesDataTable tableRoles;

        internal RolesRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tableRoles = ((RolesDataTable)(this.Table));
        }

        public int RoleId
        {
            get { return ((int)(this[this.tableRoles.RoleIdColumn])); }
            set { this[this.tableRoles.RoleIdColumn] = value; }
        }

        public string Code
        {
            get { return ((string)(this[this.tableRoles.CodeColumn])); }
            set { this[this.tableRoles.CodeColumn] = value; }
        }

        public string Name
        {
            get { return ((string)(this[this.tableRoles.NameColumn])); }
            set { this[this.tableRoles.NameColumn] = value; }
        }

    }

    public partial class DepartmentsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnDepartmentId;
        private global::System.Data.DataColumn columnName;
        private global::System.Data.DataColumn columnDescription;

        public DepartmentsDataTable()
        {
            this.TableName = "Departments";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnDepartmentId = new global::System.Data.DataColumn("DepartmentId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnDepartmentId.AllowDBNull = false;
            this.columnDepartmentId.AutoIncrement = true;
            this.columnDepartmentId.AutoIncrementSeed = -1;
            this.columnDepartmentId.AutoIncrementStep = -1;
            this.columnDepartmentId.Unique = true;
            this.Columns.Add(this.columnDepartmentId);
            this.columnName = new global::System.Data.DataColumn("Name", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnName.AllowDBNull = false;
            this.columnName.DefaultValue = "";
            this.columnName.MaxLength = 100;
            this.Columns.Add(this.columnName);
            this.columnDescription = new global::System.Data.DataColumn("Description", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnDescription.AllowDBNull = true;
            this.columnDescription.MaxLength = 200;
            this.Columns.Add(this.columnDescription);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnDepartmentId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new DepartmentsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(DepartmentsRow);
        }

        public global::System.Data.DataColumn DepartmentIdColumn
        {
            get { return this.columnDepartmentId; }
        }

        public global::System.Data.DataColumn NameColumn
        {
            get { return this.columnName; }
        }

        public global::System.Data.DataColumn DescriptionColumn
        {
            get { return this.columnDescription; }
        }

        public DepartmentsRow NewDepartmentsRow()
        {
            return (DepartmentsRow)this.NewRow();
        }

        public DepartmentsRow FindByDepartmentId(int DepartmentId)
        {
            return (DepartmentsRow)this.Rows.Find(new object[] { DepartmentId });
        }

        public override global::System.Data.DataTable Clone()
        {
            DepartmentsDataTable clon = new DepartmentsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class DepartmentsRow : global::System.Data.DataRow
    {
        private DepartmentsDataTable tableDepartments;

        internal DepartmentsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tableDepartments = ((DepartmentsDataTable)(this.Table));
        }

        public int DepartmentId
        {
            get { return ((int)(this[this.tableDepartments.DepartmentIdColumn])); }
            set { this[this.tableDepartments.DepartmentIdColumn] = value; }
        }

        public string Name
        {
            get { return ((string)(this[this.tableDepartments.NameColumn])); }
            set { this[this.tableDepartments.NameColumn] = value; }
        }

        public string Description
        {
            get { if (this.IsNull(this.tableDepartments.DescriptionColumn)) return null; return ((string)(this[this.tableDepartments.DescriptionColumn])); }
            set { this[this.tableDepartments.DescriptionColumn] = value; }
        }
        public bool IsDescriptionNull()
        {
            return this.IsNull(this.tableDepartments.DescriptionColumn);
        }
        public void SetDescriptionNull()
        {
            this[this.tableDepartments.DescriptionColumn] = global::System.DBNull.Value;
        }

    }

    public partial class PositionsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnPositionId;
        private global::System.Data.DataColumn columnTitle;
        private global::System.Data.DataColumn columnBaseSalary;

        public PositionsDataTable()
        {
            this.TableName = "Positions";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnPositionId = new global::System.Data.DataColumn("PositionId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPositionId.AllowDBNull = false;
            this.columnPositionId.AutoIncrement = true;
            this.columnPositionId.AutoIncrementSeed = -1;
            this.columnPositionId.AutoIncrementStep = -1;
            this.columnPositionId.Unique = true;
            this.Columns.Add(this.columnPositionId);
            this.columnTitle = new global::System.Data.DataColumn("Title", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnTitle.AllowDBNull = false;
            this.columnTitle.DefaultValue = "";
            this.columnTitle.MaxLength = 100;
            this.Columns.Add(this.columnTitle);
            this.columnBaseSalary = new global::System.Data.DataColumn("BaseSalary", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnBaseSalary.AllowDBNull = false;
            this.Columns.Add(this.columnBaseSalary);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnPositionId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new PositionsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(PositionsRow);
        }

        public global::System.Data.DataColumn PositionIdColumn
        {
            get { return this.columnPositionId; }
        }

        public global::System.Data.DataColumn TitleColumn
        {
            get { return this.columnTitle; }
        }

        public global::System.Data.DataColumn BaseSalaryColumn
        {
            get { return this.columnBaseSalary; }
        }

        public PositionsRow NewPositionsRow()
        {
            return (PositionsRow)this.NewRow();
        }

        public PositionsRow FindByPositionId(int PositionId)
        {
            return (PositionsRow)this.Rows.Find(new object[] { PositionId });
        }

        public override global::System.Data.DataTable Clone()
        {
            PositionsDataTable clon = new PositionsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class PositionsRow : global::System.Data.DataRow
    {
        private PositionsDataTable tablePositions;

        internal PositionsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tablePositions = ((PositionsDataTable)(this.Table));
        }

        public int PositionId
        {
            get { return ((int)(this[this.tablePositions.PositionIdColumn])); }
            set { this[this.tablePositions.PositionIdColumn] = value; }
        }

        public string Title
        {
            get { return ((string)(this[this.tablePositions.TitleColumn])); }
            set { this[this.tablePositions.TitleColumn] = value; }
        }

        public decimal BaseSalary
        {
            get { return ((decimal)(this[this.tablePositions.BaseSalaryColumn])); }
            set { this[this.tablePositions.BaseSalaryColumn] = value; }
        }

    }

    public partial class EmployeesDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnEmployeeId;
        private global::System.Data.DataColumn columnLastName;
        private global::System.Data.DataColumn columnFirstName;
        private global::System.Data.DataColumn columnMiddleName;
        private global::System.Data.DataColumn columnDepartmentId;
        private global::System.Data.DataColumn columnPositionId;
        private global::System.Data.DataColumn columnSalary;
        private global::System.Data.DataColumn columnHireDate;
        private global::System.Data.DataColumn columnDismissalDate;
        private global::System.Data.DataColumn columnChildrenCount;
        private global::System.Data.DataColumn columnBonusPercent;
        private global::System.Data.DataColumn columnAllowance;
        private global::System.Data.DataColumn columnIsActive;

        public EmployeesDataTable()
        {
            this.TableName = "Employees";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnEmployeeId = new global::System.Data.DataColumn("EmployeeId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnEmployeeId.AllowDBNull = false;
            this.columnEmployeeId.AutoIncrement = true;
            this.columnEmployeeId.AutoIncrementSeed = -1;
            this.columnEmployeeId.AutoIncrementStep = -1;
            this.columnEmployeeId.Unique = true;
            this.Columns.Add(this.columnEmployeeId);
            this.columnLastName = new global::System.Data.DataColumn("LastName", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnLastName.AllowDBNull = false;
            this.columnLastName.DefaultValue = "";
            this.columnLastName.MaxLength = 50;
            this.Columns.Add(this.columnLastName);
            this.columnFirstName = new global::System.Data.DataColumn("FirstName", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnFirstName.AllowDBNull = false;
            this.columnFirstName.DefaultValue = "";
            this.columnFirstName.MaxLength = 50;
            this.Columns.Add(this.columnFirstName);
            this.columnMiddleName = new global::System.Data.DataColumn("MiddleName", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnMiddleName.AllowDBNull = true;
            this.columnMiddleName.MaxLength = 50;
            this.Columns.Add(this.columnMiddleName);
            this.columnDepartmentId = new global::System.Data.DataColumn("DepartmentId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnDepartmentId.AllowDBNull = false;
            this.Columns.Add(this.columnDepartmentId);
            this.columnPositionId = new global::System.Data.DataColumn("PositionId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPositionId.AllowDBNull = false;
            this.Columns.Add(this.columnPositionId);
            this.columnSalary = new global::System.Data.DataColumn("Salary", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnSalary.AllowDBNull = false;
            this.Columns.Add(this.columnSalary);
            this.columnHireDate = new global::System.Data.DataColumn("HireDate", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnHireDate.AllowDBNull = false;
            this.Columns.Add(this.columnHireDate);
            this.columnDismissalDate = new global::System.Data.DataColumn("DismissalDate", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnDismissalDate.AllowDBNull = true;
            this.Columns.Add(this.columnDismissalDate);
            this.columnChildrenCount = new global::System.Data.DataColumn("ChildrenCount", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnChildrenCount.AllowDBNull = false;
            this.Columns.Add(this.columnChildrenCount);
            this.columnBonusPercent = new global::System.Data.DataColumn("BonusPercent", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnBonusPercent.AllowDBNull = false;
            this.Columns.Add(this.columnBonusPercent);
            this.columnAllowance = new global::System.Data.DataColumn("Allowance", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnAllowance.AllowDBNull = false;
            this.Columns.Add(this.columnAllowance);
            this.columnIsActive = new global::System.Data.DataColumn("IsActive", typeof(bool), null, global::System.Data.MappingType.Element);
            this.columnIsActive.AllowDBNull = false;
            this.Columns.Add(this.columnIsActive);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnEmployeeId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new EmployeesRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(EmployeesRow);
        }

        public global::System.Data.DataColumn EmployeeIdColumn
        {
            get { return this.columnEmployeeId; }
        }

        public global::System.Data.DataColumn LastNameColumn
        {
            get { return this.columnLastName; }
        }

        public global::System.Data.DataColumn FirstNameColumn
        {
            get { return this.columnFirstName; }
        }

        public global::System.Data.DataColumn MiddleNameColumn
        {
            get { return this.columnMiddleName; }
        }

        public global::System.Data.DataColumn DepartmentIdColumn
        {
            get { return this.columnDepartmentId; }
        }

        public global::System.Data.DataColumn PositionIdColumn
        {
            get { return this.columnPositionId; }
        }

        public global::System.Data.DataColumn SalaryColumn
        {
            get { return this.columnSalary; }
        }

        public global::System.Data.DataColumn HireDateColumn
        {
            get { return this.columnHireDate; }
        }

        public global::System.Data.DataColumn DismissalDateColumn
        {
            get { return this.columnDismissalDate; }
        }

        public global::System.Data.DataColumn ChildrenCountColumn
        {
            get { return this.columnChildrenCount; }
        }

        public global::System.Data.DataColumn BonusPercentColumn
        {
            get { return this.columnBonusPercent; }
        }

        public global::System.Data.DataColumn AllowanceColumn
        {
            get { return this.columnAllowance; }
        }

        public global::System.Data.DataColumn IsActiveColumn
        {
            get { return this.columnIsActive; }
        }

        public EmployeesRow NewEmployeesRow()
        {
            return (EmployeesRow)this.NewRow();
        }

        public EmployeesRow FindByEmployeeId(int EmployeeId)
        {
            return (EmployeesRow)this.Rows.Find(new object[] { EmployeeId });
        }

        public override global::System.Data.DataTable Clone()
        {
            EmployeesDataTable clon = new EmployeesDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class EmployeesRow : global::System.Data.DataRow
    {
        private EmployeesDataTable tableEmployees;

        internal EmployeesRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tableEmployees = ((EmployeesDataTable)(this.Table));
        }

        public int EmployeeId
        {
            get { return ((int)(this[this.tableEmployees.EmployeeIdColumn])); }
            set { this[this.tableEmployees.EmployeeIdColumn] = value; }
        }

        public string LastName
        {
            get { return ((string)(this[this.tableEmployees.LastNameColumn])); }
            set { this[this.tableEmployees.LastNameColumn] = value; }
        }

        public string FirstName
        {
            get { return ((string)(this[this.tableEmployees.FirstNameColumn])); }
            set { this[this.tableEmployees.FirstNameColumn] = value; }
        }

        public string MiddleName
        {
            get { if (this.IsNull(this.tableEmployees.MiddleNameColumn)) return null; return ((string)(this[this.tableEmployees.MiddleNameColumn])); }
            set { this[this.tableEmployees.MiddleNameColumn] = value; }
        }
        public bool IsMiddleNameNull()
        {
            return this.IsNull(this.tableEmployees.MiddleNameColumn);
        }
        public void SetMiddleNameNull()
        {
            this[this.tableEmployees.MiddleNameColumn] = global::System.DBNull.Value;
        }

        public int DepartmentId
        {
            get { return ((int)(this[this.tableEmployees.DepartmentIdColumn])); }
            set { this[this.tableEmployees.DepartmentIdColumn] = value; }
        }

        public int PositionId
        {
            get { return ((int)(this[this.tableEmployees.PositionIdColumn])); }
            set { this[this.tableEmployees.PositionIdColumn] = value; }
        }

        public decimal Salary
        {
            get { return ((decimal)(this[this.tableEmployees.SalaryColumn])); }
            set { this[this.tableEmployees.SalaryColumn] = value; }
        }

        public global::System.DateTime HireDate
        {
            get { return ((global::System.DateTime)(this[this.tableEmployees.HireDateColumn])); }
            set { this[this.tableEmployees.HireDateColumn] = value; }
        }

        public global::System.DateTime DismissalDate
        {
            get { return ((global::System.DateTime)(this[this.tableEmployees.DismissalDateColumn])); }
            set { this[this.tableEmployees.DismissalDateColumn] = value; }
        }
        public bool IsDismissalDateNull()
        {
            return this.IsNull(this.tableEmployees.DismissalDateColumn);
        }
        public void SetDismissalDateNull()
        {
            this[this.tableEmployees.DismissalDateColumn] = global::System.DBNull.Value;
        }

        public int ChildrenCount
        {
            get { return ((int)(this[this.tableEmployees.ChildrenCountColumn])); }
            set { this[this.tableEmployees.ChildrenCountColumn] = value; }
        }

        public decimal BonusPercent
        {
            get { return ((decimal)(this[this.tableEmployees.BonusPercentColumn])); }
            set { this[this.tableEmployees.BonusPercentColumn] = value; }
        }

        public decimal Allowance
        {
            get { return ((decimal)(this[this.tableEmployees.AllowanceColumn])); }
            set { this[this.tableEmployees.AllowanceColumn] = value; }
        }

        public bool IsActive
        {
            get { return ((bool)(this[this.tableEmployees.IsActiveColumn])); }
            set { this[this.tableEmployees.IsActiveColumn] = value; }
        }

    }

    public partial class UsersDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnUserId;
        private global::System.Data.DataColumn columnLogin;
        private global::System.Data.DataColumn columnPasswordHash;
        private global::System.Data.DataColumn columnFullName;
        private global::System.Data.DataColumn columnRoleId;
        private global::System.Data.DataColumn columnEmployeeId;
        private global::System.Data.DataColumn columnIsBlocked;

        public UsersDataTable()
        {
            this.TableName = "Users";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnUserId = new global::System.Data.DataColumn("UserId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnUserId.AllowDBNull = false;
            this.columnUserId.AutoIncrement = true;
            this.columnUserId.AutoIncrementSeed = -1;
            this.columnUserId.AutoIncrementStep = -1;
            this.columnUserId.Unique = true;
            this.Columns.Add(this.columnUserId);
            this.columnLogin = new global::System.Data.DataColumn("Login", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnLogin.AllowDBNull = false;
            this.columnLogin.DefaultValue = "";
            this.columnLogin.MaxLength = 50;
            this.Columns.Add(this.columnLogin);
            this.columnPasswordHash = new global::System.Data.DataColumn("PasswordHash", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnPasswordHash.AllowDBNull = false;
            this.columnPasswordHash.DefaultValue = "";
            this.columnPasswordHash.MaxLength = 200;
            this.Columns.Add(this.columnPasswordHash);
            this.columnFullName = new global::System.Data.DataColumn("FullName", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnFullName.AllowDBNull = false;
            this.columnFullName.DefaultValue = "";
            this.columnFullName.MaxLength = 150;
            this.Columns.Add(this.columnFullName);
            this.columnRoleId = new global::System.Data.DataColumn("RoleId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnRoleId.AllowDBNull = false;
            this.Columns.Add(this.columnRoleId);
            this.columnEmployeeId = new global::System.Data.DataColumn("EmployeeId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnEmployeeId.AllowDBNull = true;
            this.Columns.Add(this.columnEmployeeId);
            this.columnIsBlocked = new global::System.Data.DataColumn("IsBlocked", typeof(bool), null, global::System.Data.MappingType.Element);
            this.columnIsBlocked.AllowDBNull = false;
            this.Columns.Add(this.columnIsBlocked);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnUserId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new UsersRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(UsersRow);
        }

        public global::System.Data.DataColumn UserIdColumn
        {
            get { return this.columnUserId; }
        }

        public global::System.Data.DataColumn LoginColumn
        {
            get { return this.columnLogin; }
        }

        public global::System.Data.DataColumn PasswordHashColumn
        {
            get { return this.columnPasswordHash; }
        }

        public global::System.Data.DataColumn FullNameColumn
        {
            get { return this.columnFullName; }
        }

        public global::System.Data.DataColumn RoleIdColumn
        {
            get { return this.columnRoleId; }
        }

        public global::System.Data.DataColumn EmployeeIdColumn
        {
            get { return this.columnEmployeeId; }
        }

        public global::System.Data.DataColumn IsBlockedColumn
        {
            get { return this.columnIsBlocked; }
        }

        public UsersRow NewUsersRow()
        {
            return (UsersRow)this.NewRow();
        }

        public UsersRow FindByUserId(int UserId)
        {
            return (UsersRow)this.Rows.Find(new object[] { UserId });
        }

        public override global::System.Data.DataTable Clone()
        {
            UsersDataTable clon = new UsersDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class UsersRow : global::System.Data.DataRow
    {
        private UsersDataTable tableUsers;

        internal UsersRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tableUsers = ((UsersDataTable)(this.Table));
        }

        public int UserId
        {
            get { return ((int)(this[this.tableUsers.UserIdColumn])); }
            set { this[this.tableUsers.UserIdColumn] = value; }
        }

        public string Login
        {
            get { return ((string)(this[this.tableUsers.LoginColumn])); }
            set { this[this.tableUsers.LoginColumn] = value; }
        }

        public string PasswordHash
        {
            get { return ((string)(this[this.tableUsers.PasswordHashColumn])); }
            set { this[this.tableUsers.PasswordHashColumn] = value; }
        }

        public string FullName
        {
            get { return ((string)(this[this.tableUsers.FullNameColumn])); }
            set { this[this.tableUsers.FullNameColumn] = value; }
        }

        public int RoleId
        {
            get { return ((int)(this[this.tableUsers.RoleIdColumn])); }
            set { this[this.tableUsers.RoleIdColumn] = value; }
        }

        public int? EmployeeId
        {
            get { if (this.IsNull(this.tableUsers.EmployeeIdColumn)) return null; return ((int)(this[this.tableUsers.EmployeeIdColumn])); }
            set { this[this.tableUsers.EmployeeIdColumn] = value; }
        }
        public bool IsEmployeeIdNull()
        {
            return this.IsNull(this.tableUsers.EmployeeIdColumn);
        }
        public void SetEmployeeIdNull()
        {
            this[this.tableUsers.EmployeeIdColumn] = global::System.DBNull.Value;
        }

        public bool IsBlocked
        {
            get { return ((bool)(this[this.tableUsers.IsBlockedColumn])); }
            set { this[this.tableUsers.IsBlockedColumn] = value; }
        }

    }

    public partial class PayPeriodsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnPeriodId;
        private global::System.Data.DataColumn columnYear;
        private global::System.Data.DataColumn columnMonth;
        private global::System.Data.DataColumn columnStartDate;
        private global::System.Data.DataColumn columnEndDate;
        private global::System.Data.DataColumn columnWorkDaysNorm;
        private global::System.Data.DataColumn columnIsClosed;
        private global::System.Data.DataColumn columnCreatedAt;

        public PayPeriodsDataTable()
        {
            this.TableName = "PayPeriods";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnPeriodId = new global::System.Data.DataColumn("PeriodId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPeriodId.AllowDBNull = false;
            this.columnPeriodId.AutoIncrement = true;
            this.columnPeriodId.AutoIncrementSeed = -1;
            this.columnPeriodId.AutoIncrementStep = -1;
            this.columnPeriodId.Unique = true;
            this.Columns.Add(this.columnPeriodId);
            this.columnYear = new global::System.Data.DataColumn("Year", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnYear.AllowDBNull = false;
            this.Columns.Add(this.columnYear);
            this.columnMonth = new global::System.Data.DataColumn("Month", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnMonth.AllowDBNull = false;
            this.Columns.Add(this.columnMonth);
            this.columnStartDate = new global::System.Data.DataColumn("StartDate", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnStartDate.AllowDBNull = false;
            this.Columns.Add(this.columnStartDate);
            this.columnEndDate = new global::System.Data.DataColumn("EndDate", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnEndDate.AllowDBNull = false;
            this.Columns.Add(this.columnEndDate);
            this.columnWorkDaysNorm = new global::System.Data.DataColumn("WorkDaysNorm", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnWorkDaysNorm.AllowDBNull = false;
            this.Columns.Add(this.columnWorkDaysNorm);
            this.columnIsClosed = new global::System.Data.DataColumn("IsClosed", typeof(bool), null, global::System.Data.MappingType.Element);
            this.columnIsClosed.AllowDBNull = false;
            this.Columns.Add(this.columnIsClosed);
            this.columnCreatedAt = new global::System.Data.DataColumn("CreatedAt", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnCreatedAt.AllowDBNull = false;
            this.Columns.Add(this.columnCreatedAt);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnPeriodId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new PayPeriodsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(PayPeriodsRow);
        }

        public global::System.Data.DataColumn PeriodIdColumn
        {
            get { return this.columnPeriodId; }
        }

        public global::System.Data.DataColumn YearColumn
        {
            get { return this.columnYear; }
        }

        public global::System.Data.DataColumn MonthColumn
        {
            get { return this.columnMonth; }
        }

        public global::System.Data.DataColumn StartDateColumn
        {
            get { return this.columnStartDate; }
        }

        public global::System.Data.DataColumn EndDateColumn
        {
            get { return this.columnEndDate; }
        }

        public global::System.Data.DataColumn WorkDaysNormColumn
        {
            get { return this.columnWorkDaysNorm; }
        }

        public global::System.Data.DataColumn IsClosedColumn
        {
            get { return this.columnIsClosed; }
        }

        public global::System.Data.DataColumn CreatedAtColumn
        {
            get { return this.columnCreatedAt; }
        }

        public PayPeriodsRow NewPayPeriodsRow()
        {
            return (PayPeriodsRow)this.NewRow();
        }

        public PayPeriodsRow FindByPeriodId(int PeriodId)
        {
            return (PayPeriodsRow)this.Rows.Find(new object[] { PeriodId });
        }

        public override global::System.Data.DataTable Clone()
        {
            PayPeriodsDataTable clon = new PayPeriodsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class PayPeriodsRow : global::System.Data.DataRow
    {
        private PayPeriodsDataTable tablePayPeriods;

        internal PayPeriodsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tablePayPeriods = ((PayPeriodsDataTable)(this.Table));
        }

        public int PeriodId
        {
            get { return ((int)(this[this.tablePayPeriods.PeriodIdColumn])); }
            set { this[this.tablePayPeriods.PeriodIdColumn] = value; }
        }

        public int Year
        {
            get { return ((int)(this[this.tablePayPeriods.YearColumn])); }
            set { this[this.tablePayPeriods.YearColumn] = value; }
        }

        public int Month
        {
            get { return ((int)(this[this.tablePayPeriods.MonthColumn])); }
            set { this[this.tablePayPeriods.MonthColumn] = value; }
        }

        public global::System.DateTime StartDate
        {
            get { return ((global::System.DateTime)(this[this.tablePayPeriods.StartDateColumn])); }
            set { this[this.tablePayPeriods.StartDateColumn] = value; }
        }

        public global::System.DateTime EndDate
        {
            get { return ((global::System.DateTime)(this[this.tablePayPeriods.EndDateColumn])); }
            set { this[this.tablePayPeriods.EndDateColumn] = value; }
        }

        public int WorkDaysNorm
        {
            get { return ((int)(this[this.tablePayPeriods.WorkDaysNormColumn])); }
            set { this[this.tablePayPeriods.WorkDaysNormColumn] = value; }
        }

        public bool IsClosed
        {
            get { return ((bool)(this[this.tablePayPeriods.IsClosedColumn])); }
            set { this[this.tablePayPeriods.IsClosedColumn] = value; }
        }

        public global::System.DateTime CreatedAt
        {
            get { return ((global::System.DateTime)(this[this.tablePayPeriods.CreatedAtColumn])); }
            set { this[this.tablePayPeriods.CreatedAtColumn] = value; }
        }

    }

    public partial class TimesheetsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnTimesheetId;
        private global::System.Data.DataColumn columnPeriodId;
        private global::System.Data.DataColumn columnEmployeeId;
        private global::System.Data.DataColumn columnWorkedDays;
        private global::System.Data.DataColumn columnSickDays;
        private global::System.Data.DataColumn columnVacationDays;
        private global::System.Data.DataColumn columnOtherDeduction;
        private global::System.Data.DataColumn columnNote;

        public TimesheetsDataTable()
        {
            this.TableName = "Timesheets";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnTimesheetId = new global::System.Data.DataColumn("TimesheetId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnTimesheetId.AllowDBNull = false;
            this.columnTimesheetId.AutoIncrement = true;
            this.columnTimesheetId.AutoIncrementSeed = -1;
            this.columnTimesheetId.AutoIncrementStep = -1;
            this.columnTimesheetId.Unique = true;
            this.Columns.Add(this.columnTimesheetId);
            this.columnPeriodId = new global::System.Data.DataColumn("PeriodId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPeriodId.AllowDBNull = false;
            this.Columns.Add(this.columnPeriodId);
            this.columnEmployeeId = new global::System.Data.DataColumn("EmployeeId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnEmployeeId.AllowDBNull = false;
            this.Columns.Add(this.columnEmployeeId);
            this.columnWorkedDays = new global::System.Data.DataColumn("WorkedDays", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnWorkedDays.AllowDBNull = false;
            this.Columns.Add(this.columnWorkedDays);
            this.columnSickDays = new global::System.Data.DataColumn("SickDays", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnSickDays.AllowDBNull = false;
            this.Columns.Add(this.columnSickDays);
            this.columnVacationDays = new global::System.Data.DataColumn("VacationDays", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnVacationDays.AllowDBNull = false;
            this.Columns.Add(this.columnVacationDays);
            this.columnOtherDeduction = new global::System.Data.DataColumn("OtherDeduction", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnOtherDeduction.AllowDBNull = false;
            this.Columns.Add(this.columnOtherDeduction);
            this.columnNote = new global::System.Data.DataColumn("Note", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnNote.AllowDBNull = true;
            this.columnNote.MaxLength = 200;
            this.Columns.Add(this.columnNote);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnTimesheetId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new TimesheetsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(TimesheetsRow);
        }

        public global::System.Data.DataColumn TimesheetIdColumn
        {
            get { return this.columnTimesheetId; }
        }

        public global::System.Data.DataColumn PeriodIdColumn
        {
            get { return this.columnPeriodId; }
        }

        public global::System.Data.DataColumn EmployeeIdColumn
        {
            get { return this.columnEmployeeId; }
        }

        public global::System.Data.DataColumn WorkedDaysColumn
        {
            get { return this.columnWorkedDays; }
        }

        public global::System.Data.DataColumn SickDaysColumn
        {
            get { return this.columnSickDays; }
        }

        public global::System.Data.DataColumn VacationDaysColumn
        {
            get { return this.columnVacationDays; }
        }

        public global::System.Data.DataColumn OtherDeductionColumn
        {
            get { return this.columnOtherDeduction; }
        }

        public global::System.Data.DataColumn NoteColumn
        {
            get { return this.columnNote; }
        }

        public TimesheetsRow NewTimesheetsRow()
        {
            return (TimesheetsRow)this.NewRow();
        }

        public TimesheetsRow FindByTimesheetId(int TimesheetId)
        {
            return (TimesheetsRow)this.Rows.Find(new object[] { TimesheetId });
        }

        public override global::System.Data.DataTable Clone()
        {
            TimesheetsDataTable clon = new TimesheetsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class TimesheetsRow : global::System.Data.DataRow
    {
        private TimesheetsDataTable tableTimesheets;

        internal TimesheetsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tableTimesheets = ((TimesheetsDataTable)(this.Table));
        }

        public int TimesheetId
        {
            get { return ((int)(this[this.tableTimesheets.TimesheetIdColumn])); }
            set { this[this.tableTimesheets.TimesheetIdColumn] = value; }
        }

        public int PeriodId
        {
            get { return ((int)(this[this.tableTimesheets.PeriodIdColumn])); }
            set { this[this.tableTimesheets.PeriodIdColumn] = value; }
        }

        public int EmployeeId
        {
            get { return ((int)(this[this.tableTimesheets.EmployeeIdColumn])); }
            set { this[this.tableTimesheets.EmployeeIdColumn] = value; }
        }

        public int WorkedDays
        {
            get { return ((int)(this[this.tableTimesheets.WorkedDaysColumn])); }
            set { this[this.tableTimesheets.WorkedDaysColumn] = value; }
        }

        public int SickDays
        {
            get { return ((int)(this[this.tableTimesheets.SickDaysColumn])); }
            set { this[this.tableTimesheets.SickDaysColumn] = value; }
        }

        public int VacationDays
        {
            get { return ((int)(this[this.tableTimesheets.VacationDaysColumn])); }
            set { this[this.tableTimesheets.VacationDaysColumn] = value; }
        }

        public decimal OtherDeduction
        {
            get { return ((decimal)(this[this.tableTimesheets.OtherDeductionColumn])); }
            set { this[this.tableTimesheets.OtherDeductionColumn] = value; }
        }

        public string Note
        {
            get { if (this.IsNull(this.tableTimesheets.NoteColumn)) return null; return ((string)(this[this.tableTimesheets.NoteColumn])); }
            set { this[this.tableTimesheets.NoteColumn] = value; }
        }
        public bool IsNoteNull()
        {
            return this.IsNull(this.tableTimesheets.NoteColumn);
        }
        public void SetNoteNull()
        {
            this[this.tableTimesheets.NoteColumn] = global::System.DBNull.Value;
        }

    }

    public partial class PayrollsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnPayrollId;
        private global::System.Data.DataColumn columnPeriodId;
        private global::System.Data.DataColumn columnEmployeeId;
        private global::System.Data.DataColumn columnSalaryAmount;
        private global::System.Data.DataColumn columnBonusAmount;
        private global::System.Data.DataColumn columnAllowanceAmount;
        private global::System.Data.DataColumn columnGrossAmount;
        private global::System.Data.DataColumn columnNdflAmount;
        private global::System.Data.DataColumn columnOtherDeduction;
        private global::System.Data.DataColumn columnNetAmount;
        private global::System.Data.DataColumn columnContributionsAmount;
        private global::System.Data.DataColumn columnStatus;
        private global::System.Data.DataColumn columnCalculatedAt;
        private global::System.Data.DataColumn columnCalculatedBy;

        public PayrollsDataTable()
        {
            this.TableName = "Payrolls";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnPayrollId = new global::System.Data.DataColumn("PayrollId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPayrollId.AllowDBNull = false;
            this.columnPayrollId.AutoIncrement = true;
            this.columnPayrollId.AutoIncrementSeed = -1;
            this.columnPayrollId.AutoIncrementStep = -1;
            this.columnPayrollId.Unique = true;
            this.Columns.Add(this.columnPayrollId);
            this.columnPeriodId = new global::System.Data.DataColumn("PeriodId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPeriodId.AllowDBNull = false;
            this.Columns.Add(this.columnPeriodId);
            this.columnEmployeeId = new global::System.Data.DataColumn("EmployeeId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnEmployeeId.AllowDBNull = false;
            this.Columns.Add(this.columnEmployeeId);
            this.columnSalaryAmount = new global::System.Data.DataColumn("SalaryAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnSalaryAmount.AllowDBNull = false;
            this.Columns.Add(this.columnSalaryAmount);
            this.columnBonusAmount = new global::System.Data.DataColumn("BonusAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnBonusAmount.AllowDBNull = false;
            this.Columns.Add(this.columnBonusAmount);
            this.columnAllowanceAmount = new global::System.Data.DataColumn("AllowanceAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnAllowanceAmount.AllowDBNull = false;
            this.Columns.Add(this.columnAllowanceAmount);
            this.columnGrossAmount = new global::System.Data.DataColumn("GrossAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnGrossAmount.AllowDBNull = false;
            this.Columns.Add(this.columnGrossAmount);
            this.columnNdflAmount = new global::System.Data.DataColumn("NdflAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnNdflAmount.AllowDBNull = false;
            this.Columns.Add(this.columnNdflAmount);
            this.columnOtherDeduction = new global::System.Data.DataColumn("OtherDeduction", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnOtherDeduction.AllowDBNull = false;
            this.Columns.Add(this.columnOtherDeduction);
            this.columnNetAmount = new global::System.Data.DataColumn("NetAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnNetAmount.AllowDBNull = false;
            this.Columns.Add(this.columnNetAmount);
            this.columnContributionsAmount = new global::System.Data.DataColumn("ContributionsAmount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnContributionsAmount.AllowDBNull = false;
            this.Columns.Add(this.columnContributionsAmount);
            this.columnStatus = new global::System.Data.DataColumn("Status", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnStatus.AllowDBNull = false;
            this.Columns.Add(this.columnStatus);
            this.columnCalculatedAt = new global::System.Data.DataColumn("CalculatedAt", typeof(global::System.DateTime), null, global::System.Data.MappingType.Element);
            this.columnCalculatedAt.AllowDBNull = false;
            this.Columns.Add(this.columnCalculatedAt);
            this.columnCalculatedBy = new global::System.Data.DataColumn("CalculatedBy", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnCalculatedBy.AllowDBNull = true;
            this.Columns.Add(this.columnCalculatedBy);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnPayrollId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new PayrollsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(PayrollsRow);
        }

        public global::System.Data.DataColumn PayrollIdColumn
        {
            get { return this.columnPayrollId; }
        }

        public global::System.Data.DataColumn PeriodIdColumn
        {
            get { return this.columnPeriodId; }
        }

        public global::System.Data.DataColumn EmployeeIdColumn
        {
            get { return this.columnEmployeeId; }
        }

        public global::System.Data.DataColumn SalaryAmountColumn
        {
            get { return this.columnSalaryAmount; }
        }

        public global::System.Data.DataColumn BonusAmountColumn
        {
            get { return this.columnBonusAmount; }
        }

        public global::System.Data.DataColumn AllowanceAmountColumn
        {
            get { return this.columnAllowanceAmount; }
        }

        public global::System.Data.DataColumn GrossAmountColumn
        {
            get { return this.columnGrossAmount; }
        }

        public global::System.Data.DataColumn NdflAmountColumn
        {
            get { return this.columnNdflAmount; }
        }

        public global::System.Data.DataColumn OtherDeductionColumn
        {
            get { return this.columnOtherDeduction; }
        }

        public global::System.Data.DataColumn NetAmountColumn
        {
            get { return this.columnNetAmount; }
        }

        public global::System.Data.DataColumn ContributionsAmountColumn
        {
            get { return this.columnContributionsAmount; }
        }

        public global::System.Data.DataColumn StatusColumn
        {
            get { return this.columnStatus; }
        }

        public global::System.Data.DataColumn CalculatedAtColumn
        {
            get { return this.columnCalculatedAt; }
        }

        public global::System.Data.DataColumn CalculatedByColumn
        {
            get { return this.columnCalculatedBy; }
        }

        public PayrollsRow NewPayrollsRow()
        {
            return (PayrollsRow)this.NewRow();
        }

        public PayrollsRow FindByPayrollId(int PayrollId)
        {
            return (PayrollsRow)this.Rows.Find(new object[] { PayrollId });
        }

        public override global::System.Data.DataTable Clone()
        {
            PayrollsDataTable clon = new PayrollsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class PayrollsRow : global::System.Data.DataRow
    {
        private PayrollsDataTable tablePayrolls;

        internal PayrollsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tablePayrolls = ((PayrollsDataTable)(this.Table));
        }

        public int PayrollId
        {
            get { return ((int)(this[this.tablePayrolls.PayrollIdColumn])); }
            set { this[this.tablePayrolls.PayrollIdColumn] = value; }
        }

        public int PeriodId
        {
            get { return ((int)(this[this.tablePayrolls.PeriodIdColumn])); }
            set { this[this.tablePayrolls.PeriodIdColumn] = value; }
        }

        public int EmployeeId
        {
            get { return ((int)(this[this.tablePayrolls.EmployeeIdColumn])); }
            set { this[this.tablePayrolls.EmployeeIdColumn] = value; }
        }

        public decimal SalaryAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.SalaryAmountColumn])); }
            set { this[this.tablePayrolls.SalaryAmountColumn] = value; }
        }

        public decimal BonusAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.BonusAmountColumn])); }
            set { this[this.tablePayrolls.BonusAmountColumn] = value; }
        }

        public decimal AllowanceAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.AllowanceAmountColumn])); }
            set { this[this.tablePayrolls.AllowanceAmountColumn] = value; }
        }

        public decimal GrossAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.GrossAmountColumn])); }
            set { this[this.tablePayrolls.GrossAmountColumn] = value; }
        }

        public decimal NdflAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.NdflAmountColumn])); }
            set { this[this.tablePayrolls.NdflAmountColumn] = value; }
        }

        public decimal OtherDeduction
        {
            get { return ((decimal)(this[this.tablePayrolls.OtherDeductionColumn])); }
            set { this[this.tablePayrolls.OtherDeductionColumn] = value; }
        }

        public decimal NetAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.NetAmountColumn])); }
            set { this[this.tablePayrolls.NetAmountColumn] = value; }
        }

        public decimal ContributionsAmount
        {
            get { return ((decimal)(this[this.tablePayrolls.ContributionsAmountColumn])); }
            set { this[this.tablePayrolls.ContributionsAmountColumn] = value; }
        }

        public int Status
        {
            get { return ((int)(this[this.tablePayrolls.StatusColumn])); }
            set { this[this.tablePayrolls.StatusColumn] = value; }
        }

        public global::System.DateTime CalculatedAt
        {
            get { return ((global::System.DateTime)(this[this.tablePayrolls.CalculatedAtColumn])); }
            set { this[this.tablePayrolls.CalculatedAtColumn] = value; }
        }

        public int? CalculatedBy
        {
            get { if (this.IsNull(this.tablePayrolls.CalculatedByColumn)) return null; return ((int)(this[this.tablePayrolls.CalculatedByColumn])); }
            set { this[this.tablePayrolls.CalculatedByColumn] = value; }
        }
        public bool IsCalculatedByNull()
        {
            return this.IsNull(this.tablePayrolls.CalculatedByColumn);
        }
        public void SetCalculatedByNull()
        {
            this[this.tablePayrolls.CalculatedByColumn] = global::System.DBNull.Value;
        }

    }

    public partial class PayrollDetailsDataTable : global::System.Data.DataTable
    {
        private global::System.Data.DataColumn columnDetailId;
        private global::System.Data.DataColumn columnPayrollId;
        private global::System.Data.DataColumn columnDetailType;
        private global::System.Data.DataColumn columnName;
        private global::System.Data.DataColumn columnAmount;

        public PayrollDetailsDataTable()
        {
            this.TableName = "PayrollDetails";
            this.InitClass();
        }

        private void InitClass()
        {
            this.columnDetailId = new global::System.Data.DataColumn("DetailId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnDetailId.AllowDBNull = false;
            this.columnDetailId.AutoIncrement = true;
            this.columnDetailId.AutoIncrementSeed = -1;
            this.columnDetailId.AutoIncrementStep = -1;
            this.columnDetailId.Unique = true;
            this.Columns.Add(this.columnDetailId);
            this.columnPayrollId = new global::System.Data.DataColumn("PayrollId", typeof(int), null, global::System.Data.MappingType.Element);
            this.columnPayrollId.AllowDBNull = false;
            this.Columns.Add(this.columnPayrollId);
            this.columnDetailType = new global::System.Data.DataColumn("DetailType", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnDetailType.AllowDBNull = false;
            this.columnDetailType.DefaultValue = "";
            this.columnDetailType.MaxLength = 20;
            this.Columns.Add(this.columnDetailType);
            this.columnName = new global::System.Data.DataColumn("Name", typeof(string), null, global::System.Data.MappingType.Element);
            this.columnName.AllowDBNull = false;
            this.columnName.DefaultValue = "";
            this.columnName.MaxLength = 100;
            this.Columns.Add(this.columnName);
            this.columnAmount = new global::System.Data.DataColumn("Amount", typeof(decimal), null, global::System.Data.MappingType.Element);
            this.columnAmount.AllowDBNull = false;
            this.Columns.Add(this.columnAmount);
            this.PrimaryKey = new global::System.Data.DataColumn[] { this.columnDetailId };
        }

        protected override global::System.Data.DataRow NewRowFromBuilder(global::System.Data.DataRowBuilder builder)
        {
            return new PayrollDetailsRow(builder);
        }

        protected override global::System.Type GetRowType()
        {
            return typeof(PayrollDetailsRow);
        }

        public global::System.Data.DataColumn DetailIdColumn
        {
            get { return this.columnDetailId; }
        }

        public global::System.Data.DataColumn PayrollIdColumn
        {
            get { return this.columnPayrollId; }
        }

        public global::System.Data.DataColumn DetailTypeColumn
        {
            get { return this.columnDetailType; }
        }

        public global::System.Data.DataColumn NameColumn
        {
            get { return this.columnName; }
        }

        public global::System.Data.DataColumn AmountColumn
        {
            get { return this.columnAmount; }
        }

        public PayrollDetailsRow NewPayrollDetailsRow()
        {
            return (PayrollDetailsRow)this.NewRow();
        }

        public PayrollDetailsRow FindByDetailId(int DetailId)
        {
            return (PayrollDetailsRow)this.Rows.Find(new object[] { DetailId });
        }

        public override global::System.Data.DataTable Clone()
        {
            PayrollDetailsDataTable clon = new PayrollDetailsDataTable();
            clon.Rows.Clear();
            foreach (global::System.Data.DataRow row in this.Rows)
            {
                clon.ImportRow(row);
            }
            return clon;
        }
    }

    public partial class PayrollDetailsRow : global::System.Data.DataRow
    {
        private PayrollDetailsDataTable tablePayrollDetails;

        internal PayrollDetailsRow(global::System.Data.DataRowBuilder rb) : base(rb)
        {
            this.tablePayrollDetails = ((PayrollDetailsDataTable)(this.Table));
        }

        public int DetailId
        {
            get { return ((int)(this[this.tablePayrollDetails.DetailIdColumn])); }
            set { this[this.tablePayrollDetails.DetailIdColumn] = value; }
        }

        public int PayrollId
        {
            get { return ((int)(this[this.tablePayrollDetails.PayrollIdColumn])); }
            set { this[this.tablePayrollDetails.PayrollIdColumn] = value; }
        }

        public string DetailType
        {
            get { return ((string)(this[this.tablePayrollDetails.DetailTypeColumn])); }
            set { this[this.tablePayrollDetails.DetailTypeColumn] = value; }
        }

        public string Name
        {
            get { return ((string)(this[this.tablePayrollDetails.NameColumn])); }
            set { this[this.tablePayrollDetails.NameColumn] = value; }
        }

        public decimal Amount
        {
            get { return ((decimal)(this[this.tablePayrollDetails.AmountColumn])); }
            set { this[this.tablePayrollDetails.AmountColumn] = value; }
        }

    }

    }
}
