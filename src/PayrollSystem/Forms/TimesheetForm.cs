using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class TimesheetForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private EmployeesTableAdapter employeesAdapter = new EmployeesTableAdapter();
        private PayPeriodsTableAdapter periodsAdapter = new PayPeriodsTableAdapter();
        private TimesheetsTableAdapter timesheetsAdapter = new TimesheetsTableAdapter();
        private BindingSource timesheetsSource = new BindingSource();
        private ToolStripComboBox periodBox;
        private ToolStripLabel normLabel;
        private DataGridView grid;
        private DataTable employeesLookup;
        private int currentPeriodId;
        private int normDays;
        private bool ready;

        public TimesheetForm()
        {
            InitializeComponent();
            LoadLookups();
        }

        private void InitializeComponent()
        {
            this.Text = "Табель учета рабочего времени";
            this.Font = new Font("Segoe UI", 9F);
            this.Padding = new Padding(8);

            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            bar.Items.Add(new ToolStripLabel("Период:"));
            periodBox = new ToolStripComboBox();
            periodBox.DropDownStyle = ComboBoxStyle.DropDownList;
            periodBox.Width = 130;
            periodBox.SelectedIndexChanged += delegate { OnPeriodChanged(); };
            bar.Items.Add(periodBox);
            bar.Items.Add(new ToolStripSeparator());
            AddButton(bar, "Добавить", delegate { AddRow(); });
            AddButton(bar, "Удалить", delegate { RemoveRow(); });
            AddButton(bar, "Заполнить по норме", delegate { FillByNorm(); });
            AddButton(bar, "Сохранить", delegate { Save(); });
            AddButton(bar, "Обновить", delegate { OnPeriodChanged(); });
            normLabel = new ToolStripLabel();
            bar.Items.Add(new ToolStripSeparator());
            bar.Items.Add(normLabel);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };

            DataGridViewComboBoxColumn employeeColumn = new DataGridViewComboBoxColumn();
            employeeColumn.DataPropertyName = "EmployeeId";
            employeeColumn.HeaderText = "Сотрудник";
            employeeColumn.DisplayMember = "FullName";
            employeeColumn.ValueMember = "EmployeeId";
            employeeColumn.FillWeight = 34;
            employeeColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            grid.Columns.Add(employeeColumn);

            AddText("WorkedDays", "Рабочих дней", 10);
            AddText("SickDays", "Больничный", 10);
            AddText("VacationDays", "Отпуск", 10);
            AddDecimal("OtherDeduction", "Прочие удержания", 14);
            AddText("Note", "Примечание", 30);

            this.Controls.Add(grid);
            this.Controls.Add(bar);
            bar.BringToFront();
        }

        private static void AddButton(ToolStrip bar, string text, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            bar.Items.Add(button);
        }

        private void AddText(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            grid.Columns.Add(column);
        }

        private void AddDecimal(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(column);
        }

        private void LoadLookups()
        {
            try
            {
                employeesAdapter.Fill(dataSet.Employees);
                periodsAdapter.Fill(dataSet.PayPeriods);

                employeesLookup = Lookups.Employees();

                timesheetsSource.DataSource = dataSet;
                timesheetsSource.DataMember = "Timesheets";
                grid.DataSource = timesheetsSource;
                ((DataGridViewComboBoxColumn)grid.Columns[0]).DataSource = employeesLookup;

                periodBox.ComboBox.DataSource = Lookups.Periods();
                periodBox.ComboBox.DisplayMember = "PeriodName";
                periodBox.ComboBox.ValueMember = "PeriodId";
                ready = true;

                if (periodBox.Items.Count > 0)
                    periodBox.SelectedIndex = periodBox.Items.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnPeriodChanged()
        {
            if (!ready || periodBox.SelectedItem == null)
                return;

            DataRowView view = periodBox.SelectedItem as DataRowView;
            if (view == null)
                return;

            currentPeriodId = Convert.ToInt32(view["PeriodId"]);
            normDays = Convert.ToInt32(view["WorkDaysNorm"]);
            normLabel.Text = "Норма дней: " + normDays;

            try
            {
                DataLoaders.FillTimesheets(dataSet, currentPeriodId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddRow()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (currentPeriodId == 0)
                return;

            timesheetsSource.AddNew();
            DataRowView view = timesheetsSource.Current as DataRowView;
            if (view != null)
                view["PeriodId"] = currentPeriodId;
        }

        private void RemoveRow()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (timesheetsSource.Count > 0)
                timesheetsSource.RemoveCurrent();
        }

        private void FillByNorm()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (currentPeriodId == 0)
                return;

            foreach (PayrollDataSet.EmployeesRow employee in dataSet.Employees.Rows)
            {
                if (!employee.IsActive)
                    continue;

                bool exists = false;
                foreach (PayrollDataSet.TimesheetsRow row in dataSet.Timesheets.Rows)
                {
                    if (row.RowState != DataRowState.Deleted && row.EmployeeId == employee.EmployeeId)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                    continue;

                PayrollDataSet.TimesheetsRow newRow = dataSet.Timesheets.NewTimesheetsRow();
                newRow.PeriodId = currentPeriodId;
                newRow.EmployeeId = employee.EmployeeId;
                newRow.WorkedDays = normDays;
                newRow.SickDays = 0;
                newRow.VacationDays = 0;
                newRow.OtherDeduction = 0;
                newRow.Note = "Табель заполнен по норме";
                dataSet.Timesheets.Rows.Add(newRow);
            }
        }

        private void Save()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                grid.EndEdit();
                timesheetsSource.EndEdit();

                foreach (DataRow row in dataSet.Timesheets.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    if (Convert.ToInt32(row["EmployeeId"]) <= 0)
                    {
                        MessageBox.Show(this, "Выберите сотрудника.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    int worked = Convert.ToInt32(row["WorkedDays"]);
                    int sick = Convert.ToInt32(row["SickDays"]);
                    int vacation = Convert.ToInt32(row["VacationDays"]);

                    if (worked < 0 || sick < 0 || vacation < 0 || worked + sick + vacation > 31)
                    {
                        MessageBox.Show(this, "Проверьте количество дней в табеле.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (Convert.ToDecimal(row["OtherDeduction"]) < 0)
                    {
                        MessageBox.Show(this, "Удержания не могут быть отрицательными.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                timesheetsAdapter.Update(dataSet.Timesheets);
                OnPeriodChanged();
                MessageBox.Show(this, "Табель сохранен.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
