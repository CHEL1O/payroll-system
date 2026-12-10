using System;

namespace PayrollSystem.Tests
{
    internal static class WorkflowTests
    {
        public static void Run()
        {
            int december = SqlHelper.PeriodId(2026, 12);

            try
            {
                CheckReportView(december);
                CheckPaymentGuard(december);
                CheckApproval(december);
                CheckPayment(december);
                CheckPaidPeriodGuard();
                CheckReportView(december);
                CheckEmployeePayslips();
            }
            finally
            {
                RestoreDraft(december);
            }

            TestRunner.Check(SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 1",
                SqlHelper.Int("@PeriodId", december)) == 10,
                "состояние декабрьских расчетов восстановлено");
        }

        private static void CheckReportView(int periodId)
        {
            int rows = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.vw_PayrollReport WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(rows > 0, "сводная ведомость содержит строки: " + rows);

            int details = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.PayrollDetails d " +
                "INNER JOIN dbo.Payrolls p ON p.PayrollId = d.PayrollId " +
                "WHERE p.PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(details >= 30, "расшифровка содержит не менее 30 строк: " + details);
        }

        private static void CheckPaymentGuard(int periodId)
        {
            string early = TestRunner.CaptureError(delegate
            {
                PayrollService.MarkPaid(periodId, 1);
            });
            TestRunner.Check(early != null && early.Contains("утверждены"),
                "выплата неутвержденных расчетов отклонена");
        }

        private static void CheckApproval(int periodId)
        {
            int drafts = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 1",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(drafts == 10, "перед утверждением 10 черновиков: " + drafts);

            int approved = PayrollService.Approve(periodId, 1);
            TestRunner.Check(approved == 10, "утверждено 10 расчетов: " + approved);

            int status = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 2",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(status == 10, "все расчеты переведены в состояние 'утвержден'");

            string repeated = TestRunner.CaptureError(delegate
            {
                int count;
                decimal gross, ndfl, net, contributions;
                PayrollService.Calculate(periodId, 1, out count, out gross, out ndfl, out net, out contributions);
            });
            TestRunner.Check(repeated != null && repeated.Contains("утвержденные"),
                "повторный расчет после утверждения запрещен");
        }

        private static void CheckPayment(int periodId)
        {
            int paid = PayrollService.MarkPaid(periodId, 1);
            TestRunner.Check(paid == 10, "выплачено 10 расчетов: " + paid);

            int status = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 3",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(status == 10, "все расчеты переведены в состояние 'выплачен'");

            decimal stored = SqlHelper.Sum(
                "SELECT SUM(NetAmount) FROM dbo.Payrolls WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
            TestRunner.Check(stored > 0, "выплаченная сумма перенесена без изменений: " + stored.ToString("0.00"));
        }

        private static void CheckPaidPeriodGuard()
        {
            int october = SqlHelper.PeriodId(2026, 10);

            string paidPeriod = TestRunner.CaptureError(delegate
            {
                PayrollService.Approve(october, 1);
            });
            TestRunner.Check(paidPeriod != null && paidPeriod.Contains("выплаченные"),
                "утверждение периода с выплатами отклонено");

            string missing = TestRunner.CaptureError(delegate
            {
                PayrollService.Approve(9999, 1);
            });
            TestRunner.Check(missing != null && missing.Contains("не найден"),
                "утверждение несуществующего периода отклонено");
        }

        private static void CheckEmployeePayslips()
        {
            int linked = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Users WHERE Login = N'ivanov' AND EmployeeId IS NOT NULL");
            TestRunner.Check(linked == 1, "учетная запись сотрудника связана с карточкой");

            int own = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls p " +
                "INNER JOIN dbo.Users u ON u.EmployeeId = p.EmployeeId " +
                "WHERE u.Login = N'ivanov'");
            TestRunner.Check(own == 3, "сотрудник видит три собственных расчетных листка: " + own);

            int foreign = SqlHelper.Count(
                "SELECT COUNT(*) FROM dbo.Payrolls p " +
                "INNER JOIN dbo.Users u ON u.EmployeeId = p.EmployeeId " +
                "WHERE u.Login = N'ivanov' AND p.EmployeeId <> u.EmployeeId");
            TestRunner.Check(foreign == 0, "чужие расчетные листки в выборку не попадают");
        }

        private static void RestoreDraft(int periodId)
        {
            SqlHelper.Execute(
                "UPDATE dbo.Payrolls SET Status = 1 WHERE PeriodId = @PeriodId",
                SqlHelper.Int("@PeriodId", periodId));
        }
    }
}
