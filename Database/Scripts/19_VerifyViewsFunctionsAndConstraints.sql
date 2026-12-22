USE HRManagementDB;
GO

-- 1. Проверяем наличие трёх представлений
SELECT
    name AS [Представление],
    create_date AS [Дата создания],
    modify_date AS [Дата изменения]
FROM sys.views
WHERE name IN
(
    N'vw_ТекущийКадровыйСостав',
    N'vw_УкомплектованностьШтата',
    N'vw_КадровыеСобытия'
)
ORDER BY name;
GO

-- 2. Проверяем текущий кадровый состав
SELECT TOP 10 *
FROM dbo.vw_ТекущийКадровыйСостав;
GO

-- 3. Проверяем укомплектованность штата
SELECT TOP 10 *
FROM dbo.vw_УкомплектованностьШтата;
GO

-- 4. Проверяем кадровые события
SELECT TOP 10 *
FROM dbo.vw_КадровыеСобытия
ORDER BY дата_события DESC;
GO


USE HRManagementDB;
GO

SELECT TOP 10 *
FROM dbo.vw_УкомплектованностьШтата
ORDER BY id_штатной_позиции;
GO

SELECT TOP 10 *
FROM dbo.vw_КадровыеСобытия
ORDER BY дата_события DESC;
GO


USE HRManagementDB;
GO

SELECT
    name AS [Функция],
    type_desc AS [Тип объекта],
    create_date AS [Дата создания]
FROM sys.objects
WHERE name IN
(
    N'fn_ПолучитьТекущуюСтавкуСотрудника',
    N'fn_КоличествоДнейОтпуска'
)
ORDER BY name;
GO


-- Ставка сотрудника HR0001 на 31.12.2025
SELECT
    dbo.fn_ПолучитьТекущуюСтавкуСотрудника
    (
        1,
        '2025-12-31'
    ) AS [Размер ставки];

-- Количество календарных дней отпуска
SELECT
    dbo.fn_КоличествоДнейОтпуска
    (
        '2025-01-01',
        '2025-01-10'
    ) AS [Количество дней];

-- Проверка некорректного периода
SELECT
    dbo.fn_КоличествоДнейОтпуска
    (
        '2025-01-10',
        '2025-01-01'
    ) AS [Некорректный период];
GO


-- проверка ограничения бд
USE HRManagementDB;
GO

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO


-- результаты ограничений
USE HRManagementDB;
GO

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO