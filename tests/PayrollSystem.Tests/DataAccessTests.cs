using System;
using System.Data;

namespace PayrollSystem.Tests
{
    internal static class DataAccessTests
    {
        public static void Run()
        {
            CheckEmployees();
            CheckDepartmentEditing();
            CheckDataLoaders();
            CheckLookups();
        }

        private static void CheckEmployees()
        {
            PayrollDataSet dataSet = new PayrollDataSet();
            EmployeesTableAdapter adapter = new EmployeesTableAdapter();
            adapter.Fill(dataSet.Employees);

            TestRunner.Check(dataSet.Employees.Rows.Count == 11,
                "загружено 11 сотрудников: " + dataSet.Employees.Rows.Count);

            PayrollDataSet.EmployeesRow row = dataSet.Employees.FindByEmployeeId(1);
            TestRunner.Check(row != null, "сотрудник с идентификатором 1 найден");
            if (row == null)
                return;

            decimal original = row.Allowance;
            row.Allowance = original + 0.55m;
            adapter.Update(dataSet.Employees);

            PayrollDataSet reloaded = new PayrollDataSet();
            adapter.Fill(reloaded.Employees);
            decimal actual = reloaded.Employees.FindByEmployeeId(1).Allowance;
            TestRunner.Check(actual == original + 0.55m,
                "обновление decimal сохраняет копейки: " + actual.ToString("0.00"));

            reloaded.Employees.FindByEmployeeId(1).Allowance = original;
            adapter.Update(reloaded.Employees);

            PayrollDataSet restored = new PayrollDataSet();
            adapter.Fill(restored.Employees);
            TestRunner.Check(restored.Employees.FindByEmployeeId(1).Allowance == original,
                "исходное значение надбавки восстановлено");
        }

        private static void CheckDepartmentEditing()
        {
            string name = "Тестовое подразделение " + DateTime.Now.ToString("HHmmssfff");

            PayrollDataSet dataSet = new PayrollDataSet();
            DepartmentsTableAdapter adapter = new DepartmentsTableAdapter();
            adapter.Fill(dataSet.Departments);

            int before = dataSet.Departments.Rows.Count;

            PayrollDataSet.DepartmentsRow row = dataSet.Departments.NewDepartmentsRow();
            row.Name = name;
            row.Description = "Временная запись для проверки";
            dataSet.Departments.Rows.Add(row);
            adapter.Update(dataSet.Departments);

            adapter.Fill(dataSet.Departments);
            TestRunner.Check(dataSet.Departments.Rows.Count == before + 1,
                "подразделение добавлено через TableAdapter");
            TestRunner.Check(FindDepartment(dataSet, name) != null, "добавленная запись читается из базы");

            PayrollDataSet.DepartmentsRow found = FindDepartment(dataSet, name);
            if (found != null)
            {
                found.Delete();
                adapter.Update(dataSet.Departments);
            }

            adapter.Fill(dataSet.Departments);
            TestRunner.Check(FindDepartment(dataSet, name) == null, "подразделение удалено");
            TestRunner.Check(dataSet.Departments.Rows.Count == before, "количество подразделений восстановлено");
        }

        private static PayrollDataSet.DepartmentsRow FindDepartment(PayrollDataSet dataSet, string name)
        {
            foreach (PayrollDataSet.DepartmentsRow item in dataSet.Departments.Rows)
            {
                if (item.Name == name)
                    return item;
            }

            return null;
        }

        private static void CheckDataLoaders()
        {
            int december = SqlHelper.PeriodId(2026, 12);

            PayrollDataSet payrolls = new PayrollDataSet();
            DataLoaders.FillPayrolls(payrolls, december);
            TestRunner.Check(payrolls.Payrolls.Rows.Count == 10,
                "DataLoaders загружает 10 расчетов за декабрь: " + payrolls.Payrolls.Rows.Count);

            PayrollDataSet timesheets = new PayrollDataSet();
            DataLoaders.FillTimesheets(timesheets, december);
            TestRunner.Check(timesheets.Timesheets.Rows.Count == 10,
                "DataLoaders загружает 10 строк табеля за декабрь: " + timesheets.Timesheets.Rows.Count);

            if (payrolls.Payrolls.Rows.Count == 0)
                return;

            PayrollDataSet.PayrollsRow first = (PayrollDataSet.PayrollsRow)payrolls.Payrolls.Rows[0];
            int payrollId = first.PayrollId;
            PayrollDataSet details = new PayrollDataSet();
            DataLoaders.FillPayrollDetails(details, payrollId);
            TestRunner.Check(details.PayrollDetails.Rows.Count > 0,
                "расшифровка расчета загружается: " + details.PayrollDetails.Rows.Count + " строк");

            int employeeId = first.EmployeeId;
            PayrollDataSet own = new PayrollDataSet();
            DataLoaders.FillPayrollsForEmployee(own, employeeId);
            TestRunner.Check(own.Payrolls.Rows.Count > 0, "расчетные листки сотрудника загружаются");
        }

        private static void CheckLookups()
        {
            DataTable employees = Lookups.Employees();
            TestRunner.Check(employees.Rows.Count == 11, "справочник сотрудников содержит 11 записей");

            DataTable periods = Lookups.Periods();
            TestRunner.Check(periods.Rows.Count == 3, "справочник периодов содержит 3 записи");

            bool decemberFound = false;
            foreach (DataRow row in periods.Rows)
            {
                if (Convert.ToString(row["PeriodName"]) == "2026-12")
                    decemberFound = true;
            }

            TestRunner.Check(decemberFound, "период декабрь 2026 отображается как 2026-12");
        }
    }
}
