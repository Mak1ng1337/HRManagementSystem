USE HRManagementDB;
GO

-- 1. Структура таблицы обучения и аттестаций
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Длина],
    c.precision AS [Точность],
    c.scale AS [Масштаб],
    c.is_nullable AS [Допускает NULL],
    dc.definition AS [Значение по умолчанию]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
LEFT JOIN sys.default_constraints dc
    ON dc.object_id = c.object_id
WHERE t.name = N'Обучение_и_аттестации'
ORDER BY c.column_id;
GO

-- 2. Ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Обучение_и_аттестации';
GO

-- 3. Количество существующих записей
SELECT COUNT(*) AS [Всего записей]
FROM dbo.Обучение_и_аттестации;
GO

-- 4. Структура справочника видов обучения
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_обучения'
ORDER BY c.column_id;
GO

-- 5. Справочник видов обучения
SELECT *
FROM dbo.Виды_обучения;
GO


USE HRManagementDB;
GO

-- 1. Количество существующих записей
SELECT COUNT(*) AS [Всего записей]
FROM dbo.Обучение_и_аттестации;
GO

-- 2. Структура справочника видов обучения
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_обучения'
ORDER BY c.column_id;
GO

-- 3. Содержимое справочника
SELECT *
FROM dbo.Виды_обучения;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Обучение_и_аттестации)
    BEGIN
        RAISERROR(
            N'Таблица обучения уже содержит записи.',
            16, 1
        );
    END;

    IF (SELECT COUNT(*) FROM dbo.Сотрудники) <> 180
    BEGIN
        RAISERROR(N'Ожидалось 180 сотрудников.', 16, 1);
    END;

    IF (SELECT COUNT(*) FROM dbo.Виды_обучения) <> 10
    BEGIN
        RAISERROR(N'Ожидалось 10 видов обучения.', 16, 1);
    END;

    ;WITH Numbers AS
    (
        SELECT 1 AS n
        UNION ALL
        SELECT n + 1
        FROM Numbers
        WHERE n < 250
    ),
    EmployeeRanked AS
    (
        SELECT
            E.id_сотрудника,
            E.табельный_номер,
            E.дата_приёма,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS Номер
        FROM dbo.Сотрудники E
    ),
    TrainingData AS
    (
        SELECT
            N.n,
            E.id_сотрудника,
            E.табельный_номер,
            T.id_вида_обучения,
            T.наименование,
            T.периодичность_месяцев,
            DATEADD(
                DAY,
                10 + N.n % 20,
                E.дата_приёма
            ) AS дата_начала,
            1 + N.n % 3 AS Продолжительность
        FROM Numbers N
        INNER JOIN EmployeeRanked E
            ON E.Номер = ((N.n - 1) % 180) + 1
        INNER JOIN dbo.Виды_обучения T
            ON T.id_вида_обучения = ((N.n - 1) % 10) + 1
    ),
    FinalData AS
    (
        SELECT
            D.id_сотрудника,
            D.id_вида_обучения,
            D.наименование,
            D.дата_начала,
            DATEADD(
                DAY,
                D.Продолжительность,
                D.дата_начала
            ) AS дата_окончания,
            D.периодичность_месяцев,
            D.табельный_номер,
            D.n
        FROM TrainingData D
    )
    INSERT INTO dbo.Обучение_и_аттестации
    (
        id_сотрудника,
        id_вида_обучения,
        наименование_организации,
        дата_начала,
        дата_окончания,
        результат,
        номер_документа,
        дата_следующей_аттестации,
        комментарий
    )
    SELECT
        F.id_сотрудника,
        F.id_вида_обучения,
        N'Учебный центр металлургической организации',
        F.дата_начала,
        F.дата_окончания,
        N'Успешно пройдено',
        N'УЧ-' + RIGHT(
            N'0000' + CONVERT(NVARCHAR(4), F.n), 4
        ),
        CASE
            WHEN F.периодичность_месяцев IS NOT NULL
            THEN DATEADD(
                MONTH,
                F.периодичность_месяцев,
                F.дата_окончания
            )
            ELSE NULL
        END,
        N'Тестовая запись обучения и аттестации сотрудника.'
    FROM FinalData F
    OPTION (MAXRECURSION 0);

    IF @@ROWCOUNT <> 250
    BEGIN
        RAISERROR(
            N'Количество записей обучения отличается от 250.',
            16, 1
        );
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 250 записей обучения и аттестаций.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении обучения и аттестаций.';
    THROW;
END CATCH;
GO


USE HRManagementDB;
GO

-- 1. Общее количество записей
SELECT COUNT(*) AS [Всего записей]
FROM dbo.Обучение_и_аттестации;
GO

-- 2. Распределение по видам обучения
SELECT
    V.наименование AS [Вид обучения],
    COUNT(*) AS [Количество]
FROM dbo.Обучение_и_аттестации O
INNER JOIN dbo.Виды_обучения V
    ON V.id_вида_обучения = O.id_вида_обучения
GROUP BY V.наименование
ORDER BY V.наименование;
GO

-- 3. Проверка дат обучения
SELECT COUNT(*) AS [Ошибки дат обучения]
FROM dbo.Обучение_и_аттестации
WHERE дата_окончания < дата_начала;
GO

-- 4. Проверка следующей аттестации
SELECT COUNT(*) AS [Ошибки дат аттестации]
FROM dbo.Обучение_и_аттестации
WHERE дата_следующей_аттестации IS NOT NULL
  AND дата_следующей_аттестации < дата_окончания;
GO

-- 5. Проверка отсутствующих сотрудников
SELECT COUNT(*) AS [Записи без сотрудника]
FROM dbo.Обучение_и_аттестации O
LEFT JOIN dbo.Сотрудники E
    ON E.id_сотрудника = O.id_сотрудника
WHERE E.id_сотрудника IS NULL;
GO