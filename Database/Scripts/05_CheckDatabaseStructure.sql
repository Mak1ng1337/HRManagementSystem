-- Check Table
USE HRManagementDB;
GO

SELECT
    TABLE_NAME AS [Таблица]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

SELECT
    COUNT(*) AS [Всего таблиц]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
GO


-- Check Foreign Key
SELECT
    fk.name AS [Имя связи],
    OBJECT_NAME(fk.parent_object_id) AS [Исходная таблица],
    OBJECT_NAME(fk.referenced_object_id) AS [Связанная таблица]
FROM sys.foreign_keys AS fk
ORDER BY [Исходная таблица];
GO


-- Check Index
SELECT
    OBJECT_NAME(i.object_id) AS [Таблица],
    i.name AS [Индекс],
    i.type_desc AS [Тип индекса]
FROM sys.indexes AS i
WHERE i.is_primary_key = 0
  AND i.is_unique_constraint = 0
  AND i.name IS NOT NULL
ORDER BY [Таблица], [Индекс];
GO


-- Check Constraint
SELECT
    OBJECT_NAME(parent_object_id) AS [Таблица],
    name AS [Ограничение],
    type_desc AS [Тип]
FROM sys.objects
WHERE type IN ('C', 'F', 'UQ', 'PK')
ORDER BY [Таблица], [Тип];
GO