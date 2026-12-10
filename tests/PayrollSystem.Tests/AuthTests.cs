using System;

namespace PayrollSystem.Tests
{
    internal static class AuthTests
    {
        public static void Run()
        {
            string stored = Convert.ToString(
                SqlHelper.Scalar("SELECT PasswordHash FROM dbo.Users WHERE Login = N'admin'"));

            TestRunner.Check(!string.IsNullOrEmpty(stored), "хеш администратора найден в базе");
            TestRunner.Check(stored != null && stored.IndexOf("admin123", StringComparison.Ordinal) < 0,
                "пароль не хранится в открытом виде");

            string[] parts = stored.Split(':');
            TestRunner.Check(parts.Length == 3, "формат хранения: итерации:соль:хеш");
            TestRunner.Check(parts[0] == "600000", "число итераций PBKDF2 равно 600000");
            TestRunner.Check(Convert.FromBase64String(parts[1]).Length == 16, "длина соли 16 байт");
            TestRunner.Check(Convert.FromBase64String(parts[2]).Length == 32, "длина хеша 32 байта");

            TestRunner.Check(Auth.VerifyPassword("admin123", stored), "пароль администратора подтвержден");
            TestRunner.Check(!Auth.VerifyPassword("admin124", stored), "неверный пароль отклонен");
            TestRunner.Check(!Auth.VerifyPassword("admin123", "broken"), "поврежденный хеш отклонен");
            TestRunner.Check(!Auth.VerifyPassword("admin123", null), "пустой хеш отклонен");

            string generated = Auth.HashPassword("test123");
            TestRunner.Check(Auth.VerifyPassword("test123", generated), "хеш, созданный приложением, проверяется");
            TestRunner.Check(!Auth.VerifyPassword("test124", generated), "другой пароль не подходит к новому хешу");
            TestRunner.Check(generated != Auth.HashPassword("test123"),
                "для одинаковых паролей создаются разные соли");

            CheckAccounts();
            CheckRoles();
        }

        private static void CheckAccounts()
        {
            string[] logins = { "admin", "buh", "ivanov" };
            string[] passwords = { "admin123", "buh123", "user123" };

            for (int i = 0; i < logins.Length; i++)
            {
                string hash = Convert.ToString(
                    SqlHelper.Scalar("SELECT PasswordHash FROM dbo.Users WHERE Login = @Login",
                        new System.Data.SqlClient.SqlParameter("@Login", logins[i])));

                TestRunner.Check(hash != null && Auth.VerifyPassword(passwords[i], hash),
                    "учетная запись " + logins[i] + " входит с демонстрационным паролем");
            }

            int activeUsers = SqlHelper.Count("SELECT COUNT(*) FROM dbo.Users WHERE IsBlocked = 0");
            TestRunner.Check(activeUsers >= 3, "активных учетных записей не меньше трех: " + activeUsers);
        }

        private static void CheckRoles()
        {
            Auth.CurrentRole = "EMPLOYEE";
            TestRunner.Check(Auth.IsInRole("EMPLOYEE"), "роль сотрудника распознается");
            TestRunner.Check(Auth.IsInRole("employee"), "проверка роли не зависит от регистра");
            TestRunner.Check(!Auth.IsInRole("ADMIN", "ACCOUNTANT"), "сотруднику закрыты другие роли");

            Auth.CurrentRole = "ACCOUNTANT";
            TestRunner.Check(Auth.IsInRole("ACCOUNTANT"), "роль бухгалтера распознается");
            TestRunner.Check(!Auth.IsInRole("ADMIN"), "бухгалтеру закрыто администрирование");

            Auth.CurrentRole = "ADMIN";
            TestRunner.Check(Auth.IsInRole("ADMIN", "ACCOUNTANT", "EMPLOYEE"),
                "администратору доступны все роли");

            Auth.CurrentRole = null;
            TestRunner.Check(!Auth.IsInRole("ADMIN"), "без роли доступ запрещен");
        }
    }
}
