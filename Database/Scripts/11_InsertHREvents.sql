USE HRManagementDB;
GO

-- Структура справочника видов кадровых событий
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Длина],
    c.is_nullable AS [Допускает NULL]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Виды_кадровых_событий'
ORDER BY c.column_id;
GO

-- Содержимое справочника
SELECT *
FROM dbo.Виды_кадровых_событий;
GO


USE HRManagementDB;
GO

-- 1. Структура таблицы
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
WHERE t.name = N'Кадровые_события'
ORDER BY c.column_id;
GO

-- 2. Ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Кадровые_события';
GO

-- 3. Количество существующих событий
SELECT COUNT(*) AS [Всего кадровых событий]
FROM dbo.Кадровые_события;
GO

-- 4. Проверка структуры справочника
SELECT COUNT(*) AS [Количество видов событий]
FROM dbo.Виды_кадровых_событий;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Защита от повторного заполнения
    IF EXISTS (SELECT 1 FROM dbo.Кадровые_события)
    BEGIN
        RAISERROR(
            N'Таблица кадровых событий уже содержит записи.',
            16, 1
        );
    END;

    ;WITH EmployeeRanked AS
    (
        SELECT
            E.id_сотрудника,
            E.табельный_номер,
            E.дата_приёма,
            E.дата_увольнения,
            E.статус,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS Номер
        FROM dbo.Сотрудники E
    ),
    EventData AS
    (
        -- 180 событий приёма
        SELECT
            E.id_сотрудника,
            V.id_вида_события,
            E.дата_приёма AS дата_события,
            N'ПР-' + E.табельный_номер + N'-ПРИЕМ' AS номер_приказа,
            DATEADD(DAY, -1, E.дата_приёма) AS дата_приказа,
            N'Приём сотрудника на работу.' AS основание,
            N'Регистрация первичного приёма. Тестовые данные.'
                AS комментарий
        FROM EmployeeRanked E
        CROSS JOIN dbo.Виды_кадровых_событий V
        WHERE V.наименование = N'Прием на работу'

        UNION ALL

        -- 25 событий перевода
        SELECT
            E.id_сотрудника,
            V.id_вида_события,
            DATEADD(YEAR, 1, E.дата_приёма),
            N'ПР-' + E.табельный_номер + N'-ПЕРЕВОД',
            DATEADD(DAY, -1, DATEADD(YEAR, 1, E.дата_приёма)),
            N'Изменение должности или подразделения.',
            N'Исторический перевод сотрудника. Тестовые данные.'
        FROM EmployeeRanked E
        CROSS JOIN dbo.Виды_кадровых_событий V
        WHERE V.наименование = N'Перевод'
          AND E.Номер BETWEEN 1 AND 25

        UNION ALL

        -- 15 событий увольнения
        SELECT
            E.id_сотрудника,
            V.id_вида_события,
            E.дата_увольнения,
            N'ПР-' + E.табельный_номер + N'-УВОЛЬНЕНИЕ',
            DATEADD(DAY, -1, E.дата_увольнения),
            N'Прекращение трудовых отношений.',
            N'Регистрация увольнения сотрудника. Тестовые данные.'
        FROM EmployeeRanked E
        CROSS JOIN dbo.Виды_кадровых_событий V
        WHERE V.наименование = N'Увольнение'
          AND E.статус = N'Уволен'
          AND E.дата_увольнения IS NOT NULL
    )
    INSERT INTO dbo.Кадровые_события
    (
        id_сотрудника,
        id_вида_события,
        дата_события,
        номер_приказа,
        дата_приказа,
        основание,
        комментарий
    )
    SELECT
        id_сотрудника,
        id_вида_события,
        дата_события,
        номер_приказа,
        дата_приказа,
        основание,
        комментарий
    FROM EventData;

    IF @@ROWCOUNT <> 220
    BEGIN
        RAISERROR(
            N'Количество созданных кадровых событий не равно 220.',
            16, 1
        );
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 220 кадровых событий.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при создании кадровых событий.';
    THROW;
END CATCH;
GO


-- проверка результата
USE HRManagementDB;
GO

-- 1. Общее количество событий
SELECT COUNT(*) AS [Всего кадровых событий]
FROM dbo.Кадровые_события;
GO

-- 2. Распределение по видам событий
SELECT
    V.наименование AS [Вид события],
    COUNT(*) AS [Количество]
FROM dbo.Кадровые_события K
INNER JOIN dbo.Виды_кадровых_событий V
    ON V.id_вида_события = K.id_вида_события
GROUP BY V.наименование
ORDER BY V.наименование;
GO

-- 3. Проверка дат приказов
SELECT COUNT(*) AS [Ошибки дат приказов]
FROM dbo.Кадровые_события
WHERE дата_приказа > дата_события;
GO

-- 4. Проверка связей с сотрудниками
SELECT COUNT(*) AS [События без сотрудника]
FROM dbo.Кадровые_события K
LEFT JOIN dbo.Сотрудники E
    ON E.id_сотрудника = K.id_сотрудника
WHERE E.id_сотрудника IS NULL;
GO

-- 5. Проверка связей со справочником
SELECT COUNT(*) AS [События без вида]
FROM dbo.Кадровые_события K
LEFT JOIN dbo.Виды_кадровых_событий V
    ON V.id_вида_события = K.id_вида_события
WHERE V.id_вида_события IS NULL;
GO