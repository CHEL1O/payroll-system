using System.Windows.Forms;

namespace PayrollSystem
{
    public static class Guard
    {
        public static bool Require(params string[] roles)
        {
            if (Auth.IsInRole(roles))
                return true;

            MessageBox.Show("Недостаточно прав для выполнения операции.",
                "Доступ запрещен", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
