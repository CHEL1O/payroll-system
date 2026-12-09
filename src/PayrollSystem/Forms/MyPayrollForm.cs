using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class MyPayrollForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private BindingSource payrollsSource = new BindingSource();
        private BindingSource detailsSource = new BindingSource();
        private ToolStripLabel titleLabel;
        private DataGridView payrollsGrid;
        private DataGridView detailsGrid;
        private DataTable periodsLookup;
        private DataTable statusLookup;
        private int employeeId;

        public MyPayrollForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Мои расчетные листки";
            this.Font = new Font("Segoe UI", 9F);
            this.ClientSize = new Size(1050, 600);
            this.Padding = new Padding(8);

            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            AddButton(bar, "Обновить", delegate { LoadData(); });
            titleLabel = new ToolStripLabel();
            bar.Items.Add(new ToolStripSeparator());
            bar.Items.Add(titleLabel);

            payrollsGrid = new DataGridView();
            payrollsGrid.Dock = DockStyle.Fill;
            payrollsGrid.AutoGenerateColumns = false;
            payrollsGrid.AllowUserToAddRows = false;
            payrollsGrid.ReadOnly = true;
            payrollsGrid.RowHeadersVisible = false;
            payrollsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            payrollsGrid.MultiSelect = false;
            payrollsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            payrollsGrid.BackgroundColor = SystemColors.Window;
            payrollsGrid.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };

            DataGridViewComboBoxColumn periodColumn = new DataGridViewComboBoxColumn();
            periodColumn.DataPropertyName = "PeriodId";
            periodColumn.HeaderText = "Период";
            periodColumn.DisplayMember = "PeriodName";
            periodColumn.ValueMember = "PeriodId";
            periodColumn.FillWeight = 10;
            periodColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            periodColumn.ReadOnly = true;
            payrollsGrid.Columns.Add(periodColumn);

            AddMoney("SalaryAmount", "Оклад", 10);
            AddMoney("BonusAmount", "Премия", 9);
            AddMoney("AllowanceAmount", "Надбавка", 9);
            AddMoney("GrossAmount", "Начислено", 10);
            AddMoney("NdflAmount", "НДФЛ", 9);
            AddMoney("OtherDeduction", "Удержания", 9);
            AddMoney("NetAmount", "К выплате", 11);

            DataGridViewComboBoxColumn statusColumn = new DataGridViewComboBoxColumn();
            statusColumn.DataPropertyName = "Status";
            statusColumn.HeaderText = "Статус";
            statusColumn.DisplayMember = "StatusName";
            statusColumn.ValueMember = "StatusId";
            statusColumn.FillWeight = 11;
            statusColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
            statusColumn.ReadOnly = true;
            payrollsGrid.Columns.Add(statusColumn);

            detailsGrid = new DataGridView();
            detailsGrid.Dock = DockStyle.Fill;
            detailsGrid.AutoGenerateColumns = false;
            detailsGrid.AllowUserToAddRows = false;
            detailsGrid.ReadOnly = true;
            detailsGrid.RowHeadersVisible = false;
            detailsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            detailsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            detailsGrid.BackgroundColor = SystemColors.Window;

            AddDetailText("DetailType", "Вид", 25);
            AddDetailText("Name", "Наименование", 50);
            AddDetailDecimal("Amount", "Сумма", 25);

            Label detailsLabel = new Label();
            detailsLabel.Text = "Состав расчетного листка";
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
            split.SplitterDistance = 340;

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

        private void AddMoney(string property, string header, int fill)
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

        private void LoadData()
        {
            if (!Auth.CurrentEmployeeId.HasValue)
            {
                titleLabel.Text = "Учетная запись не связана с сотрудником.";
                return;
            }

            employeeId = Auth.CurrentEmployeeId.Value;
            titleLabel.Text = Auth.CurrentFullName;

            try
            {
                periodsLookup = Lookups.Periods();

                statusLookup = new DataTable();
                statusLookup.Columns.Add("StatusId", typeof(int));
                statusLookup.Columns.Add("StatusName", typeof(string));
                statusLookup.Rows.Add(1, "Рассчитано");
                statusLookup.Rows.Add(2, "Утверждено");
                statusLookup.Rows.Add(3, "Выплачено");

                ((DataGridViewComboBoxColumn)payrollsGrid.Columns[0]).DataSource = periodsLookup;
                ((DataGridViewComboBoxColumn)payrollsGrid.Columns[8]).DataSource = statusLookup;

                payrollsSource.DataSource = dataSet;
                payrollsSource.DataMember = "Payrolls";
                payrollsGrid.DataSource = payrollsSource;

                detailsSource.DataSource = dataSet;
                detailsSource.DataMember = "PayrollDetails";
                detailsGrid.DataSource = detailsSource;

                DataLoaders.FillPayrollsForEmployee(dataSet, employeeId);
                LoadDetails();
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
    }
}
