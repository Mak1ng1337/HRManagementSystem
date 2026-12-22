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
    Names AS
    (
        SELECT *
        FROM (VALUES
            (N'Мужской', 1, N'Александр', N'Александрович'),
            (N'Мужской', 2, N'Дмитрий', N'Дмитриевич'),
            (N'Мужской', 3, N'Сергей', N'Сергеевич'),
            (N'Мужской', 4, N'Андрей', N'Андреевич'),
            (N'Мужской', 5, N'Алексей', N'Алексеевич'),
            (N'Мужской', 6, N'Михаил', N'Михайлович'),
            (N'Мужской', 7, N'Иван', N'Иванович'),
            (N'Мужской', 8, N'Николай', N'Николаевич'),
            (N'Мужской', 9, N'Павел', N'Павлович'),
            (N'Мужской', 10, N'Владимир', N'Владимирович'),

            (N'Женский', 1, N'Елена', N'Александровна'),
            (N'Женский', 2, N'Ольга', N'Дмитриевна'),
            (N'Женский', 3, N'Наталья', N'Сергеевна'),
            (N'Женский', 4, N'Анна', N'Андреевна'),
            (N'Женский', 5, N'Мария', N'Алексеевна'),
            (N'Женский', 6, N'Ирина', N'Михайловна'),
            (N'Женский', 7, N'Татьяна', N'Ивановна'),
            (N'Женский', 8, N'Светлана', N'Николаевна'),
            (N'Женский', 9, N'Екатерина', N'Павловна'),
            (N'Женский', 10, N'Юлия', N'Владимировна')
        ) AS V(Пол, Номер, Имя, Отчество)
    ),
    Surnames AS
    (
        SELECT *
        FROM (VALUES
            (N'Мужской', 1, N'Иванов'),
            (N'Мужской', 2, N'Петров'),
            (N'Мужской', 3, N'Сидоров'),
            (N'Мужской', 4, N'Смирнов'),
            (N'Мужской', 5, N'Кузнецов'),
            (N'Мужской', 6, N'Попов'),
            (N'Мужской', 7, N'Васильев'),
            (N'Мужской', 8, N'Соколов'),
            (N'Мужской', 9, N'Михайлов'),

            (N'Женский', 1, N'Иванова'),
            (N'Женский', 2, N'Петрова'),
            (N'Женский', 3, N'Сидорова'),
            (N'Женский', 4, N'Смирнова'),
            (N'Женский', 5, N'Кузнецова'),
            (N'Женский', 6, N'Попова'),
            (N'Женский', 7, N'Васильева'),
            (N'Женский', 8, N'Соколова'),
            (N'Женский', 9, N'Михайлова')
        ) AS V(Пол, Номер, Фамилия)
    ),
    EmployeeData AS
    (
        SELECT
            N.n,
            CASE
                WHEN N.n % 2 = 1 THEN N'Мужской'
                ELSE N'Женский'
            END AS Пол,
            S.Фамилия,
            NM.Имя,
            NM.Отчество,
            DATEADD(
                YEAR,
                -(22 + N.n % 30),
                D.HireDate
            ) AS ДатаРождения,
            D.HireDate AS ДатаПриёма,
            CASE
                WHEN N.n BETWEEN 151 AND 160 THEN N'В отпуске'
                WHEN N.n BETWEEN 161 AND 165 THEN N'Приостановлен'
                WHEN N.n BETWEEN 166 AND 180 THEN N'Уволен'
                ELSE N'Работает'
            END AS Статус,
            CASE
                WHEN N.n BETWEEN 166 AND 180
                    THEN DATEADD(DAY, 60 + N.n % 700, D.HireDate)
                ELSE NULL
            END AS ДатаУвольнения
        FROM Numbers N
        CROSS APPLY
        (
            SELECT
                CASE
                    WHEN N.n % 2 = 1 THEN N'Мужской'
                    ELSE N'Женский'
                END AS Пол,
                (N.n + 1) / 2 AS НомерВГруппе
        ) G
        INNER JOIN Names NM
            ON NM.Пол = G.Пол
           AND NM.Номер = ((G.НомерВГруппе - 1) % 10) + 1
        INNER JOIN Surnames S
            ON S.Пол = G.Пол
           AND S.Номер = ((G.НомерВГруппе - 1) / 10) + 1
        CROSS APPLY
        (
            SELECT DATEADD(
                DAY,
                N.n % 25,
                DATEFROMPARTS(
                    2012 + N.n % 12,
                    1 + N.n % 12,
                    1
                )
            ) AS HireDate
        ) D
    )
    INSERT INTO dbo.Сотрудники
    (
        табельный_номер,
        фамилия,
        имя,
        отчество,
        дата_рождения,
        пол,
        телефон,
        электронная_почта,
        дата_приёма,
        дата_увольнения,
        статус
    )
    SELECT
        N'HR' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), E.n), 4),
        E.Фамилия,
        E.Имя,
        E.Отчество,
        E.ДатаРождения,
        E.Пол,
        N'+7-900-000-' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), E.n), 4),
        N'employee' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), E.n), 4)
            + N'@hr-demo.local',
        E.ДатаПриёма,
        E.ДатаУвольнения,
        E.Статус
    FROM EmployeeData E
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Сотрудники Existing
        WHERE Existing.табельный_номер =
            N'HR' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), E.n), 4)
    )
    OPTION (MAXRECURSION 0);

    COMMIT TRANSACTION;

    PRINT N'Заполнение таблицы сотрудников завершено.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT N'Ошибка при заполнении таблицы сотрудников.';
    THROW;
END CATCH;
GO


USE HRManagementDB;
GO

-- Общее количество сотрудников
SELECT COUNT(*) AS [Всего сотрудников]
FROM dbo.Сотрудники;
GO

-- Распределение по статусам
SELECT
    статус,
    COUNT(*) AS [Количество]
FROM dbo.Сотрудники
GROUP BY статус
ORDER BY статус;
GO

-- Проверка корректности дат
SELECT COUNT(*) AS [Ошибки дат]
FROM dbo.Сотрудники
WHERE дата_увольнения IS NOT NULL
  AND дата_увольнения < дата_приёма;
GO

-- Проверка уникальности табельных номеров
SELECT
    табельный_номер,
    COUNT(*) AS [Количество]
FROM dbo.Сотрудники
GROUP BY табельный_номер
HAVING COUNT(*) > 1;
GO