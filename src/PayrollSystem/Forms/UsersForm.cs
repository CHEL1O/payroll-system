using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class UsersForm : Form
    {
        private PayrollDataSet dataSet = new PayrollDataSet();
        private UsersTableAdapter usersAdapter = new UsersTableAdapter();
        private RolesTableAdapter rolesAdapter = new RolesTableAdapter();
        private BindingSource usersSource = new BindingSource();
        private BindingSource rolesSource = new BindingSource();
        private DataGridView grid;

        public UsersForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void InitializeComponent()
        {
            this.Text = "Пользователи";
            this.Font = new Font("Segoe UI", 9F);
            this.Padding = new Padding(8);

            ToolStrip bar = new ToolStrip();
            bar.GripStyle = ToolStripGripStyle.Hidden;
            bar.RenderMode = ToolStripRenderMode.System;
            AddButton(bar, "Добавить", delegate { AddRow(); });
            AddButton(bar, "Удалить", delegate { RemoveRow(); });
            AddButton(bar, "Сохранить", delegate { Save(); });
            AddButton(bar, "Обновить", delegate { LoadData(); });
            bar.Items.Add(new ToolStripSeparator());
            AddButton(bar, "Сбросить пароль", delegate { ResetPassword(); });

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.DataError += delegate(object s, DataGridViewDataErrorEventArgs e) { e.ThrowException = false; };

            DataGridViewTextBoxColumn loginColumn = new DataGridViewTextBoxColumn();
            loginColumn.DataPropertyName = "Login";
            loginColumn.HeaderText = "Логин";
            loginColumn.FillWeight = 18;
            grid.Columns.Add(loginColumn);

            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.DataPropertyName = "FullName";
            nameColumn.HeaderText = "ФИО";
            nameColumn.FillWeight = 42;
            grid.Columns.Add(nameColumn);

            DataGridViewComboBoxColumn roleColumn = new DataGridViewComboBoxColumn();
            roleColumn.DataPropertyName = "RoleId";
            roleColumn.HeaderText = "Роль";
            roleColumn.DisplayMember = "Name";
            roleColumn.ValueMember = "RoleId";
            roleColumn.FillWeight = 25;
            roleColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            grid.Columns.Add(roleColumn);

            DataGridViewCheckBoxColumn blockedColumn = new DataGridViewCheckBoxColumn();
            blockedColumn.DataPropertyName = "IsBlocked";
            blockedColumn.HeaderText = "Заблокирован";
            blockedColumn.FillWeight = 15;
            grid.Columns.Add(blockedColumn);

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

        private void LoadData()
        {
            try
            {
                rolesAdapter.Fill(dataSet.Roles);
                usersAdapter.Fill(dataSet.Users);

                rolesSource.DataSource = dataSet;
                rolesSource.DataMember = "Roles";
                usersSource.DataSource = dataSet;
                usersSource.DataMember = "Users";

                ((DataGridViewComboBoxColumn)grid.Columns[2]).DataSource = rolesSource;
                grid.DataSource = usersSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка загрузки", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddRow()
        {
            if (!Guard.Require("ADMIN"))
                return;

            usersSource.AddNew();
            grid.CurrentCell = grid.Rows[grid.Rows.Count - 1].Cells[0];
            grid.BeginEdit(true);
        }

        private void RemoveRow()
        {
            if (!Guard.Require("ADMIN"))
                return;

            if (usersSource.Count == 0)
                return;

            DataRowView view = usersSource.Current as DataRowView;
            if (view != null && Convert.ToInt32(view["UserId"]) == Auth.CurrentUserId)
            {
                MessageBox.Show(this, "Нельзя удалить собственную учетную запись.", "Проверка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(this, "Удалить выбранного пользователя?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                usersSource.RemoveCurrent();
            }
        }

        private void Save()
        {
            if (!Guard.Require("ADMIN"))
                return;

            try
            {
                grid.EndEdit();
                usersSource.EndEdit();

                foreach (PayrollDataSet.UsersRow row in dataSet.Users.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Unchanged)
                        continue;

                    if (string.IsNullOrWhiteSpace(row.Login) || string.IsNullOrWhiteSpace(row.FullName))
                    {
                        MessageBox.Show(this, "Заполните логин и ФИО.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (row.RoleId <= 0)
                    {
                        MessageBox.Show(this, "Выберите роль пользователя.", "Проверка",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (row.RowState == DataRowState.Added && string.IsNullOrEmpty(row.PasswordHash))
                    {
                        using (PasswordDialog dialog = new PasswordDialog("Пароль для " + row.Login))
                        {
                            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.Password.Length < 5)
                            {
                                MessageBox.Show(this, "Пароль должен содержать не менее 5 символов.", "Проверка",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            row.PasswordHash = Auth.HashPassword(dialog.Password);
                        }
                    }
                }

                usersAdapter.Update(dataSet.Users);
                LoadData();
                MessageBox.Show(this, "Пользователи сохранены.", "Сообщение",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetPassword()
        {
            if (!Guard.Require("ADMIN"))
                return;

            DataRowView view = usersSource.Current as DataRowView;
            if (view == null)
                return;

            PayrollDataSet.UsersRow row = (PayrollDataSet.UsersRow)view.Row;

            using (PasswordDialog dialog = new PasswordDialog("Новый пароль для " + row.Login))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                if (dialog.Password.Length < 5)
                {
                    MessageBox.Show(this, "Пароль должен содержать не менее 5 символов.", "Проверка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    row.PasswordHash = Auth.HashPassword(dialog.Password);
                    usersAdapter.Update(dataSet.Users);
                    LoadData();
                    MessageBox.Show(this, "Пароль изменен.", "Сообщение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
