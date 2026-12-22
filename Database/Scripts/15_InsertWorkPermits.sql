USE HRManagementDB;
GO

-- 1. Структура справочника видов допусков
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Размер],
    c.is_nullable AS [Допускает NULL]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_допусков'
ORDER BY c.column_id;
GO

-- 2. Содержимое справочника
SELECT *
FROM dbo.Виды_допусков;
GO

-- 3. Структура таблицы допусков к работам
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Размер],
    c.is_nullable AS [Допускает NULL]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Допуски_к_работам'
ORDER BY c.column_id;
GO

-- 4. Ограничения CHECK
SELECT
    t.name AS [Таблица],
    cc.name AS [Ограничение],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name IN (N'Виды_допусков', N'Допуски_к_работам');
GO

-- 5. Количество существующих записей
SELECT COUNT(*) AS [Всего допусков]
FROM dbo.Допуски_к_работам;
GO


USE HRManagementDB;
GO

SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Размер],
    c.is_nullable AS [Допускает NULL]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Допуски_к_работам'
ORDER BY c.column_id;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Допуски_к_работам)
    BEGIN
        RAISERROR(N'Таблица допусков уже содержит записи.', 16, 1);
    END;

    IF (SELECT COUNT(*) FROM dbo.Сотрудники) <> 180
    BEGIN
        RAISERROR(N'Ожидалось 180 сотрудников.', 16, 1);
    END;

    IF (SELECT COUNT(*) FROM dbo.Виды_допусков) <> 8
    BEGIN
        RAISERROR(N'Ожидалось 8 видов допусков.', 16, 1);
    END;

    ;WITH Numbers AS
    (
        SELECT TOP (260)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects A
        CROSS JOIN sys.all_objects B
    ),
    EmployeeRanked AS
    (
        SELECT
            E.id_сотрудника,
            E.табельный_номер,
            E.дата_приёма,
            ISNULL(
                E.дата_увольнения,
                CONVERT(date, '20251231', 112)
            ) AS дата_окончания_работы,
            E.статус AS статус_сотрудника,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS Номер
        FROM dbo.Сотрудники E
    ),
    PermitData AS
    (
        SELECT
            N.n,
            E.id_сотрудника,
            E.табельный_номер,
            E.статус_сотрудника,
            T.id_вида_допуска,
            T.наименование,
            T.период_действия_месяцев,
            DATEADD(
                DAY,
                1 + (
                    N.n * 19 %
                    (
                        DATEDIFF(
                            DAY,
                            E.дата_приёма,
                            E.дата_окончания_работы
                        ) - 1
                    )
                ),
                E.дата_приёма
            ) AS дата_выдачи
        FROM Numbers N
        INNER JOIN EmployeeRanked E
            ON E.Номер = ((N.n - 1) % 180) + 1
        INNER JOIN dbo.Виды_допусков T
            ON T.id_вида_допуска = ((N.n - 1) % 8) + 1
    ),
    FinalData AS
    (
        SELECT
            P.*,
            CASE
                WHEN P.период_действия_месяцев IS NOT NULL
                THEN DATEADD(
                    MONTH,
                    P.период_действия_месяцев,
                    P.дата_выдачи
                )
                ELSE NULL
            END AS дата_окончания
        FROM PermitData P
    )
    INSERT INTO dbo.Допуски_к_работам
    (
        id_сотрудника,
        id_вида_допуска,
        дата_выдачи,
        дата_окончания,
        номер_документа,
        выдавшая_организация,
        статус,
        комментарий
    )
    SELECT
        F.id_сотрудника,
        F.id_вида_допуска,
        F.дата_выдачи,
        F.дата_окончания,

        N'ДОП-' + RIGHT(
            N'0000' + CONVERT(NVARCHAR(4), F.n), 4
        ),

        N'Учебный центр промышленной безопасности',

        CASE
            WHEN F.статус_сотрудника = N'Уволен'
                THEN N'Аннулирован'
            WHEN F.дата_окончания < CONVERT(date, '20251231', 112)
                THEN N'Истёк'
            WHEN F.n % 10 IN (0, 1)
                THEN N'Аннулирован'
            WHEN F.n % 10 IN (2, 3)
                THEN N'Приостановлен'
            ELSE N'Действует'
        END,

        N'Тестовая запись допуска к производственным работам.'
    FROM FinalData F;

    IF @@ROWCOUNT <> 260
    BEGIN
        RAISERROR(N'Количество созданных допусков отличается от 260.', 16, 1);
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 260 допусков к работам.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении допусков к работам.';
    THROW;
END CATCH;
GO

USE HRManagementDB;
GO

-- 1. Общее количество
SELECT COUNT(*) AS [Всего допусков]
FROM dbo.Допуски_к_работам;
GO

-- 2. Распределение по видам допусков
SELECT
    V.наименование AS [Вид допуска],
    COUNT(*) AS [Количество]
FROM dbo.Допуски_к_работам D
INNER JOIN dbo.Виды_допусков V
    ON V.id_вида_допуска = D.id_вида_допуска
GROUP BY V.наименование
ORDER BY V.наименование;
GO

-- 3. Распределение по статусам
SELECT
    статус AS [Статус],
    COUNT(*) AS [Количество]
FROM dbo.Допуски_к_работам
GROUP BY статус;
GO

-- 4. Проверка дат
SELECT COUNT(*) AS [Ошибки дат]
FROM dbo.Допуски_к_работам
WHERE дата_окончания IS NOT NULL
  AND дата_окончания < дата_выдачи;
GO

-- 5. Проверка сотрудников
SELECT COUNT(*) AS [Записи без сотрудника]
FROM dbo.Допуски_к_работам D
LEFT JOIN dbo.Сотрудники E
    ON E.id_сотрудника = D.id_сотрудника
WHERE E.id_сотрудника IS NULL;
GO

-- 6. Проверка видов допусков
SELECT COUNT(*) AS [Записи без вида допуска]
FROM dbo.Допуски_к_работам D
LEFT JOIN dbo.Виды_допусков V
    ON V.id_вида_допуска = D.id_вида_допуска
WHERE V.id_вида_допуска IS NULL;
GO