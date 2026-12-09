using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class LoginForm : Form
    {
        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        private Label lblError;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Вход в систему";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(420, 300);
            this.Font = new Font("Segoe UI", 9F);

            Label lblTitle = new Label();
            lblTitle.Text = "Информационная система\r\nначисления зарплаты";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.SetBounds(20, 18, 380, 60);
            this.Controls.Add(lblTitle);

            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.SetBounds(50, 100, 90, 24);
            this.Controls.Add(lblLogin);

            txtLogin = new TextBox();
            txtLogin.SetBounds(145, 98, 220, 26);
            this.Controls.Add(txtLogin);

            Label lblPassword = new Label();
            lblPassword.Text = "Пароль:";
            lblPassword.SetBounds(50, 140, 90, 24);
            this.Controls.Add(lblPassword);

            txtPassword = new TextBox();
            txtPassword.SetBounds(145, 138, 220, 26);
            txtPassword.UseSystemPasswordChar = true;
            this.Controls.Add(txtPassword);

            lblError = new Label();
            lblError.ForeColor = Color.Firebrick;
            lblError.SetBounds(50, 172, 320, 36);
            this.Controls.Add(lblError);

            btnLogin = new Button();
            btnLogin.Text = "Войти";
            btnLogin.SetBounds(145, 214, 105, 32);
            btnLogin.Click += new EventHandler(btnLogin_Click);
            this.Controls.Add(btnLogin);

            btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.SetBounds(260, 214, 105, 32);
            btnExit.Click += new EventHandler(btnExit_Click);
            this.Controls.Add(btnExit);

            this.AcceptButton = btnLogin;
            this.CancelButton = btnExit;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login.Length == 0 || password.Length == 0)
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                const string sql =
                    "SELECT u.UserId, u.Login, u.PasswordHash, u.FullName, u.IsBlocked, " +
                    "u.EmployeeId, r.Code AS RoleCode, r.Name AS RoleName " +
                    "FROM dbo.Users u INNER JOIN dbo.Roles r ON r.RoleId = u.RoleId " +
                    "WHERE u.Login = @Login";

                using (SqlConnection connection = Db.CreateConnection())
                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@Login", SqlDbType.NVarChar, 50).Value = login;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            lblError.Text = "Пользователь с таким логином не найден.";
                            return;
                        }

                        bool isBlocked = reader.GetBoolean(reader.GetOrdinal("IsBlocked"));
                        if (isBlocked)
                        {
                            lblError.Text = "Учетная запись заблокирована.";
                            return;
                        }

                        string hash = reader.GetString(reader.GetOrdinal("PasswordHash"));
                        if (!Auth.VerifyPassword(password, hash))
                        {
                            lblError.Text = "Неверный пароль.";
                            return;
                        }

                        Auth.CurrentUserId = reader.GetInt32(reader.GetOrdinal("UserId"));
                        Auth.CurrentLogin = reader.GetString(reader.GetOrdinal("Login"));
                        Auth.CurrentFullName = reader.GetString(reader.GetOrdinal("FullName"));
                        Auth.CurrentRole = reader.GetString(reader.GetOrdinal("RoleCode"));

                        int employeeOrdinal = reader.GetOrdinal("EmployeeId");
                        Auth.CurrentEmployeeId = reader.IsDBNull(employeeOrdinal)
                            ? (int?)null
                            : reader.GetInt32(employeeOrdinal);
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка подключения к базе данных.";
                MessageBox.Show(this, ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
