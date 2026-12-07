-- ============================================================
-- Информационная система начисления зарплаты
-- Скрипт создания базы данных, структуры, данных и процедур
-- СУБД: Microsoft SQL Server
-- ============================================================

USE master;
GO

IF DB_ID(N'PayrollDB') IS NULL
BEGIN
    CREATE DATABASE PayrollDB;
END
GO

USE PayrollDB;
GO

-- Удаление объектов выполняется только в собственной базе
DROP VIEW IF EXISTS dbo.vw_PayrollReport;
GO
DROP PROCEDURE IF EXISTS dbo.sp_MarkPayrollPaid;
GO
DROP PROCEDURE IF EXISTS dbo.sp_ApprovePayroll;
GO
DROP PROCEDURE IF EXISTS dbo.sp_CalculatePayroll;
GO
DROP TABLE IF EXISTS dbo.PayrollDetails;
GO
DROP TABLE IF EXISTS dbo.Payrolls;
GO
DROP TABLE IF EXISTS dbo.Timesheets;
GO
DROP TABLE IF EXISTS dbo.PayPeriods;
GO
DROP TABLE IF EXISTS dbo.Users;
GO
DROP TABLE IF EXISTS dbo.Employees;
GO
DROP TABLE IF EXISTS dbo.Positions;
GO
DROP TABLE IF EXISTS dbo.Departments;
GO
DROP TABLE IF EXISTS dbo.Roles;
GO

-- ============================================================
-- Справочники
-- ============================================================

CREATE TABLE dbo.Roles
(
    RoleId int IDENTITY(1,1) NOT NULL,
    Code nvarchar(20) NOT NULL,
    Name nvarchar(50) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Roles_Code UNIQUE (Code),
    CONSTRAINT UQ_Roles_Name UNIQUE (Name)
);
GO

CREATE TABLE dbo.Departments
(
    DepartmentId int IDENTITY(1,1) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Description nvarchar(200) NULL,
    CONSTRAINT PK_Departments PRIMARY KEY (DepartmentId),
    CONSTRAINT UQ_Departments_Name UNIQUE (Name)
);
GO

CREATE TABLE dbo.Positions
(
    PositionId int IDENTITY(1,1) NOT NULL,
    Title nvarchar(100) NOT NULL,
    BaseSalary decimal(12,2) NOT NULL,
    CONSTRAINT PK_Positions PRIMARY KEY (PositionId),
    CONSTRAINT UQ_Positions_Title UNIQUE (Title),
    CONSTRAINT CK_Positions_BaseSalary CHECK (BaseSalary >= 0)
);
GO

CREATE TABLE dbo.Employees
(
    EmployeeId int IDENTITY(1,1) NOT NULL,
    LastName nvarchar(50) NOT NULL,
    FirstName nvarchar(50) NOT NULL,
    MiddleName nvarchar(50) NULL,
    DepartmentId int NOT NULL,
    PositionId int NOT NULL,
    Salary decimal(12,2) NOT NULL,
    HireDate date NOT NULL,
    DismissalDate date NULL,
    ChildrenCount int NOT NULL CONSTRAINT DF_Employees_ChildrenCount DEFAULT (0),
    BonusPercent decimal(5,2) NOT NULL CONSTRAINT DF_Employees_BonusPercent DEFAULT (0),
    Allowance decimal(12,2) NOT NULL CONSTRAINT DF_Employees_Allowance DEFAULT (0),
    IsActive bit NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),
    CONSTRAINT PK_Employees PRIMARY KEY (EmployeeId),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId)
        REFERENCES dbo.Departments (DepartmentId),
    CONSTRAINT FK_Employees_Positions FOREIGN KEY (PositionId)
        REFERENCES dbo.Positions (PositionId),
    CONSTRAINT CK_Employees_Salary CHECK (Salary >= 0),
    CONSTRAINT CK_Employees_ChildrenCount CHECK (ChildrenCount BETWEEN 0 AND 10),
    CONSTRAINT CK_Employees_BonusPercent CHECK (BonusPercent BETWEEN 0 AND 100),
    CONSTRAINT CK_Employees_Allowance CHECK (Allowance >= 0),
    CONSTRAINT CK_Employees_Dates CHECK (DismissalDate IS NULL OR DismissalDate >= HireDate)
);
GO

CREATE TABLE dbo.Users
(
    UserId int IDENTITY(1,1) NOT NULL,
    Login nvarchar(50) NOT NULL,
    PasswordHash nvarchar(200) NOT NULL,
    FullName nvarchar(150) NOT NULL,
    RoleId int NOT NULL,
    EmployeeId int NULL,
    IsBlocked bit NOT NULL CONSTRAINT DF_Users_IsBlocked DEFAULT (0),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId)
        REFERENCES dbo.Roles (RoleId),
    CONSTRAINT FK_Users_Employees FOREIGN KEY (EmployeeId)
        REFERENCES dbo.Employees (EmployeeId)
);
GO

CREATE UNIQUE INDEX UX_Users_EmployeeId
    ON dbo.Users (EmployeeId)
    WHERE EmployeeId IS NOT NULL;
GO

CREATE TABLE dbo.PayPeriods
(
    PeriodId int IDENTITY(1,1) NOT NULL,
    Year int NOT NULL,
    Month int NOT NULL,
    StartDate date NOT NULL,
    EndDate date NOT NULL,
    WorkDaysNorm int NOT NULL,
    IsClosed bit NOT NULL CONSTRAINT DF_PayPeriods_IsClosed DEFAULT (0),
    CreatedAt datetime2(0) NOT NULL CONSTRAINT DF_PayPeriods_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT PK_PayPeriods PRIMARY KEY (PeriodId),
    CONSTRAINT UQ_PayPeriods_YearMonth UNIQUE (Year, Month),
    CONSTRAINT CK_PayPeriods_Year CHECK (Year BETWEEN 2000 AND 2100),
    CONSTRAINT CK_PayPeriods_Month CHECK (Month BETWEEN 1 AND 12),
    CONSTRAINT CK_PayPeriods_WorkDaysNorm CHECK (WorkDaysNorm BETWEEN 1 AND 31),
    CONSTRAINT CK_PayPeriods_Dates CHECK (StartDate <= EndDate)
);
GO

CREATE TABLE dbo.Timesheets
(
    TimesheetId int IDENTITY(1,1) NOT NULL,
    PeriodId int NOT NULL,
    EmployeeId int NOT NULL,
    WorkedDays int NOT NULL,
    SickDays int NOT NULL CONSTRAINT DF_Timesheets_SickDays DEFAULT (0),
    VacationDays int NOT NULL CONSTRAINT DF_Timesheets_VacationDays DEFAULT (0),
    OtherDeduction decimal(12,2) NOT NULL CONSTRAINT DF_Timesheets_OtherDeduction DEFAULT (0),
    Note nvarchar(200) NULL,
    CONSTRAINT PK_Timesheets PRIMARY KEY (TimesheetId),
    CONSTRAINT UQ_Timesheets_PeriodEmployee UNIQUE (PeriodId, EmployeeId),
    CONSTRAINT FK_Timesheets_PayPeriods FOREIGN KEY (PeriodId)
        REFERENCES dbo.PayPeriods (PeriodId),
    CONSTRAINT FK_Timesheets_Employees FOREIGN KEY (EmployeeId)
        REFERENCES dbo.Employees (EmployeeId),
    CONSTRAINT CK_Timesheets_WorkedDays CHECK (WorkedDays BETWEEN 0 AND 31),
    CONSTRAINT CK_Timesheets_SickDays CHECK (SickDays BETWEEN 0 AND 31),
    CONSTRAINT CK_Timesheets_VacationDays CHECK (VacationDays BETWEEN 0 AND 31),
    CONSTRAINT CK_Timesheets_OtherDeduction CHECK (OtherDeduction >= 0),
    CONSTRAINT CK_Timesheets_TotalDays CHECK (WorkedDays + SickDays + VacationDays <= 31)
);
GO

CREATE TABLE dbo.Payrolls
(
    PayrollId int IDENTITY(1,1) NOT NULL,
    PeriodId int NOT NULL,
    EmployeeId int NOT NULL,
    SalaryAmount decimal(12,2) NOT NULL,
    BonusAmount decimal(12,2) NOT NULL,
    AllowanceAmount decimal(12,2) NOT NULL,
    GrossAmount decimal(12,2) NOT NULL,
    NdflAmount decimal(12,2) NOT NULL,
    OtherDeduction decimal(12,2) NOT NULL,
    NetAmount decimal(12,2) NOT NULL,
    ContributionsAmount decimal(12,2) NOT NULL,
    Status tinyint NOT NULL CONSTRAINT DF_Payrolls_Status DEFAULT (1),
    CalculatedAt datetime2(0) NOT NULL CONSTRAINT DF_Payrolls_CalculatedAt DEFAULT (SYSDATETIME()),
    CalculatedBy int NULL,
    CONSTRAINT PK_Payrolls PRIMARY KEY (PayrollId),
    CONSTRAINT UQ_Payrolls_PeriodEmployee UNIQUE (PeriodId, EmployeeId),
    CONSTRAINT FK_Payrolls_PayPeriods FOREIGN KEY (PeriodId)
        REFERENCES dbo.PayPeriods (PeriodId),
    CONSTRAINT FK_Payrolls_Employees FOREIGN KEY (EmployeeId)
        REFERENCES dbo.Employees (EmployeeId),
    CONSTRAINT FK_Payrolls_Users FOREIGN KEY (CalculatedBy)
        REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_Payrolls_Status CHECK (Status BETWEEN 1 AND 3),
    CONSTRAINT CK_Payrolls_Amounts CHECK
    (
        SalaryAmount >= 0 AND BonusAmount >= 0 AND AllowanceAmount >= 0
        AND GrossAmount >= 0 AND NdflAmount >= 0 AND OtherDeduction >= 0
        AND NetAmount >= 0 AND ContributionsAmount >= 0
    )
);
GO

CREATE INDEX IX_Payrolls_PeriodStatus ON dbo.Payrolls (PeriodId, Status);
GO

CREATE TABLE dbo.PayrollDetails
(
    DetailId int IDENTITY(1,1) NOT NULL,
    PayrollId int NOT NULL,
    DetailType nvarchar(20) NOT NULL,
    Name nvarchar(100) NOT NULL,
    Amount decimal(12,2) NOT NULL,
    CONSTRAINT PK_PayrollDetails PRIMARY KEY (DetailId),
    CONSTRAINT FK_PayrollDetails_Payrolls FOREIGN KEY (PayrollId)
        REFERENCES dbo.Payrolls (PayrollId) ON DELETE CASCADE,
    CONSTRAINT CK_PayrollDetails_Type CHECK (DetailType IN (N'Начисление', N'Удержание')),
    CONSTRAINT CK_PayrollDetails_Amount CHECK (Amount >= 0)
);
GO

-- ============================================================
-- Представление для отчетов
-- ============================================================

CREATE VIEW dbo.vw_PayrollReport
AS
SELECT
    p.PayrollId,
    p.PeriodId,
    p.EmployeeId,
    pp.Year,
    pp.Month,
    CAST(pp.Year AS nvarchar(4)) + N'-' + RIGHT(N'0' + CAST(pp.Month AS nvarchar(2)), 2) AS PeriodName,
    e.LastName + N' ' + e.FirstName + ISNULL(N' ' + e.MiddleName, N'') AS EmployeeName,
    d.Name AS DepartmentName,
    pos.Title AS PositionName,
    p.SalaryAmount,
    p.BonusAmount,
    p.AllowanceAmount,
    p.GrossAmount,
    p.NdflAmount,
    p.OtherDeduction,
    p.NetAmount,
    p.ContributionsAmount,
    p.Status,
    CASE p.Status
        WHEN 1 THEN N'Рассчитано'
        WHEN 2 THEN N'Утверждено'
        WHEN 3 THEN N'Выплачено'
        ELSE N'Неизвестно'
    END AS StatusName,
    p.CalculatedAt
FROM dbo.Payrolls p
INNER JOIN dbo.PayPeriods pp ON pp.PeriodId = p.PeriodId
INNER JOIN dbo.Employees e ON e.EmployeeId = p.EmployeeId
INNER JOIN dbo.Departments d ON d.DepartmentId = e.DepartmentId
INNER JOIN dbo.Positions pos ON pos.PositionId = e.PositionId;
GO

-- ============================================================
-- Хранимые процедуры
-- ============================================================

CREATE PROCEDURE dbo.sp_CalculatePayroll
    @PeriodId int,
    @UserId int,
    @EmployeeCount int OUTPUT,
    @TotalGross decimal(12,2) OUTPUT,
    @TotalNdfl decimal(12,2) OUTPUT,
    @TotalNet decimal(12,2) OUTPUT,
    @TotalContributions decimal(12,2) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @WorkDaysNorm int;
    DECLARE @IsClosed bit;
    DECLARE @StartDate date;

    SELECT
        @WorkDaysNorm = WorkDaysNorm,
        @IsClosed = IsClosed,
        @StartDate = StartDate
    FROM dbo.PayPeriods
    WHERE PeriodId = @PeriodId;

    IF @WorkDaysNorm IS NULL
        THROW 50001, N'Расчетный период не найден.', 1;

    IF @IsClosed = 1
        THROW 50002, N'Расчетный период закрыт. Повторный расчет запрещен.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status > 1)
        THROW 50003, N'В периоде есть утвержденные или выплаченные расчеты.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Timesheets WHERE PeriodId = @PeriodId)
        THROW 50004, N'В периоде нет данных табеля.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserId = @UserId)
        THROW 50005, N'Пользователь не найден.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;

        DELETE pd
        FROM dbo.PayrollDetails pd
        INNER JOIN dbo.Payrolls p ON p.PayrollId = pd.PayrollId
        WHERE p.PeriodId = @PeriodId AND p.Status = 1;

        DELETE FROM dbo.Payrolls
        WHERE PeriodId = @PeriodId AND Status = 1;

        DECLARE @Created TABLE (PayrollId int NOT NULL PRIMARY KEY);

        ;WITH Base AS
        (
            SELECT
                t.EmployeeId,
                ROUND(e.Salary * t.WorkedDays / @WorkDaysNorm, 2) AS SalaryAmount,
                e.Allowance,
                e.BonusPercent,
                e.ChildrenCount,
                t.OtherDeduction
            FROM dbo.Timesheets t
            INNER JOIN dbo.Employees e ON e.EmployeeId = t.EmployeeId
            WHERE t.PeriodId = @PeriodId
              AND e.IsActive = 1
              AND (e.DismissalDate IS NULL OR e.DismissalDate >= @StartDate)
        ),
        Calc AS
        (
            SELECT
                EmployeeId,
                SalaryAmount,
                ROUND(SalaryAmount * BonusPercent / 100.0, 2) AS BonusAmount,
                Allowance,
                ROUND(SalaryAmount + ROUND(SalaryAmount * BonusPercent / 100.0, 2) + Allowance, 2) AS GrossAmount,
                OtherDeduction,
                CASE
                    WHEN ChildrenCount >= 3 THEN 5800
                    WHEN ChildrenCount = 2 THEN 2800
                    WHEN ChildrenCount = 1 THEN 1400
                    ELSE 0
                END AS ChildDeduction
            FROM Base
        ),
        Final AS
        (
            SELECT
                EmployeeId,
                SalaryAmount,
                BonusAmount,
                Allowance,
                GrossAmount,
                ROUND(CASE WHEN GrossAmount > ChildDeduction
                    THEN (GrossAmount - ChildDeduction) * 0.13 ELSE 0 END, 2) AS NdflAmount,
                OtherDeduction,
                ROUND(GrossAmount
                    - ROUND(CASE WHEN GrossAmount > ChildDeduction
                        THEN (GrossAmount - ChildDeduction) * 0.13 ELSE 0 END, 2)
                    - OtherDeduction, 2) AS NetAmount,
                ROUND(GrossAmount * 0.302, 2) AS ContributionsAmount
            FROM Calc
        )
        INSERT INTO dbo.Payrolls
        (
            PeriodId, EmployeeId, SalaryAmount, BonusAmount, AllowanceAmount,
            GrossAmount, NdflAmount, OtherDeduction, NetAmount,
            ContributionsAmount, Status, CalculatedAt, CalculatedBy
        )
        OUTPUT INSERTED.PayrollId INTO @Created (PayrollId)
        SELECT
            @PeriodId, EmployeeId, SalaryAmount, BonusAmount, Allowance,
            GrossAmount, NdflAmount, OtherDeduction, NetAmount,
            ContributionsAmount, 1, SYSDATETIME(), @UserId
        FROM Final;

        INSERT INTO dbo.PayrollDetails (PayrollId, DetailType, Name, Amount)
        SELECT c.PayrollId, N'Начисление', N'Оклад', p.SalaryAmount
        FROM @Created c INNER JOIN dbo.Payrolls p ON p.PayrollId = c.PayrollId
        WHERE p.SalaryAmount > 0
        UNION ALL
        SELECT c.PayrollId, N'Начисление', N'Премия', p.BonusAmount
        FROM @Created c INNER JOIN dbo.Payrolls p ON p.PayrollId = c.PayrollId
        WHERE p.BonusAmount > 0
        UNION ALL
        SELECT c.PayrollId, N'Начисление', N'Надбавка', p.AllowanceAmount
        FROM @Created c INNER JOIN dbo.Payrolls p ON p.PayrollId = c.PayrollId
        WHERE p.AllowanceAmount > 0
        UNION ALL
        SELECT c.PayrollId, N'Удержание', N'НДФЛ', p.NdflAmount
        FROM @Created c INNER JOIN dbo.Payrolls p ON p.PayrollId = c.PayrollId
        WHERE p.NdflAmount > 0
        UNION ALL
        SELECT c.PayrollId, N'Удержание', N'Прочие удержания', p.OtherDeduction
        FROM @Created c INNER JOIN dbo.Payrolls p ON p.PayrollId = c.PayrollId
        WHERE p.OtherDeduction > 0;

        SELECT
            @EmployeeCount = COUNT(*),
            @TotalGross = ISNULL(SUM(GrossAmount), 0),
            @TotalNdfl = ISNULL(SUM(NdflAmount), 0),
            @TotalNet = ISNULL(SUM(NetAmount), 0),
            @TotalContributions = ISNULL(SUM(ContributionsAmount), 0)
        FROM dbo.Payrolls
        WHERE PeriodId = @PeriodId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

CREATE PROCEDURE dbo.sp_ApprovePayroll
    @PeriodId int,
    @UserId int,
    @Updated int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.PayPeriods WHERE PeriodId = @PeriodId)
        THROW 50011, N'Расчетный период не найден.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 3)
        THROW 50012, N'В периоде есть выплаченные расчеты.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Payrolls WHERE PeriodId = @PeriodId)
        THROW 50013, N'В периоде нет расчетов.', 1;

    UPDATE dbo.Payrolls
    SET Status = 2
    WHERE PeriodId = @PeriodId AND Status = 1;

    SET @Updated = @@ROWCOUNT;
END
GO

CREATE PROCEDURE dbo.sp_MarkPayrollPaid
    @PeriodId int,
    @UserId int,
    @Updated int OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Payrolls WHERE PeriodId = @PeriodId)
        THROW 50021, N'В периоде нет расчетов.', 1;

    IF EXISTS (SELECT 1 FROM dbo.Payrolls WHERE PeriodId = @PeriodId AND Status = 1)
        THROW 50022, N'Не все расчеты утверждены.', 1;

    UPDATE dbo.Payrolls
    SET Status = 3
    WHERE PeriodId = @PeriodId AND Status = 2;

    SET @Updated = @@ROWCOUNT;
END
GO

-- ============================================================
-- Начальные данные
-- ============================================================

INSERT INTO dbo.Roles (Code, Name) VALUES
(N'ADMIN', N'Администратор'),
(N'ACCOUNTANT', N'Бухгалтер'),
(N'EMPLOYEE', N'Сотрудник');
GO

INSERT INTO dbo.Departments (Name, Description) VALUES
(N'Администрация', N'Руководство и общие вопросы'),
(N'Бухгалтерия', N'Расчет заработной платы и учет'),
(N'Отдел разработки', N'Разработка программного обеспечения'),
(N'Отдел продаж', N'Работа с клиентами и продажи'),
(N'Отдел кадров', N'Кадровый учет');
GO

INSERT INTO dbo.Positions (Title, BaseSalary) VALUES
(N'Директор', 120000.00),
(N'Главный бухгалтер', 90000.00),
(N'Бухгалтер', 65000.00),
(N'Программист', 85000.00),
(N'Менеджер по продажам', 60000.00),
(N'Специалист по кадрам', 55000.00);
GO

INSERT INTO dbo.Employees
(
    LastName, FirstName, MiddleName, DepartmentId, PositionId, Salary,
    HireDate, DismissalDate, ChildrenCount, BonusPercent, Allowance, IsActive
)
VALUES
(N'Смирнов', N'Алексей', N'Викторович', 1, 1, 120000.00, '2018-03-12', NULL, 2, 15.00, 10000.00, 1),
(N'Кузнецова', N'Ольга', N'Павловна', 2, 2, 90000.00, '2019-07-01', NULL, 1, 10.00, 5000.00, 1),
(N'Петрова', N'Анна', N'Сергеевна', 2, 3, 65000.00, '2021-02-15', NULL, 3, 5.00, 0.00, 1),
(N'Иванов', N'Дмитрий', N'Николаевич', 3, 4, 85000.00, '2020-09-01', NULL, 0, 20.00, 0.00, 1),
(N'Соколова', N'Мария', N'Андреевна', 3, 4, 80000.00, '2022-04-11', NULL, 1, 15.00, 0.00, 1),
(N'Волков', N'Сергей', N'Игоревич', 4, 5, 60000.00, '2021-11-22', NULL, 2, 25.00, 3000.00, 1),
(N'Морозова', N'Елена', N'Викторовна', 4, 5, 58000.00, '2023-01-16', NULL, 0, 20.00, 0.00, 1),
(N'Кузьмин', N'Павел', N'Олегович', 3, 4, 78000.00, '2023-08-07', NULL, 1, 10.00, 0.00, 1),
(N'Никитина', N'Дарья', N'Максимовна', 5, 6, 55000.00, '2022-06-20', NULL, 1, 5.00, 0.00, 1),
(N'Орлов', N'Виктор', N'Степанович', 4, 5, 56000.00, '2024-02-05', '2026-09-30', 0, 10.00, 0.00, 0),
(N'Лебедева', N'Ксения', N'Ильинична', 3, 4, 75000.00, '2025-03-17', NULL, 0, 5.00, 0.00, 1);
GO

-- Пароли: admin123, buh123, user123
INSERT INTO dbo.Users (Login, PasswordHash, FullName, RoleId, EmployeeId, IsBlocked) VALUES
(N'admin', N'600000:puMA4p3/jks/Ms4RaPUjGA==:tqpKFaFePGkdxYF8cidd/bk7nxeQRc6Rn6kA8v/3+eI=', N'Смирнов Алексей Викторович', 1, 1, 0),
(N'buh', N'600000:TvJqPS3zI0lwvRq+5A3Z9Q==:tsnHa5QTlL6z3LwN+IJIc02K8fyTJ91PEKCPpMUFW6s=', N'Кузнецова Ольга Павловна', 2, 2, 0),
(N'ivanov', N'600000:FPDWZdVdcN8o/3DfZvJPvA==:d2iU4BlfkF/nLUY33/LPlriz9Cr6pkVqXL+z4AwJm8I=', N'Иванов Дмитрий Николаевич', 3, 4, 0);
GO

INSERT INTO dbo.PayPeriods (Year, Month, StartDate, EndDate, WorkDaysNorm, IsClosed) VALUES
(2026, 10, '2026-10-01', '2026-10-31', 22, 0),
(2026, 11, '2026-11-01', '2026-11-30', 20, 0),
(2026, 12, '2026-12-01', '2026-12-31', 23, 0);
GO

-- Табель по всем действующим сотрудникам
INSERT INTO dbo.Timesheets (PeriodId, EmployeeId, WorkedDays, SickDays, VacationDays, OtherDeduction, Note)
SELECT p.PeriodId, e.EmployeeId, p.WorkDaysNorm, 0, 0, 0, N'Табель заполнен по норме'
FROM dbo.PayPeriods p
CROSS JOIN dbo.Employees e
WHERE e.IsActive = 1;
GO

-- Октябрь 2026
UPDATE dbo.Timesheets SET WorkedDays = 20, SickDays = 2, Note = N'Больничный 2 дня'
WHERE PeriodId = 1 AND EmployeeId = 2;

UPDATE dbo.Timesheets SET WorkedDays = 21, VacationDays = 1, Note = N'Отпуск 1 день'
WHERE PeriodId = 1 AND EmployeeId = 9;

UPDATE dbo.Timesheets SET OtherDeduction = 5000.00, Note = N'Алименты'
WHERE PeriodId = 1 AND EmployeeId = 3;

UPDATE dbo.Timesheets SET OtherDeduction = 2000.00, Note = N'Удержание по исполнительному листу'
WHERE PeriodId = 1 AND EmployeeId = 6;
GO

-- Ноябрь 2026
UPDATE dbo.Timesheets SET WorkedDays = 18, SickDays = 2, Note = N'Больничный 2 дня'
WHERE PeriodId = 2 AND EmployeeId = 2;

UPDATE dbo.Timesheets SET WorkedDays = 19, VacationDays = 1, Note = N'Отпуск 1 день'
WHERE PeriodId = 2 AND EmployeeId = 5;

UPDATE dbo.Timesheets SET WorkedDays = 17, VacationDays = 3, Note = N'Отпуск 3 дня'
WHERE PeriodId = 2 AND EmployeeId = 9;

UPDATE dbo.Timesheets SET OtherDeduction = 5000.00, Note = N'Алименты'
WHERE PeriodId = 2 AND EmployeeId = 3;

UPDATE dbo.Timesheets SET OtherDeduction = 1500.00, Note = N'Удержание по исполнительному листу'
WHERE PeriodId = 2 AND EmployeeId = 7;
GO

-- Декабрь 2026
UPDATE dbo.Timesheets SET WorkedDays = 21, SickDays = 2, Note = N'Больничный 2 дня'
WHERE PeriodId = 3 AND EmployeeId = 2;

UPDATE dbo.Timesheets SET WorkedDays = 22, VacationDays = 1, Note = N'Отпуск 1 день'
WHERE PeriodId = 3 AND EmployeeId = 5;

UPDATE dbo.Timesheets SET WorkedDays = 20, SickDays = 3, Note = N'Больничный 3 дня'
WHERE PeriodId = 3 AND EmployeeId = 8;

UPDATE dbo.Timesheets SET OtherDeduction = 5000.00, Note = N'Алименты'
WHERE PeriodId = 3 AND EmployeeId = 3;

UPDATE dbo.Timesheets SET OtherDeduction = 2000.00, Note = N'Удержание по исполнительному листу'
WHERE PeriodId = 3 AND EmployeeId = 6;

UPDATE dbo.Timesheets SET OtherDeduction = 1500.00, Note = N'Удержание по исполнительному листу'
WHERE PeriodId = 3 AND EmployeeId = 7;
GO

-- ============================================================
-- Расчет октябрьской и ноябрьской ведомости
-- ============================================================

DECLARE @cnt int;
DECLARE @gross decimal(12,2);
DECLARE @ndfl decimal(12,2);
DECLARE @net decimal(12,2);
DECLARE @contrib decimal(12,2);

EXEC dbo.sp_CalculatePayroll
    @PeriodId = 1, @UserId = 2,
    @EmployeeCount = @cnt OUTPUT, @TotalGross = @gross OUTPUT,
    @TotalNdfl = @ndfl OUTPUT, @TotalNet = @net OUTPUT,
    @TotalContributions = @contrib OUTPUT;

EXEC dbo.sp_ApprovePayroll @PeriodId = 1, @UserId = 1, @Updated = @cnt OUTPUT;
EXEC dbo.sp_MarkPayrollPaid @PeriodId = 1, @UserId = 1, @Updated = @cnt OUTPUT;

UPDATE dbo.PayPeriods SET IsClosed = 1 WHERE PeriodId = 1;

EXEC dbo.sp_CalculatePayroll
    @PeriodId = 2, @UserId = 2,
    @EmployeeCount = @cnt OUTPUT, @TotalGross = @gross OUTPUT,
    @TotalNdfl = @ndfl OUTPUT, @TotalNet = @net OUTPUT,
    @TotalContributions = @contrib OUTPUT;

EXEC dbo.sp_ApprovePayroll @PeriodId = 2, @UserId = 1, @Updated = @cnt OUTPUT;

UPDATE dbo.PayPeriods SET IsClosed = 1 WHERE PeriodId = 2;
GO

-- ============================================================
-- Проверка результата
-- ============================================================

SELECT N'Сотрудники' AS Показатель, COUNT(*) AS Значение FROM dbo.Employees
UNION ALL
SELECT N'Пользователи', COUNT(*) FROM dbo.Users
UNION ALL
SELECT N'Периоды', COUNT(*) FROM dbo.PayPeriods
UNION ALL
SELECT N'Строки табеля', COUNT(*) FROM dbo.Timesheets
UNION ALL
SELECT N'Расчетные листки', COUNT(*) FROM dbo.Payrolls
UNION ALL
SELECT N'Строки расчетов', COUNT(*) FROM dbo.PayrollDetails;
GO

SELECT * FROM dbo.vw_PayrollReport ORDER BY PeriodId, EmployeeName;
GO
