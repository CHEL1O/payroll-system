using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class EmployeesForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private EmployeesTableAdapter employeesAdapter = new EmployeesTableAdapter();
        private DepartmentsTableAdapter departmentsAdapter = new DepartmentsTableAdapter();
        private PositionsTableAdapter positionsAdapter = new PositionsTableAdapter();
        private BindingSource employeesSource = new BindingSource();
        private BindingSource departmentsSource = new BindingSource();
        private BindingSource positionsSource = new BindingSource();
        private DataGridView grid;
        private ToolStrip toolStrip;
        private ToolStripTextBox searchBox;
        private ToolStripLabel positionLabel;

        public EmployeesForm()
        {
            InitializeComponent();
            employeesSource.PositionChanged += delegate { UpdatePosition(); };
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Сотрудники";
            this.Font = new Font("Segoe UI", 9F);
            this.Padding = new Padding(8);

            toolStrip = new ToolStrip();
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.RenderMode = ToolStripRenderMode.System;

            AddButton("Добавить", delegate { AddRow(); });
            AddButton("Удалить", delegate { DeleteRow(); });
            AddButton("Сохранить", delegate { Save(); });
            AddButton("Обновить", delegate { LoadData(); });
            toolStrip.Items.Add(new ToolStripSeparator());
            AddButton("|<", delegate { employeesSource.MoveFirst(); });
            AddButton("<", delegate { employeesSource.MovePrevious(); });
            positionLabel = new ToolStripLabel("0 из 0");
            positionLabel.AutoSize = false;
            positionLabel.Width = 90;
            toolStrip.Items.Add(positionLabel);
            AddButton(">", delegate { employeesSource.MoveNext(); });
            AddButton(">|", delegate { employeesSource.MoveLast(); });
            toolStrip.Items.Add(new ToolStripSeparator());
            toolStrip.Items.Add(new ToolStripLabel("Поиск:"));
            searchBox = new ToolStripTextBox();
            searchBox.Width = 220;
            searchBox.TextChanged += delegate { ApplyFilter(); };
            toolStrip.Items.Add(searchBox);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };

            AddText("LastName", "Фамилия", 14);
            AddText("FirstName", "Имя", 12);
            AddText("MiddleName", "Отчество", 13);
            AddCombo("DepartmentId", "Подразделение", departmentsSource, "Name", "DepartmentId", 16);
            AddCombo("PositionId", "Должность", positionsSource, "Title", "PositionId", 16);
            AddDecimal("Salary", "Оклад", 9);
            AddDecimal("BonusPercent", "Премия, %", 8);
            AddDecimal("Allowance", "Надбавка", 9);
            AddText("ChildrenCount", "Дети", 5);
            AddDate("HireDate", "Дата приема", 10);
            AddDate("DismissalDate", "Дата увольнения", 10);
            AddCheck("IsActive", "Работает", 7);

            this.Controls.Add(grid);
            this.Controls.Add(toolStrip);
        }

        private void AddButton(string text, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            toolStrip.Items.Add(button);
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

        private void AddDate(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            column.DefaultCellStyle.Format = "dd.MM.yyyy";
            grid.Columns.Add(column);
        }

        private void AddCheck(string property, string header, int fill)
        {
            DataGridViewCheckBoxColumn column = new DataGridViewCheckBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            grid.Columns.Add(column);
        }

        private void AddCombo(string property, string header, BindingSource source, string display, string value, int fill)
        {
            DataGridViewComboBoxColumn column = new DataGridViewComboBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.DataSource = source;
            column.DisplayMember = display;
            column.ValueMember = value;
            column.FillWeight = fill;
            column.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            grid.Columns.Add(column);
        }

        private void LoadData()
        {
            try
            {
                departmentsAdapter.Fill(dataSet.Departments);
                positionsAdapter.Fill(dataSet.Positions);
                employeesAdapter.Fill(dataSet.Employees);

                departmentsSource.DataSource = dataSet;
                departmentsSource.DataMember = "Departments";
                positionsSource.DataSource = dataSet;
                positionsSource.DataMember = "Positions";
                employeesSource.DataSource = dataSet;
                employeesSource.DataMember = "Employees";

                grid.DataSource = employeesSource;
                UpdatePosition();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePosition()
        {
            int count = employeesSource.Count;
            int index = count == 0 ? 0 : employeesSource.Position + 1;
            positionLabel.Text = index + " из " + count;
        }

        private void ApplyFilter()
        {
            string text = (searchBox.Text ?? string.Empty).Trim().Replace("'", "''");
            if (text.Length == 0)
                employeesSource.RemoveFilter();
            else
                employeesSource.Filter = string.Format(
                    "LastName LIKE '%{0}%' OR FirstName LIKE '%{0}%' OR MiddleName LIKE '%{0}%'", text);
        }

        private void AddRow()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                employeesSource.AddNew();
                grid.CurrentCell = grid.Rows[grid.Rows.Count - 1].Cells[0];
                grid.BeginEdit(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteRow()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (employeesSource.Count == 0)
                return;

            if (MessageBox.Show(this, "Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            employeesSource.RemoveCurrent();
        }

        private void Save()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                grid.EndEdit();
                employeesSource.EndEdit();

                foreach (DataRow row in dataSet.Employees.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    if (Convert.ToInt32(row["DepartmentId"]) <= 0 || Convert.ToInt32(row["PositionId"]) <= 0)
                    {
                        MessageBox.Show(this, "Выберите подразделение и должность.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (Convert.ToDecimal(row["Salary"]) < 0)
                    {
                        MessageBox.Show(this, "Оклад не может быть отрицательным.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                employeesAdapter.Update(dataSet.Employees);
                LoadData();
                MessageBox.Show(this, "Данные сохранены.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
