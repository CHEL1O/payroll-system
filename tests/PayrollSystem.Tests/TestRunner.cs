using System;

namespace PayrollSystem.Tests
{
    internal static class TestRunner
    {
        private static int passed;
        private static int failed;

        public static int Passed
        {
            get { return passed; }
        }

        public static int Failed
        {
            get { return failed; }
        }

        public static void Section(string title)
        {
            Console.WriteLine();
            Console.WriteLine("== " + title + " ==");
        }

        public static void Check(bool condition, string name)
        {
            if (condition)
            {
                passed++;
                Console.WriteLine("  OK   " + name);
            }
            else
            {
                failed++;
                Console.WriteLine("  FAIL " + name);
            }
        }

        public static void Group(string title, Action tests)
        {
            Section(title);
            try
            {
                tests();
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine("  FAIL группа прервана: " + ex.GetType().Name + ": " + ex.Message);
            }
        }

        public static string CaptureError(Action action)
        {
            try
            {
                action();
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static int Summary()
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', 60));
            Console.WriteLine("Пройдено проверок: " + passed + ", не пройдено: " + failed);

            if (failed == 0)
            {
                Console.WriteLine("РЕЗУЛЬТАТ: все проверки пройдены");
                return 0;
            }

            Console.WriteLine("РЕЗУЛЬТАТ: обнаружены ошибки");
            return 1;
        }
    }
}
