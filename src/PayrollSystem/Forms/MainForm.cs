using System;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class MainForm : Form
    {
        private MenuStrip menu;
        private StatusStrip status;
        private ToolStripStatusLabel statusUser;
        private ToolStripStatusLabel statusRole;

        public MainForm()
        {
            InitializeComponent();
            BuildMenu();
        }

        private void InitializeComponent()
        {
            this.Text = "Информационная система начисления зарплаты";
            this.WindowState = FormWindowState.Maximized;
            this.IsMdiContainer = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);

            menu = new MenuStrip();
            menu.Font = new Font("Segoe UI", 9F);
            this.MainMenuStrip = menu;
            this.Controls.Add(menu);

            status = new StatusStrip();
            statusUser = new ToolStripStatusLabel();
            statusRole = new ToolStripStatusLabel();
            status.Items.Add(statusUser);
            status.Items.Add(new ToolStripStatusLabel { Spring = true });
            status.Items.Add(statusRole);
            this.Controls.Add(status);
        }

        private void BuildMenu()
        {
            statusUser.Text = "Пользователь: " + Auth.CurrentFullName;
            statusRole.Text = "Роль: " + RoleTitle(Auth.CurrentRole);

            ToolStripMenuItem fileMenu = new ToolStripMenuItem("Файл");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");
            exitItem.Click += delegate { this.Close(); };
            fileMenu.DropDownItems.Add(exitItem);

            ToolStripMenuItem refMenu = new ToolStripMenuItem("Справочники");
            AddItem(refMenu, "Сотрудники", delegate { OpenChild(typeof(EmployeesForm)); });
            AddItem(refMenu, "Подразделения и должности", delegate { OpenChild(typeof(ReferenceForm)); });
            AddItem(refMenu, "Расчетные периоды", delegate { OpenChild(typeof(PeriodsForm)); });

            ToolStripMenuItem workMenu = new ToolStripMenuItem("Работа");
            AddItem(workMenu, "Табель учета рабочего времени", delegate { OpenChild(typeof(TimesheetForm)); });
            AddItem(workMenu, "Расчет заработной платы", delegate { OpenChild(typeof(PayrollForm)); });

            ToolStripMenuItem reportMenu = new ToolStripMenuItem("Отчеты");
            AddItem(reportMenu, "Сводная ведомость", delegate { OpenChild(typeof(ReportForm)); });
            AddItem(reportMenu, "Мои расчетные листки", delegate { OpenChild(typeof(MyPayrollForm)); });

            ToolStripMenuItem adminMenu = new ToolStripMenuItem("Администрирование");
            AddItem(adminMenu, "Пользователи", delegate { OpenChild(typeof(UsersForm)); });

            ToolStripMenuItem helpMenu = new ToolStripMenuItem("Справка");
            AddItem(helpMenu, "О программе", delegate
            {
                MessageBox.Show(this,
                    "Информационная система начисления зарплаты\r\n" +
                    "Курсовой проект, группа 424\r\n" +
                    "Специальность 09.02.07",
                    "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            menu.Items.Add(fileMenu);
            menu.Items.Add(refMenu);
            menu.Items.Add(workMenu);
            menu.Items.Add(reportMenu);
            menu.Items.Add(adminMenu);
            menu.Items.Add(helpMenu);

            bool employee = Auth.IsInRole("EMPLOYEE");
            refMenu.Visible = !employee;
            workMenu.Visible = !employee;
            reportMenu.DropDownItems[1].Visible = employee;
            adminMenu.Visible = Auth.IsInRole("ADMIN");

            if (employee)
            {
                reportMenu.Text = "Расчетные листки";
                reportMenu.DropDownItems[0].Visible = false;
                OpenChild(typeof(MyPayrollForm));
            }
        }

        private static void AddItem(ToolStripMenuItem parent, string text, EventHandler handler)
        {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Click += handler;
            parent.DropDownItems.Add(item);
        }

        private void OpenChild(Type formType)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.GetType() == formType)
                {
                    child.Activate();
                    return;
                }
            }

            Form form = (Form)Activator.CreateInstance(formType);
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private static string RoleTitle(string code)
        {
            switch (code)
            {
                case "ADMIN": return "Администратор";
                case "ACCOUNTANT": return "Бухгалтер";
                case "EMPLOYEE": return "Сотрудник";
                default: return code;
            }
        }
    }
}
