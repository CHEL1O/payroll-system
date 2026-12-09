using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class ReportForm : Form
    {
        private BindingSource source = new BindingSource();
        private ToolStripComboBox periodBox;
        private ToolStripComboBox departmentBox;
        private ToolStripLabel totalsLabel;
        private DataGridView grid;
        private DataTable reportTable;

        public ReportForm()
        {
            InitializeComponent();
            LoadLookups();
        }

        private void InitializeComponent()
        {
            this.Text = "Сводная ведомость";
            this.Font = new Font("Segoe UI", 9F);
            this.ClientSize = new Size(1150, 620);
            this.Padding = new Padding(8);

            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            bar.Items.Add(new ToolStripLabel("Период:"));
            periodBox = new ToolStripComboBox();
            periodBox.DropDownStyle = ComboBoxStyle.DropDownList;
            periodBox.Width = 120;
            periodBox.SelectedIndexChanged += delegate { Build(); };
            bar.Items.Add(periodBox);
            bar.Items.Add(new ToolStripLabel("Подразделение:"));
            departmentBox = new ToolStripComboBox();
            departmentBox.DropDownStyle = ComboBoxStyle.DropDownList;
            departmentBox.Width = 190;
            departmentBox.SelectedIndexChanged += delegate { Build(); };
            bar.Items.Add(departmentBox);
            bar.Items.Add(new ToolStripSeparator());
            AddButton(bar, "Построить", delegate { Build(); });
            AddButton(bar, "Экспорт в CSV", delegate { Export(); });
            totalsLabel = new ToolStripLabel();
            bar.Items.Add(new ToolStripSeparator());
            bar.Items.Add(totalsLabel);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;

            AddText("PeriodName", "Период", 7);
            AddText("EmployeeName", "Сотрудник", 17);
            AddText("DepartmentName", "Подразделение", 13);
            AddText("PositionName", "Должность", 12);
            AddMoney("SalaryAmount", "Оклад", 8);
            AddMoney("BonusAmount", "Премия", 7);
            AddMoney("AllowanceAmount", "Надбавка", 7);
            AddMoney("GrossAmount", "Начислено", 8);
            AddMoney("NdflAmount", "НДФЛ", 7);
            AddMoney("OtherDeduction", "Удержания", 7);
            AddMoney("NetAmount", "К выплате", 8);
            AddText("StatusName", "Статус", 8);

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

        private void AddMoney(string property, string header, int fill)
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
                DataTable departments = Lookups.Query(
                    "SELECT DepartmentId, Name FROM dbo.Departments ORDER BY Name");
                DataRow all = departments.NewRow();
                all["DepartmentId"] = 0;
                all["Name"] = "Все подразделения";
                departments.Rows.InsertAt(all, 0);

                departmentBox.ComboBox.DataSource = departments;
                departmentBox.ComboBox.DisplayMember = "Name";
                departmentBox.ComboBox.ValueMember = "DepartmentId";

                periodBox.ComboBox.DataSource = Lookups.Periods();
                periodBox.ComboBox.DisplayMember = "PeriodName";
                periodBox.ComboBox.ValueMember = "PeriodId";

                if (periodBox.Items.Count > 0)
                    periodBox.SelectedIndex = periodBox.Items.Count - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Build()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            DataRowView periodView = periodBox.SelectedItem as DataRowView;
            DataRowView departmentView = departmentBox.SelectedItem as DataRowView;
            if (periodView == null || departmentView == null)
                return;

            int periodId = Convert.ToInt32(periodView["PeriodId"]);
            int departmentId = Convert.ToInt32(departmentView["DepartmentId"]);

            const string sql =
                "SELECT r.PeriodId, r.PeriodName, r.EmployeeName, r.DepartmentName, r.PositionName, " +
                "r.SalaryAmount, r.BonusAmount, r.AllowanceAmount, r.GrossAmount, r.NdflAmount, " +
                "r.OtherDeduction, r.NetAmount, r.StatusName " +
                "FROM dbo.vw_PayrollReport r " +
                "WHERE r.PeriodId = @PeriodId " +
                "AND (@DepartmentId = 0 OR r.DepartmentName = " +
                "(SELECT Name FROM dbo.Departments WHERE DepartmentId = @DepartmentId)) " +
                "ORDER BY r.DepartmentName, r.EmployeeName";

            try
            {
                using (SqlConnection connection = Db.CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@PeriodId", SqlDbType.Int).Value = periodId;
                    command.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = departmentId;

                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        reportTable = new DataTable();
                        adapter.Fill(reportTable);
                    }
                }

                source.DataSource = reportTable;
                grid.DataSource = source;
                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка построения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotals()
        {
            decimal gross = 0;
            decimal ndfl = 0;
            decimal net = 0;

            if (reportTable != null)
            {
                foreach (DataRow row in reportTable.Rows)
                {
                    gross += Convert.ToDecimal(row["GrossAmount"]);
                    ndfl += Convert.ToDecimal(row["NdflAmount"]);
                    net += Convert.ToDecimal(row["NetAmount"]);
                }
            }

            int count = reportTable == null ? 0 : reportTable.Rows.Count;
            totalsLabel.Text = string.Format(
                "Строк: {0}   Начислено: {1:N2}   НДФЛ: {2:N2}   К выплате: {3:N2}",
                count, gross, ndfl, net);
        }

        private void Export()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (grid.Rows.Count == 0)
                return;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV файл (*.csv)|*.csv";
                dialog.FileName = "report.csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < grid.Columns.Count; i++)
                    {
                        if (i > 0)
                            builder.Append(';');
                        builder.Append(grid.Columns[i].HeaderText);
                    }
                    builder.AppendLine();

                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            if (i > 0)
                                builder.Append(';');
                            object value = row.Cells[i].FormattedValue;
                            builder.Append(value == null ? string.Empty : value.ToString());
                        }
                        builder.AppendLine();
                    }

                    File.WriteAllText(dialog.FileName, builder.ToString(), new UTF8Encoding(true));
                    MessageBox.Show(this, "Файл сохранен: " + dialog.FileName, "Экспорт",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Ошибка экспорта", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
