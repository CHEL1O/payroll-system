using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class PayrollForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private BindingSource payrollsSource = new BindingSource();
        private BindingSource detailsSource = new BindingSource();
        private ToolStripComboBox periodBox;
        private ToolStripLabel totalsLabel;
        private DataGridView payrollsGrid;
        private DataGridView detailsGrid;
        private DataTable employeesLookup;
        private DataTable statusLookup;
        private int currentPeriodId;
        private bool ready;

        public PayrollForm()
        {
            InitializeComponent();
            LoadLookups();
        }

        private void InitializeComponent()
        {
            this.Text = "Расчет заработной платы";
            this.Font = new Font("Segoe UI", 9F);
            this.ClientSize = new Size(1150, 680);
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
            AddButton(bar, "Рассчитать", delegate { Calculate(); });
            AddButton(bar, "Утвердить", delegate { Approve(); });
            AddButton(bar, "Выплатить", delegate { MarkPaid(); });
            AddButton(bar, "Обновить", delegate { OnPeriodChanged(); });
            AddButton(bar, "Экспорт в CSV", delegate { Export(); });
            totalsLabel = new ToolStripLabel();
            bar.Items.Add(new ToolStripSeparator());
            bar.Items.Add(totalsLabel);

            payrollsGrid = new DataGridView();
            payrollsGrid.Dock = DockStyle.Fill;
            payrollsGrid.AutoGenerateColumns = false;
            payrollsGrid.AllowUserToAddRows = false;
            payrollsGrid.AllowUserToDeleteRows = false;
            payrollsGrid.ReadOnly = true;
            payrollsGrid.RowHeadersVisible = false;
            payrollsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            payrollsGrid.MultiSelect = false;
            payrollsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            payrollsGrid.BackgroundColor = SystemColors.Window;
            payrollsGrid.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };

            DataGridViewComboBoxColumn employeeColumn = new DataGridViewComboBoxColumn();
            employeeColumn.DataPropertyName = "EmployeeId";
            employeeColumn.HeaderText = "Сотрудник";
            employeeColumn.DisplayMember = "FullName";
            employeeColumn.ValueMember = "EmployeeId";
            employeeColumn.FillWeight = 22;
            employeeColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            employeeColumn.ReadOnly = true;
            payrollsGrid.Columns.Add(employeeColumn);

            AddDecimal("SalaryAmount", "Оклад", 9);
            AddDecimal("BonusAmount", "Премия", 8);
            AddDecimal("AllowanceAmount", "Надбавка", 8);
            AddDecimal("GrossAmount", "Начислено", 9);
            AddDecimal("NdflAmount", "НДФЛ", 8);
            AddDecimal("OtherDeduction", "Удержания", 9);
            AddDecimal("NetAmount", "К выплате", 10);
            AddDecimal("ContributionsAmount", "Взносы", 9);

            DataGridViewComboBoxColumn statusColumn = new DataGridViewComboBoxColumn();
            statusColumn.DataPropertyName = "Status";
            statusColumn.HeaderText = "Статус";
            statusColumn.DisplayMember = "StatusName";
            statusColumn.ValueMember = "StatusId";
            statusColumn.FillWeight = 12;
            statusColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            statusColumn.ReadOnly = true;
            payrollsGrid.Columns.Add(statusColumn);

            DataGridViewTextBoxColumn calculatedColumn = new DataGridViewTextBoxColumn();
            calculatedColumn.DataPropertyName = "CalculatedAt";
            calculatedColumn.HeaderText = "Рассчитан";
            calculatedColumn.FillWeight = 12;
            calculatedColumn.ReadOnly = true;
            calculatedColumn.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            payrollsGrid.Columns.Add(calculatedColumn);

            detailsGrid = new DataGridView();
            detailsGrid.Dock = DockStyle.Fill;
            detailsGrid.AutoGenerateColumns = false;
            detailsGrid.AllowUserToAddRows = false;
            detailsGrid.ReadOnly = true;
            detailsGrid.RowHeadersVisible = false;
            detailsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            detailsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            detailsGrid.BackgroundColor = SystemColors.Window;

            AddDetailText("DetailType", "Вид", 20);
            AddDetailText("Name", "Наименование", 55);
            AddDetailDecimal("Amount", "Сумма", 25);

            Label detailsLabel = new Label();
            detailsLabel.Text = "Расшифровка начислений и удержаний";
            detailsLabel.Dock = DockStyle.Top;
            detailsLabel.Height = 24;
            detailsLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            Panel detailsPanel = new Panel();
            detailsPanel.Dock = DockStyle.Fill;
            detailsPanel.Controls.Add(detailsGrid);
            detailsPanel.Controls.Add(detailsLabel);
            detailsLabel.BringToFront();

            SplitContainer split = new SplitContainer();
            split.Dock = DockStyle.Fill;
            split.Orientation = Orientation.Horizontal;
            split.Panel1.Controls.Add(payrollsGrid);
            split.Panel2.Controls.Add(detailsPanel);
            split.SplitterDistance = 380;

            this.Controls.Add(split);
            this.Controls.Add(bar);
            bar.BringToFront();

            payrollsSource.PositionChanged += delegate { LoadDetails(); };
        }

        private static void AddButton(ToolStrip bar, string text, EventHandler handler)
        {
            ToolStripButton button = new ToolStripButton(text);
            button.DisplayStyle = ToolStripItemDisplayStyle.Text;
            button.Click += handler;
            bar.Items.Add(button);
        }

        private void AddDecimal(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            column.ReadOnly = true;
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            payrollsGrid.Columns.Add(column);
        }

        private void AddDetailText(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            detailsGrid.Columns.Add(column);
        }

        private void AddDetailDecimal(string property, string header, int fill)
        {
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = property;
            column.HeaderText = header;
            column.FillWeight = fill;
            column.DefaultCellStyle.Format = "N2";
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            detailsGrid.Columns.Add(column);
        }

        private void LoadLookups()
        {
            try
            {
                employeesLookup = Lookups.Employees();

                statusLookup = new DataTable();
                statusLookup.Columns.Add("StatusId", typeof(int));
                statusLookup.Columns.Add("StatusName", typeof(string));
                statusLookup.Rows.Add(1, "Рассчитано");
                statusLookup.Rows.Add(2, "Утверждено");
                statusLookup.Rows.Add(3, "Выплачено");

                ((DataGridViewComboBoxColumn)payrollsGrid.Columns[0]).DataSource = employeesLookup;
                ((DataGridViewComboBoxColumn)payrollsGrid.Columns[9]).DataSource = statusLookup;

                payrollsSource.DataSource = dataSet;
                payrollsSource.DataMember = "Payrolls";
                payrollsGrid.DataSource = payrollsSource;

                detailsSource.DataSource = dataSet;
                detailsSource.DataMember = "PayrollDetails";
                detailsGrid.DataSource = detailsSource;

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

            try
            {
                DataLoaders.FillPayrolls(dataSet, currentPeriodId);
                LoadDetails();
                UpdateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDetails()
        {
            dataSet.PayrollDetails.Clear();

            DataRowView view = payrollsSource.Current as DataRowView;
            if (view == null)
                return;

            int payrollId = Convert.ToInt32(view["PayrollId"]);
            if (payrollId <= 0)
                return;

            try
            {
                DataLoaders.FillPayrollDetails(dataSet, payrollId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTotals()
        {
            int count = dataSet.Payrolls.Rows.Count;
            decimal gross = 0;
            decimal ndfl = 0;
            decimal net = 0;
            decimal contributions = 0;

            foreach (PayrollDataSet.PayrollsRow row in dataSet.Payrolls.Rows)
            {
                gross += row.GrossAmount;
                ndfl += row.NdflAmount;
                net += row.NetAmount;
                contributions += row.ContributionsAmount;
            }

            totalsLabel.Text = string.Format(
                "Записей: {0}   Фонд: {1:N2}   НДФЛ: {2:N2}   К выплате: {3:N2}   Взносы: {4:N2}",
                count, gross, ndfl, net, contributions);
        }

        private void Calculate()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (currentPeriodId == 0)
                return;

            if (MessageBox.Show(this, "Выполнить расчет заработной платы за выбранный период?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int count;
                decimal gross;
                decimal ndfl;
                decimal net;
                decimal contributions;

                PayrollService.Calculate(currentPeriodId, Auth.CurrentUserId,
                    out count, out gross, out ndfl, out net, out contributions);

                OnPeriodChanged();

                MessageBox.Show(this, string.Format(
                    "Расчет выполнен.\r\nСотрудников: {0}\r\nНачислено: {1:N2}\r\nНДФЛ: {2:N2}\r\nК выплате: {3:N2}",
                    count, gross, ndfl, net),
                    "Расчет завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Расчет не выполнен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Approve()
        {
            if (!Guard.Require("ADMIN"))
                return;

            if (currentPeriodId == 0)
                return;

            if (MessageBox.Show(this, "Утвердить расчеты за выбранный период?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int updated = PayrollService.Approve(currentPeriodId, Auth.CurrentUserId);
                OnPeriodChanged();
                MessageBox.Show(this, "Утверждено записей: " + updated, "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Операция не выполнена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MarkPaid()
        {
            if (!Guard.Require("ADMIN"))
                return;

            if (currentPeriodId == 0)
                return;

            if (MessageBox.Show(this, "Отметить расчеты как выплаченные?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int updated = PayrollService.MarkPaid(currentPeriodId, Auth.CurrentUserId);
                OnPeriodChanged();
                MessageBox.Show(this, "Выплачено записей: " + updated, "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Операция не выполнена", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Export()
        {
            if (!Guard.Require("ADMIN", "ACCOUNTANT"))
                return;

            if (payrollsGrid.Rows.Count == 0)
                return;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV файл (*.csv)|*.csv";
                dialog.FileName = "payroll_" + currentPeriodId + ".csv";

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder builder = new StringBuilder();
                    for (int i = 0; i < payrollsGrid.Columns.Count; i++)
                    {
                        if (i > 0)
                            builder.Append(';');
                        builder.Append(payrollsGrid.Columns[i].HeaderText);
                    }
                    builder.AppendLine();

                    foreach (DataGridViewRow row in payrollsGrid.Rows)
                    {
                        if (row.IsNewRow)
                            continue;

                        for (int i = 0; i < payrollsGrid.Columns.Count; i++)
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
