USE HRManagementDB;
GO

-- Количество сотрудников по статусам
SELECT
    статус,
    COUNT(*) AS [Количество]
FROM dbo.Сотрудники
GROUP BY статус
ORDER BY статус;
GO

-- Количество уже созданных трудовых договоров
SELECT
    COUNT(*) AS [Количество договоров]
FROM dbo.Трудовые_договоры;
GO

-- Структура таблицы договоров
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Длина],
    c.is_nullable AS [Допускает NULL],
    dc.definition AS [Значение по умолчанию]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
LEFT JOIN sys.default_constraints dc
    ON dc.object_id = c.default_object_id
WHERE t.name = N'Трудовые_договоры'
ORDER BY c.column_id;
GO

-- Ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Трудовые_договоры';
GO


USE HRManagementDB;
GO

-- 1. Проверяем ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Трудовые_договоры';
GO

-- 2. Проверяем количество договоров
SELECT
    COUNT(*) AS [Всего договоров]
FROM dbo.Трудовые_договоры;
GO


-- проверка на добавление сотрудников
SELECT
    COUNT(*) AS [Всего сотрудников]
FROM dbo.Сотрудники;
GO


-- сколько договоров осталось
USE HRManagementDB;
GO

SELECT COUNT(*) AS [Всего договоров]
FROM dbo.Трудовые_договоры;
GO


-- заполнение трудовых договоров
USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    ;WITH Numbers AS
    (
        SELECT 1 AS n
        UNION ALL
        SELECT n + 1
        FROM Numbers
        WHERE n < 180
    ),
    EmployeeBase AS
    (
        SELECT
            N.n,
            E.id_сотрудника,
            E.табельный_номер,
            E.дата_приёма,
            E.дата_увольнения,
            E.статус
        FROM Numbers N
        INNER JOIN dbo.Сотрудники E
            ON E.табельный_номер =
                N'HR' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), N.n), 4)
    ),
    Contracts AS
    (
        -- Основной договор каждого сотрудника
        SELECT
            E.id_сотрудника,
            E.табельный_номер + N'-01' AS НомерДоговора,
            CASE
                WHEN E.n <= 20
                    THEN DATEADD(DAY, 360, E.дата_приёма)
                ELSE DATEADD(DAY, -5, E.дата_приёма)
            END AS ДатаЗаключения,
            CASE
                WHEN E.n <= 20
                    THEN DATEADD(DAY, 365, E.дата_приёма)
                ELSE E.дата_приёма
            END AS ДатаНачала,
            CASE
                WHEN E.n >= 166 THEN E.дата_увольнения
                ELSE NULL
            END AS ДатаОкончания,
            CASE
                WHEN E.n >= 166 THEN N'Срочный'
                ELSE N'Бессрочный'
            END AS ТипДоговора,
            CASE
                WHEN E.n >= 166 THEN N'Расторгнут'
                ELSE N'Действует'
            END AS Статус,
            N'Первичный трудовой договор. Тестовые данные.' AS Основание
        FROM EmployeeBase E

        UNION ALL

        -- Дополнительные исторические договоры для первых 20 сотрудников
        SELECT
            E.id_сотрудника,
            E.табельный_номер + N'-00' AS НомерДоговора,
            DATEADD(DAY, -5, E.дата_приёма) AS ДатаЗаключения,
            E.дата_приёма AS ДатаНачала,
            DATEADD(DAY, 364, E.дата_приёма) AS ДатаОкончания,
            N'Срочный' AS ТипДоговора,
            N'Истёк' AS Статус,
            N'Исторический срочный трудовой договор. Тестовые данные.' AS Основание
        FROM EmployeeBase E
        WHERE E.n BETWEEN 1 AND 20
    )
    INSERT INTO dbo.Трудовые_договоры
    (
        id_сотрудника,
        номер_договора,
        дата_заключения,
        дата_начала,
        дата_окончания,
        тип_договора,
        основание_заключения,
        статус
    )
    SELECT
        C.id_сотрудника,
        C.НомерДоговора,
        C.ДатаЗаключения,
        C.ДатаНачала,
        C.ДатаОкончания,
        C.ТипДоговора,
        C.Основание,
        C.Статус
    FROM Contracts C
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Трудовые_договоры Existing
        WHERE Existing.номер_договора = C.НомерДоговора
    )
    OPTION (MAXRECURSION 0);

    COMMIT TRANSACTION;

    PRINT N'Заполнение трудовых договоров завершено.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении трудовых договоров.';
    THROW;
END CATCH;
GO


-- проверка результата выполнения скрипта
USE HRManagementDB;
GO

-- 1. Общее количество договоров
SELECT
    COUNT(*) AS [Всего договоров]
FROM dbo.Трудовые_договоры;
GO

-- 2. Распределение по статусам
SELECT
    статус,
    COUNT(*) AS [Количество]
FROM dbo.Трудовые_договоры
GROUP BY статус
ORDER BY статус;
GO

-- 3. Распределение по типам
SELECT
    тип_договора,
    COUNT(*) AS [Количество]
FROM dbo.Трудовые_договоры
GROUP BY тип_договора
ORDER BY тип_договора;
GO

-- 4. Проверка корректности дат
SELECT
    COUNT(*) AS [Ошибки дат]
FROM dbo.Трудовые_договоры
WHERE дата_начала < дата_заключения
   OR (дата_окончания IS NOT NULL
       AND дата_окончания < дата_начала);
GO