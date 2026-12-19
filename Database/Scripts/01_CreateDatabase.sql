USE master;
GO

IF DB_ID(N'HRManagementDB') IS NULL
BEGIN
    CREATE DATABASE HRManagementDB;

    PRINT N'База данных HRManagementDB успешно создана.';
END
ELSE
BEGIN
    PRINT N'База данных HRManagementDB уже существует.';
END;
GO

USE HRManagementDB;
GO

SELECT
    DB_NAME() AS CurrentDatabase,
    @@VERSION AS SqlServerVersion;
GO


-- Database creation check
SELECT
    name,
    state_desc,
    recovery_model_desc
FROM sys.databases
WHERE name = N'HRManagementDB';