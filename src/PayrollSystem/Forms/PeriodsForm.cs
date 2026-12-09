using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class PeriodsForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private PayPeriodsTableAdapter adapter = new PayPeriodsTableAdapter();
        private BindingSource source = new BindingSource();
        private DataGridView grid;

        public PeriodsForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Расчетные периоды";
            this.Font = new Font("Segoe UI", 9F);
            this.Padding = new Padding(8);

            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            AddButton(bar, "Добавить", delegate { source.AddNew(); });
            AddButton(bar, "Удалить", delegate { RemoveCurrent(); });
            AddButton(bar, "Сохранить", delegate { Save(); });
            AddButton(bar, "Обновить", delegate { LoadData(); });

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;

            AddText("Year", "Год", 10);
            AddText("Month", "Месяц", 10);
            AddDate("StartDate", "Начало", 16);
            AddDate("EndDate", "Окончание", 16);
            AddText("WorkDaysNorm", "Рабочих дней", 14);
            AddCheck("IsClosed", "Закрыт", 10);
            AddDate("CreatedAt", "Создан", 18);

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

        private void LoadData()
        {
            try
            {
                adapter.Fill(dataSet.PayPeriods);
                source.DataSource = dataSet;
                source.DataMember = "PayPeriods";
                grid.DataSource = source;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveCurrent()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (source.Count == 0)
                return;

            if (MessageBox.Show(this, "Удалить выбранный период?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                source.RemoveCurrent();
            }
        }

        private void Save()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            try
            {
                grid.EndEdit();
                source.EndEdit();

                foreach (DataRow row in dataSet.PayPeriods.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    int year = Convert.ToInt32(row["Year"]);
                    int month = Convert.ToInt32(row["Month"]);
                    int norm = Convert.ToInt32(row["WorkDaysNorm"]);
                    DateTime start = Convert.ToDateTime(row["StartDate"]);
                    DateTime end = Convert.ToDateTime(row["EndDate"]);

                    if (year < 2000 || year > 2100 || month < 1 || month > 12)
                    {
                        MessageBox.Show(this, "Проверьте год и месяц периода.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (norm < 1 || norm > 31 || start > end)
                    {
                        MessageBox.Show(this, "Проверьте даты и норму рабочих дней.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                adapter.Update(dataSet.PayPeriods);
                LoadData();
                MessageBox.Show(this, "Периоды сохранены.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
