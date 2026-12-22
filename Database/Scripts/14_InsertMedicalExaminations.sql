USE HRManagementDB;
GO

-- 1. Структура таблицы медицинских осмотров
SELECT
    c.column_id AS [№],
    c.name AS [Столбец],
    TYPE_NAME(c.user_type_id) AS [Тип данных],
    c.max_length AS [Размер],
    c.is_nullable AS [Допускает NULL]
FROM sys.columns c
INNER JOIN sys.tables t
    ON t.object_id = c.object_id
WHERE t.name = N'Медицинские_осмотры'
ORDER BY c.column_id;
GO

-- 2. Ограничения CHECK
SELECT
    cc.name AS [Ограничение],
    cc.definition AS [Условие]
FROM sys.check_constraints cc
INNER JOIN sys.tables t
    ON t.object_id = cc.parent_object_id
WHERE t.name = N'Медицинские_осмотры';
GO

-- 3. Количество записей
SELECT COUNT(*) AS [Всего записей]
FROM dbo.Медицинские_осмотры;
GO


USE HRManagementDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Медицинские_осмотры)
    BEGIN
        RAISERROR(N'Таблица медицинских осмотров уже содержит записи.', 16, 1);
    END;

    IF (SELECT COUNT(*) FROM dbo.Сотрудники) <> 180
    BEGIN
        RAISERROR(N'Ожидалось 180 сотрудников.', 16, 1);
    END;

    ;WITH Numbers AS
    (
        SELECT TOP (220)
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
            ISNULL(E.дата_увольнения, CONVERT(date, '20251231', 112))
                AS дата_окончания_работы,
            ROW_NUMBER() OVER (
                ORDER BY E.id_сотрудника
            ) AS Номер
        FROM dbo.Сотрудники E
    ),
    ExaminationData AS
    (
        SELECT
            N.n,
            E.id_сотрудника,
            E.табельный_номер,
            DATEADD(
                DAY,
                1 + (N.n * 17 %
                    (DATEDIFF(
                        DAY,
                        E.дата_приёма,
                        E.дата_окончания_работы
                    ) - 1)),
                E.дата_приёма
            ) AS дата_осмотра
        FROM Numbers N
        INNER JOIN EmployeeRanked E
            ON E.Номер = ((N.n - 1) % 180) + 1
    )
    INSERT INTO dbo.Медицинские_осмотры
    (
        id_сотрудника,
        вид_осмотра,
        дата_осмотра,
        результат,
        медицинская_организация,
        дата_следующего_осмотра,
        номер_заключения,
        комментарий
    )
    SELECT
        D.id_сотрудника,

        CASE
            WHEN D.n % 10 IN (0, 1, 2, 3, 4, 5)
                THEN N'Периодический'
            WHEN D.n % 10 IN (6, 7, 8)
                THEN N'Предварительный'
            ELSE N'Внеочередной'
        END,

        D.дата_осмотра,

        CASE
            WHEN D.n % 10 IN (0, 1, 2, 3, 4, 5, 6, 7)
                THEN N'Годен'
            WHEN D.n % 10 IN (8, 9)
                THEN N'Годен с ограничениями'
        END,

        CASE D.n % 5
            WHEN 0 THEN N'Медицинский центр «Здоровье»'
            WHEN 1 THEN N'Профмедосмотр'
            WHEN 2 THEN N'Городская клиническая больница'
            WHEN 3 THEN N'Медицинский центр металлургической организации'
            ELSE N'Центр профессиональной медицины'
        END,

        DATEADD(
            MONTH,
            CASE
                WHEN D.n % 3 = 0 THEN 6
                ELSE 12
            END,
            D.дата_осмотра
        ),

        N'МО-' + RIGHT(
            N'0000' + CONVERT(NVARCHAR(4), D.n), 4
        ),

        N'Тестовая запись медицинского осмотра.'
    FROM ExaminationData D;

    IF @@ROWCOUNT <> 220
    BEGIN
        RAISERROR(N'Количество записей медицинских осмотров отличается от 220.', 16, 1);
    END;

    COMMIT TRANSACTION;

    PRINT N'Успешно создано 220 медицинских осмотров.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении медицинских осмотров.';
    THROW;
END CATCH;
GO


USE HRManagementDB;
GO

-- 1. Общее количество записей
SELECT COUNT(*) AS [Всего медосмотров]
FROM dbo.Медицинские_осмотры;
GO

-- 2. Распределение по видам осмотра
SELECT
    вид_осмотра AS [Вид осмотра],
    COUNT(*) AS [Количество]
FROM dbo.Медицинские_осмотры
GROUP BY вид_осмотра;
GO

-- 3. Распределение по результатам
SELECT
    результат AS [Результат],
    COUNT(*) AS [Количество]
FROM dbo.Медицинские_осмотры
GROUP BY результат;
GO

-- 4. Проверка дат
SELECT COUNT(*) AS [Ошибки дат]
FROM dbo.Медицинские_осмотры
WHERE дата_следующего_осмотра < дата_осмотра;
GO

-- 5. Проверка сотрудников
SELECT COUNT(*) AS [Записи без сотрудника]
FROM dbo.Медицинские_осмотры M
LEFT JOIN dbo.Сотрудники E
    ON E.id_сотрудника = M.id_сотрудника
WHERE E.id_сотрудника IS NULL;
GO