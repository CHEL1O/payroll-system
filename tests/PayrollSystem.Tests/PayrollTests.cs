using System;
using System.Data;

namespace PayrollSystem.Tests
{
    internal static class PayrollTests
    {
        public static void Run()
        {
            int december = SqlHelper.PeriodId(2026, 12);
            PrepareDecember(december);

            int count;
            decimal gross;
            decimal ndfl;
            decimal net;
            decimal contributions;

            PayrollService.Calculate(december, 1, out count, out gross, out ndfl, out net, out contributions);

            TestRunner.Check(count == 10, "рассчитано 10 сотрудников: " + count);
            TestRunner.Check(gross > 0, "фонд начислений положителен: " + gross.ToString("0.00"));
            TestRunner.Check(ndfl > 0, "НДФЛ удержан: " + ndfl.ToString("0.00"));
            TestRunner.Check(net > 0, "сумма к выплате положительна: " + net.ToString("0.00"));
            TestRunner.Check(contributions > 0, "страховые взносы начислены: " + contributions.ToString("0.00"));

            decimal other = SqlHelper.Sum(
                "SELECT SUM(OtherDeduction) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", december));
            TestRunner.Check(gross - ndfl - other == net,
                "баланс: начислено минус НДФЛ и прочие удержания равно сумме к выплате");

            decimal expectedContributions = SqlHelper.Sum(
                "SELECT SUM(ROUND(GrossAmount * 0.302, 2)) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", december));
            TestRunner.Check(expectedContributions == contributions,
                "страховые взносы равны 30,2 процента от начислений по каждой строке");

            TestRunner.Check(SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", december)) == count,
                "количество строк в базе совпадает с результатом расчета");

            CheckStoredTotals(december, gross, ndfl, net, contributions);
            CheckRowFormulas(december);
            CheckRecalculation(december);
            CheckErrors();
        }

        private static void PrepareDecember(int periodId)
        {
            SqlHelper.Execute(
                "UPDATE dbo.Payrolls SET Status = 1 WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
        }

        private static void CheckStoredTotals(int periodId, decimal gross, decimal ndfl,
            decimal net, decimal contributions)
        {
            decimal storedGross = SqlHelper.Sum(
                "SELECT SUM(GrossAmount) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            decimal storedNdfl = SqlHelper.Sum(
                "SELECT SUM(NdflAmount) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            decimal storedNet = SqlHelper.Sum(
                "SELECT SUM(NetAmount) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            decimal storedContributions = SqlHelper.Sum(
                "SELECT SUM(ContributionsAmount) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));

            TestRunner.Check(storedGross == gross, "выходной параметр начислений совпадает с базой");
            TestRunner.Check(storedNdfl == ndfl, "выходной параметр НДФЛ совпадает с базой");
            TestRunner.Check(storedNet == net, "выходной параметр к выплате совпадает с базой");
            TestRunner.Check(storedContributions == contributions,
                "выходной параметр взносов совпадает с базой");
        }

        private static void CheckRowFormulas(int periodId)
        {
            int badGross = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId " +
                "AND GrossAmount <> SalaryAmount + BonusAmount + AllowanceAmount",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(badGross == 0, "оклад, премия и надбавка образуют начисление");

            int badNet = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId " +
                "AND NetAmount <> GrossAmount - NdflAmount - OtherDeduction",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(badNet == 0, "сумма к выплате равна начислению минус удержания");

            int negative = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId " +
                "AND (NdflAmount < 0 OR NetAmount < 0 OR ContributionsAmount < 0)",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(negative == 0, "отрицательных сумм в расчетах нет");

            int salary = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND SalaryAmount > 0",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(salary > 0, "оклад начислен сотрудникам периода: " + salary);

            decimal other = SqlHelper.Sum(
                "SELECT SUM(OtherDeduction) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(other >= 0, "прочие удержания не отрицательны: " + other.ToString("0.00"));
        }

        private static void CheckRecalculation(int periodId)
        {
            int before = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.PayrollDetails d " +
                "INNER JOIN dbo.Payrolls p ON p.PayrollId = d.PayrollId " +
                "WHERE p.PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));

            int count;
            decimal gross, ndfl, net, contributions;
            PayrollService.Calculate(periodId, 2, out count, out gross, out ndfl, out net, out contributions);

            int after = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.PayrollDetails d " +
                "INNER JOIN dbo.Payrolls p ON p.PayrollId = d.PayrollId " +
                "WHERE p.PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));

            TestRunner.Check(count == 10, "повторный расчет не дублирует сотрудников: " + count);
            TestRunner.Check(after == before, "повторный расчет не дублирует строки расшифровки");
            TestRunner.Check(SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 1",
                SqlHelper.Int("@PeriodId", periodId)) == 10,
                "после повторного расчета все строки остаются черновиками");
        }

        private static void CheckErrors()
        {
            int october = SqlHelper.PeriodId(2026, 10);

            string closed = TestRunner.CaptureError(delegate
            {
                int count;
                decimal gross, ndfl, net, contributions;
                PayrollService.Calculate(october, 1, out count, out gross, out ndfl, out net, out contributions);
            });
            TestRunner.Check(closed != null && closed.Contains("закрыт"),
                "закрытый период нельзя пересчитать");

            string missing = TestRunner.CaptureError(delegate
            {
                int count;
                decimal gross, ndfl, net, contributions;
                PayrollService.Calculate(9999, 1, out count, out gross, out ndfl, out net, out contributions);
            });
            TestRunner.Check(missing != null && missing.Contains("не найден"),
                "несуществующий период отклонен");

            string unknownUser = TestRunner.CaptureError(delegate
            {
                int count;
                decimal gross, ndfl, net, contributions;
                PayrollService.Calculate(SqlHelper.PeriodId(2026, 12), 9999,
                    out count, out gross, out ndfl, out net, out contributions);
            });
            TestRunner.Check(unknownUser != null && unknownUser.Contains("Пользователь"),
                "расчет от имени неизвестного пользователя отклонен");
        }
    }
}
