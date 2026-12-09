using System;
using System.Drawing;
using System.Windows.Forms;

namespace PayrollSystem
{
    public class PasswordDialog : Form
    {
        private TextBox passwordBox;

        public string Password
        {
            get { return passwordBox.Text; }
        }

        public PasswordDialog(string title)
        {
            this.Text = title;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.ClientSize = new Size(360, 140);
            this.Font = new Font("Segoe UI", 9F);

            Label label = new Label();
            label.Text = "Новый пароль:";
            label.SetBounds(16, 20, 120, 24);
            this.Controls.Add(label);

            passwordBox = new TextBox();
            passwordBox.SetBounds(16, 48, 328, 26);
            passwordBox.UseSystemPasswordChar = true;
            this.Controls.Add(passwordBox);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(158, 92, 90, 30);
            ok.DialogResult = DialogResult.OK;
            this.Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Отмена";
            cancel.SetBounds(254, 92, 90, 30);
            cancel.DialogResult = DialogResult.Cancel;
            this.Controls.Add(cancel);

            this.AcceptButton = ok;
            this.CancelButton = cancel;
        }
    }
}
