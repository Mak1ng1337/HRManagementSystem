USE HRManagementDB;
GO

-- 1 division
CREATE TABLE dbo.[Подразделения]
(
    id_подразделения INT IDENTITY(1,1) NOT NULL,
    код_подразделения NVARCHAR(20) NOT NULL,
    наименование NVARCHAR(150) NOT NULL,
    тип_подразделения NVARCHAR(30) NOT NULL,
    id_родительского_подразделения INT NULL,
    активно BIT NOT NULL
        CONSTRAINT DF_Подразделения_Активно DEFAULT (1),

    CONSTRAINT PK_Подразделения
        PRIMARY KEY (id_подразделения),

    CONSTRAINT UQ_Подразделения_Код
        UNIQUE (код_подразделения),

    CONSTRAINT UQ_Подразделения_Наименование
        UNIQUE (наименование),

    CONSTRAINT FK_Подразделения_Родитель
        FOREIGN KEY (id_родительского_подразделения)
        REFERENCES dbo.[Подразделения](id_подразделения),

    CONSTRAINT CK_Подразделения_Тип
        CHECK (тип_подразделения IN
        (N'Цех', N'Участок', N'Отдел', N'Служба',
         N'Управление', N'Другое')),

    CONSTRAINT CK_Подразделения_Родитель
        CHECK
        (
            id_родительского_подразделения IS NULL
            OR id_родительского_подразделения <> id_подразделения
        )
);
GO

-- 2 Positions
CREATE TABLE dbo.[Должности]
(
    id_должности INT IDENTITY(1,1) NOT NULL,
    код_должности NVARCHAR(20) NOT NULL,
    наименование NVARCHAR(150) NOT NULL,
    категория_персонала NVARCHAR(30) NOT NULL,
    квалификационный_уровень NVARCHAR(50) NULL,
    активна BIT NOT NULL
        CONSTRAINT DF_Должности_Активна DEFAULT (1),

    CONSTRAINT PK_Должности
        PRIMARY KEY (id_должности),

    CONSTRAINT UQ_Должности_Код
        UNIQUE (код_должности),

    CONSTRAINT UQ_Должности_Наименование
        UNIQUE (наименование),

    CONSTRAINT CK_Должности_Категория
        CHECK (категория_персонала IN
        (N'Рабочие', N'Специалисты', N'Руководители', N'Служащие'))
);
GO

-- 3 Work schedules
CREATE TABLE dbo.[Графики_работы]
(
    id_графика INT IDENTITY(1,1) NOT NULL,
    наименование NVARCHAR(100) NOT NULL,
    тип_графика NVARCHAR(30) NOT NULL,
    сменность TINYINT NOT NULL,
    часов_в_неделю DECIMAL(4,1) NOT NULL,
    активен BIT NOT NULL
        CONSTRAINT DF_ГрафикиРаботы_Активен DEFAULT (1),

    CONSTRAINT PK_Графики_работы
        PRIMARY KEY (id_графика),

    CONSTRAINT UQ_ГрафикиРаботы_Наименование
        UNIQUE (наименование),

    CONSTRAINT CK_ГрафикиРаботы_Тип
        CHECK (тип_графика IN
        (N'Пятидневный', N'Сменный', N'Скользящий',
         N'Вахтовый', N'Другой')),

    CONSTRAINT CK_ГрафикиРаботы_Сменность
        CHECK (сменность BETWEEN 1 AND 4),

    CONSTRAINT CK_ГрафикиРаботы_Часы
        CHECK (часов_в_неделю > 0 AND часов_в_неделю <= 60)
);
GO

-- 4 Regular positions
CREATE TABLE dbo.[Штатные_позиции]
(
    id_штатной_позиции INT IDENTITY(1,1) NOT NULL,
    id_подразделения INT NOT NULL,
    id_должности INT NOT NULL,
    id_графика INT NOT NULL,
    количество_ставок DECIMAL(5,2) NOT NULL,
    разряд_категория NVARCHAR(50) NULL,
    дата_начала DATE NOT NULL,
    дата_окончания DATE NULL,
    активна BIT NOT NULL
        CONSTRAINT DF_ШтатныеПозиции_Активна DEFAULT (1),

    CONSTRAINT PK_Штатные_позиции
        PRIMARY KEY (id_штатной_позиции),

    CONSTRAINT FK_ШтатныеПозиции_Подразделения
        FOREIGN KEY (id_подразделения)
        REFERENCES dbo.[Подразделения](id_подразделения),

    CONSTRAINT FK_ШтатныеПозиции_Должности
        FOREIGN KEY (id_должности)
        REFERENCES dbo.[Должности](id_должности),

    CONSTRAINT FK_ШтатныеПозиции_Графики
        FOREIGN KEY (id_графика)
        REFERENCES dbo.[Графики_работы](id_графика),

    CONSTRAINT CK_ШтатныеПозиции_КоличествоСтавок
        CHECK (количество_ставок > 0),

    CONSTRAINT CK_ШтатныеПозиции_Даты
        CHECK
        (
            дата_окончания IS NULL
            OR дата_окончания >= дата_начала
        ),

    CONSTRAINT UQ_ШтатныеПозиции_Комбинация
        UNIQUE
        (
            id_подразделения,
            id_должности,
            id_графика,
            дата_начала
        )
);
GO

-- 5 Index
CREATE NONCLUSTERED INDEX IX_ШтатныеПозиции_Подразделение
ON dbo.[Штатные_позиции](id_подразделения);
GO

CREATE NONCLUSTERED INDEX IX_ШтатныеПозиции_Должность
ON dbo.[Штатные_позиции](id_должности);
GO

CREATE NONCLUSTERED INDEX IX_ШтатныеПозиции_График
ON dbo.[Штатные_позиции](id_графика);
GO

CREATE NONCLUSTERED INDEX IX_ШтатныеПозиции_Даты
ON dbo.[Штатные_позиции](дата_начала, дата_окончания);
GO

PRINT N'Организационные таблицы и индексы успешно созданы.';
GO


-- Check
USE HRManagementDB;
GO

SELECT
    TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- Check Foreign Key
SELECT
    fk.name AS ИмяСвязи,
    OBJECT_NAME(fk.parent_object_id) AS Таблица,
    OBJECT_NAME(fk.referenced_object_id) AS СвязаннаяТаблица
FROM sys.foreign_keys AS fk
ORDER BY Таблица;
GO