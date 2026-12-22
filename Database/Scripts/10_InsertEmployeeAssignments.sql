USE HRManagementDB;
GO

-- Структура таблицы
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
WHERE t.name = N'Назначения_сотрудников'
ORDER BY c.column_id;
GO

-- Ограничения CHECK
SELECT
    cc.name AS [Имя ограничения],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Назначения_сотрудников';
GO

-- Текущее количество назначений
SELECT COUNT(*) AS [Всего назначений]
FROM dbo.Назначения_сотрудников;
GO


-- проверка данных
USE HRManagementDB;
GO

-- 1. Сколько назначений уже существует
SELECT
    COUNT(*) AS [Всего назначений]
FROM dbo.Назначения_сотрудников;
GO

-- 2. Штатные позиции и количество предусмотренных ставок
SELECT
    SP.id_штатной_позиции,
    D.наименование AS [Подразделение],
    J.наименование AS [Должность],
    G.наименование AS [График работы],
    SP.количество_ставок AS [Количество ставок],
    SP.дата_начала,
    SP.дата_окончания,
    SP.активна
FROM dbo.Штатные_позиции SP
INNER JOIN dbo.Подразделения D
    ON D.id_подразделения = SP.id_подразделения
INNER JOIN dbo.Должности J
    ON J.id_должности = SP.id_должности
INNER JOIN dbo.Графики_работы G
    ON G.id_графика = SP.id_графика
ORDER BY
    D.наименование,
    J.наименование;
GO

-- 3. Проверка распределения договоров по сотрудникам
SELECT
    COUNT(*) AS [Всего договоров],
    COUNT(DISTINCT id_сотрудника) AS [Сотрудников с договорами]
FROM dbo.Трудовые_договоры;
GO

-- 4. Сотрудники и их договоры
SELECT
    E.id_сотрудника,
    E.табельный_номер,
    E.статус AS [Статус сотрудника],
    E.дата_приёма,
    E.дата_увольнения,
    C.id_договора,
    C.номер_договора,
    C.дата_начала AS [Начало договора],
    C.дата_окончания AS [Окончание договора],
    C.статус AS [Статус договора]
FROM dbo.Сотрудники E
LEFT JOIN dbo.Трудовые_договоры C
    ON C.id_сотрудника = E.id_сотрудника
ORDER BY E.id_сотрудника, C.дата_начала;
GO


USE HRManagementDB;
GO

-- 1. Количество существующих назначений
SELECT COUNT(*) AS [Всего назначений]
FROM dbo.Назначения_сотрудников;
GO

-- 2. Список штатных позиций и ставок
SELECT
    SP.id_штатной_позиции,
    D.наименование AS [Подразделение],
    J.наименование AS [Должность],
    SP.количество_ставок AS [Количество ставок],
    SP.дата_начала,
    SP.дата_окончания,
    SP.активна
FROM dbo.Штатные_позиции SP
INNER JOIN dbo.Подразделения D
    ON D.id_подразделения = SP.id_подразделения
INNER JOIN dbo.Должности J
    ON J.id_должности = SP.id_должности
ORDER BY SP.id_штатной_позиции;
GO

-- 3. Сколько сотрудников имеют договоры
SELECT
    COUNT(DISTINCT id_сотрудника) AS [Сотрудников с договорами]
FROM dbo.Трудовые_договоры;
GO


USE HRManagementDB;
GO

-- Существующие назначения
SELECT COUNT(*) AS [Всего назначений]
FROM dbo.Назначения_сотрудников;
GO

-- Количество сотрудников, имеющих хотя бы один договор
SELECT COUNT(DISTINCT id_сотрудника) AS [Сотрудников с договорами]
FROM dbo.Трудовые_договоры;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @ДатаНачалаИстории DATE = '20250101';
    DECLARE @ДатаПеревода DATE = '20250701';
    DECLARE @ДатаОкончанияИстории DATE = '20250630';

    -- Проверяем исходные данные
    IF (SELECT COUNT(*) FROM dbo.Назначения_сотрудников) <> 0
    BEGIN
        RAISERROR(
            N'Таблица назначений уже содержит записи. Проверьте данные перед запуском.',
            16, 1
        );
    END;

    IF (SELECT COUNT(*)
        FROM dbo.Сотрудники
        WHERE статус <> N'Уволен') <> 165
    BEGIN
        RAISERROR(
            N'Ожидалось 165 сотрудников, не имеющих статуса Уволен.',
            16, 1
        );
    END;

    IF (SELECT SUM(количество_ставок)
    FROM dbo.Штатные_позиции
    WHERE активна = 1) < 165
    BEGIN
        RAISERROR(
            N'Недостаточно активных штатных ставок.',
            16, 1
        );
    END;

    ;WITH EmployeeRanked AS
    (
        SELECT
            E.id_сотрудника,
            E.табельный_номер,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS НомерСотрудника
        FROM dbo.Сотрудники E
        WHERE E.статус <> N'Уволен'
    ),
    ContractRanked AS
    (
        SELECT
            C.id_договора,
            C.id_сотрудника,
            ROW_NUMBER() OVER (
                PARTITION BY C.id_сотрудника
                ORDER BY C.дата_начала DESC, C.id_договора DESC
            ) AS НомерДоговора
        FROM dbo.Трудовые_договоры C
        WHERE C.статус = N'Действует'
          AND C.дата_начала <= @ДатаНачалаИстории
          AND (
                C.дата_окончания IS NULL
                OR C.дата_окончания >= @ДатаНачалаИстории
              )
    ),
    PositionRanges AS
    (
        SELECT
            SP.id_штатной_позиции,
            SUM(CAST(SP.количество_ставок AS INT)) OVER (
                ORDER BY SP.id_штатной_позиции
                ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
            ) AS КонечныйНомер,
            SUM(CAST(SP.количество_ставок AS INT)) OVER (
                ORDER BY SP.id_штатной_позиции
                ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW
            ) - CAST(SP.количество_ставок AS INT) + 1
                AS НачальныйНомер
        FROM dbo.Штатные_позиции SP
        WHERE SP.активна = 1
          AND SP.дата_начала <= @ДатаНачалаИстории
          AND (
                SP.дата_окончания IS NULL
                OR SP.дата_окончания >= @ДатаПеревода
              )
    ),
    CurrentAssignments AS
    (
        -- 165 текущих назначений
        SELECT
            E.id_сотрудника,
            P.id_штатной_позиции,
            C.id_договора,
            @ДатаПеревода AS дата_начала,
            CAST(NULL AS DATE) AS дата_окончания,
            CAST(1.00 AS DECIMAL(4,2)) AS размер_ставки,
            CAST(1 AS BIT) AS основное_назначение,
            N'ПР-' + E.табельный_номер + N'-2025' AS номер_приказа,
            N'Основное назначение сотрудника. Тестовые данные.'
                AS комментарий
        FROM EmployeeRanked E
        INNER JOIN ContractRanked C
            ON C.id_сотрудника = E.id_сотрудника
           AND C.НомерДоговора = 1
        INNER JOIN PositionRanges P
            ON E.НомерСотрудника BETWEEN
               P.НачальныйНомер AND P.КонечныйНомер
        WHERE E.НомерСотрудника <= 165
    ),
    HistoricalAssignments AS
    (
        -- 115 предыдущих назначений
        SELECT
            E.id_сотрудника,
            P.id_штатной_позиции,
            C.id_договора,
            @ДатаНачалаИстории AS дата_начала,
            @ДатаОкончанияИстории AS дата_окончания,
            CAST(1.00 AS DECIMAL(4,2)) AS размер_ставки,
            CAST(1 AS BIT) AS основное_назначение,
            N'ПР-' + E.табельный_номер + N'-ИСТ' AS номер_приказа,
            N'Историческое назначение перед кадровым переводом. Тестовые данные.'
                AS комментарий
        FROM EmployeeRanked E
        INNER JOIN ContractRanked C
            ON C.id_сотрудника = E.id_сотрудника
           AND C.НомерДоговора = 1
        INNER JOIN PositionRanges P
            ON (
                ((E.НомерСотрудника + 57) % 165) + 1
               ) BETWEEN P.НачальныйНомер AND P.КонечныйНомер
        WHERE E.НомерСотрудника <= 115
    ),
    AllAssignments AS
    (
        SELECT * FROM CurrentAssignments

        UNION ALL

        SELECT * FROM HistoricalAssignments
    )
    INSERT INTO dbo.Назначения_сотрудников
    (
        id_сотрудника,
        id_штатной_позиции,
        id_договора,
        дата_начала,
        дата_окончания,
        размер_ставки,
        основное_назначение,
        номер_приказа,
        комментарий
    )
    SELECT
        A.id_сотрудника,
        A.id_штатной_позиции,
        A.id_договора,
        A.дата_начала,
        A.дата_окончания,
        A.размер_ставки,
        A.основное_назначение,
        A.номер_приказа,
        A.комментарий
    FROM AllAssignments A;

    IF @@ROWCOUNT <> 280
    BEGIN
        RAISERROR(
            N'Количество добавленных назначений отличается от 280.',
            16, 1
        );
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 280 назначений сотрудников.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при создании назначений сотрудников.';
    THROW;
END CATCH;
GO
