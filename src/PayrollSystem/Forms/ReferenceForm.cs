using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class ReferenceForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private DepartmentsTableAdapter departmentsAdapter = new DepartmentsTableAdapter();
        private PositionsTableAdapter positionsAdapter = new PositionsTableAdapter();
        private BindingSource departmentsSource = new BindingSource();
        private BindingSource positionsSource = new BindingSource();
        private DataGridView departmentsGrid;
        private DataGridView positionsGrid;

        public ReferenceForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Подразделения и должности";
            this.Font = new Font("Segoe UI", 9F);
            this.Padding = new Padding(8);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            TabPage departmentsPage = new TabPage("Подразделения");
            departmentsGrid = new DataGridView();
            departmentsGrid.Dock = DockStyle.Fill;
            departmentsGrid.AutoGenerateColumns = false;
            departmentsGrid.AllowUserToAddRows = false;
            departmentsGrid.RowHeadersVisible = false;
            departmentsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            departmentsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            departmentsGrid.BackgroundColor = SystemColors.Window;
            AddText(departmentsGrid, "Name", "Наименование", 45);
            AddText(departmentsGrid, "Description", "Описание", 55);

            ToolStrip departmentsBar = BuildBar(
                delegate { departmentsSource.AddNew(); },
                delegate { RemoveCurrent(departmentsSource); },
                delegate { SaveDepartments(); },
                delegate { LoadData(); });
            departmentsPage.Controls.Add(departmentsGrid);
            departmentsPage.Controls.Add(departmentsBar);
            departmentsBar.BringToFront();

            TabPage positionsPage = new TabPage("Должности");
            positionsGrid = new DataGridView();
            positionsGrid.Dock = DockStyle.Fill;
            positionsGrid.AutoGenerateColumns = false;
            positionsGrid.AllowUserToAddRows = false;
            positionsGrid.RowHeadersVisible = false;
            positionsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            positionsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            positionsGrid.BackgroundColor = SystemColors.Window;
            AddText(positionsGrid, "Title", "Наименование", 65);
            AddDecimal(positionsGrid, "BaseSalary", "Базовый оклад", 35);

            ToolStrip positionsBar = BuildBar(
                delegate { positionsSource.AddNew(); },
                delegate { RemoveCurrent(positionsSource); },
                delegate { SavePositions(); },
                delegate { LoadData(); });
            positionsPage.Controls.Add(positionsGrid);
            positionsPage.Controls.Add(positionsBar);
            positionsBar.BringToFront();

            tabs.TabPages.Add(departmentsPage);
            tabs.TabPages.Add(positionsPage);
            this.Controls.Add(tabs);
        }

        private ToolStrip BuildBar(EventHandler add, EventHandler remove, EventHandler save, EventHandler refresh)
        {
            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            AddButton(bar, "Добавить", add);
            AddButton(bar, "Удалить", remove);
            AddButton(bar, "Сохранить", save);
            AddButton(bar, "Обновить", refresh);
            return bar;
        }

        private static void AddButton(ToolStrip bar, string text, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            bar.Items.Add(button);
        }

        private static void AddText(DataGridView grid, string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            grid.Columns.Add(column);
        }

        private static void AddDecimal(DataGridView grid, string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(column);
        }

        private void LoadData()
        {
            try
            {
                departmentsAdapter.Fill(dataSet.Departments);
                positionsAdapter.Fill(dataSet.Positions);

                departmentsSource.DataSource = dataSet;
                departmentsSource.DataMember = "Departments";
                positionsSource.DataSource = dataSet;
                positionsSource.DataMember = "Positions";

                departmentsGrid.DataSource = departmentsSource;
                positionsGrid.DataSource = positionsSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void RemoveCurrent(BindingSource source)
        {
            if (source.Count == 0)
                return;

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                source.RemoveCurrent();
            }
        }

        private void SaveDepartments()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                departmentsGrid.EndEdit();
                departmentsSource.EndEdit();

                foreach (DataRow row in dataSet.Departments.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    if (Convert.ToString(row["Name"]).Trim().Length == 0)
                    {
                        MessageBox.Show(this, "Наименование подразделения обязательно.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                departmentsAdapter.Update(dataSet.Departments);
                LoadData();
                MessageBox.Show(this, "Подразделения сохранены.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SavePositions()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                positionsGrid.EndEdit();
                positionsSource.EndEdit();

                foreach (DataRow row in dataSet.Positions.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    if (Convert.ToString(row["Title"]).Trim().Length == 0)
                    {
                        MessageBox.Show(this, "Наименование должности обязательно.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (Convert.ToDecimal(row["BaseSalary"]) < 0)
                    {
                        MessageBox.Show(this, "Базовый оклад не может быть отрицательным.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                positionsAdapter.Update(dataSet.Positions);
                LoadData();
                MessageBox.Show(this, "Должности сохранены.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
