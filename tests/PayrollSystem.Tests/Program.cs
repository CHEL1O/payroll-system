using System;
using System.Text;

namespace PayrollSystem.Tests
{
    internal static class Program
    {
        private static int Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Тестирование информационной системы начисления зарплаты");
            Console.WriteLine("Строка подключения: " + Db.ConnectionString);
            Console.WriteLine("Проверки выполняются на учебной базе PayrollDB.");
            Console.WriteLine("Перед запуском база должна быть создана скриптом database/PayrollDB.sql.");

            TestRunner.Group("Аутентификация и хранение паролей", AuthTests.Run);
            TestRunner.Group("Доступ к данным и типизированный DataSet", DataAccessTests.Run);
            TestRunner.Group("Расчет заработной платы", PayrollTests.Run);
            TestRunner.Group("Утверждение, выплата и отчетность", WorkflowTests.Run);

            return TestRunner.Summary();
        }
    }
}
