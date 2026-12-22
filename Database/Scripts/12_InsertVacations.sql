USE HRManagementDB;
GO

-- 1. Структура таблицы отпусков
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
    ON dc.object_id = c.default_object_id
WHERE t.name = N'Отпуска'
ORDER BY c.column_id;
GO

-- 2. Ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Отпуска';
GO

-- 3. Количество существующих отпусков
SELECT COUNT(*) AS [Всего отпусков]
FROM dbo.Отпуска;
GO

-- 4. Структура справочника видов отпусков
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_отпусков'
ORDER BY c.column_id;
GO

-- 5. Содержимое справочника
SELECT *
FROM dbo.Виды_отпусков;
GO


USE HRManagementDB;
GO

-- 1. Количество существующих отпусков
SELECT COUNT(*) AS [Всего отпусков]
FROM dbo.Отпуска;
GO

-- 2. Структура справочника
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_отпусков'
ORDER BY c.column_id;
GO

-- 3. Все виды отпусков
SELECT *
FROM dbo.Виды_отпусков;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Проверка исходных данных
    IF EXISTS (SELECT 1 FROM dbo.Отпуска)
    BEGIN
        RAISERROR(
            N'Таблица отпусков уже содержит записи.',
            16, 1
        );
    END;

    IF (SELECT COUNT(*) FROM dbo.Сотрудники) <> 180
    BEGIN
        RAISERROR(
            N'Ожидалось 180 сотрудников.',
            16, 1
        );
    END;

    ;WITH Numbers AS
    (
        SELECT 1 AS n

        UNION ALL

        SELECT n + 1
        FROM Numbers
        WHERE n < 260
    ),
    EmployeeRanked AS
    (
        SELECT
            E.id_сотрудника,
            E.табельный_номер,
            E.дата_приёма,
            E.дата_увольнения,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS НомерСотрудника
        FROM dbo.Сотрудники E
    ),
    VacationData AS
    (
        SELECT
            N.n,
            E.id_сотрудника,
            E.дата_приёма,
            E.дата_увольнения,
            N'ОТП-' + RIGHT(
                N'0000' + CONVERT(NVARCHAR(4), N.n), 4
            ) AS номер_приказа,

            CASE N.n % 5
                WHEN 1 THEN N'Ежегодный основной отпуск'
                WHEN 2 THEN N'Ежегодный дополнительный отпуск'
                WHEN 3 THEN N'Учебный отпуск'
                WHEN 4 THEN N'Отпуск без сохранения заработной платы'
                WHEN 0 THEN N'Отпуск по беременности и родам'
            END AS ВидОтпуска,

            DATEADD(
                DAY,
                1 + (
                    N.n * 13 %
                    (
                        DATEDIFF(
                            DAY,
                            E.дата_приёма,
                            ISNULL(E.дата_увольнения, '20251231')
                        ) - 35
                    )
                ),
                E.дата_приёма
            ) AS дата_начала,

            5 + N.n % 24 AS Продолжительность

        FROM Numbers N
        INNER JOIN EmployeeRanked E
            ON E.НомерСотрудника =
                ((N.n - 1) % 180) + 1
    ),
    FinalData AS
    (
        SELECT
            V.id_сотрудника,
            T.id_вида_отпуска,
            V.дата_начала,
            DATEADD(
                DAY,
                V.Продолжительность - 1,
                V.дата_начала
            ) AS дата_окончания,
            CAST(
                V.Продолжительность AS DECIMAL(5,1)
            ) AS количество_дней,
            V.номер_приказа,
            DATEADD(DAY, -3, V.дата_начала) AS дата_приказа,
            N'Завершён' AS статус,
            N'Тестовая запись отпуска сотрудника.'
                AS комментарий
        FROM VacationData V
        INNER JOIN dbo.Виды_отпусков T
            ON T.наименование = V.ВидОтпуска
    )
    INSERT INTO dbo.Отпуска
    (
        id_сотрудника,
        id_вида_отпуска,
        дата_начала,
        дата_окончания,
        количество_дней,
        номер_приказа,
        дата_приказа,
        статус,
        комментарий
    )
    SELECT
        id_сотрудника,
        id_вида_отпуска,
        дата_начала,
        дата_окончания,
        количество_дней,
        номер_приказа,
        дата_приказа,
        статус,
        комментарий
    FROM FinalData
    OPTION (MAXRECURSION 0);

    IF @@ROWCOUNT <> 260
    BEGIN
        RAISERROR(
            N'Количество созданных отпусков отличается от 260.',
            16, 1
        );
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 260 записей об отпусках.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении отпусков.';
    THROW;
END CATCH;
GO


USE HRManagementDB;
GO

-- 1. Общее количество отпусков
SELECT
    COUNT(*) AS [Всего отпусков]
FROM dbo.Отпуска;
GO

-- 2. Распределение по видам отпусков
SELECT
    V.наименование AS [Вид отпуска],
    COUNT(*) AS [Количество]
FROM dbo.Отпуска O
INNER JOIN dbo.Виды_отпусков V
    ON V.id_вида_отпуска = O.id_вида_отпуска
GROUP BY V.наименование
ORDER BY V.наименование;
GO

-- 3. Распределение по статусам
SELECT
    статус,
    COUNT(*) AS [Количество]
FROM dbo.Отпуска
GROUP BY статус;
GO

-- 4. Проверка дат
SELECT
    COUNT(*) AS [Ошибки дат]
FROM dbo.Отпуска
WHERE дата_окончания < дата_начала
   OR дата_приказа > дата_начала;
GO

-- 5. Проверка количества дней
SELECT
    COUNT(*) AS [Ошибки количества дней]
FROM dbo.Отпуска
WHERE количество_дней <= 0
   OR количество_дней <>
      DATEDIFF(DAY, дата_начала, дата_окончания) + 1;
GO

-- 6. Проверка связей с сотрудниками
SELECT
    COUNT(*) AS [Отпуска без сотрудника]
FROM dbo.Отпуска O
LEFT JOIN dbo.Сотрудники E
    ON E.id_сотрудника = O.id_сотрудника
WHERE E.id_сотрудника IS NULL;
GO