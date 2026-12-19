
USE HRManagementDB;
GO

-- 1 Personnel events
CREATE TABLE dbo.[Кадровые_события]
(
    id_кадрового_события INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    id_вида_события INT NOT NULL,
    дата_события DATE NOT NULL,
    номер_приказа NVARCHAR(30) NULL,
    дата_приказа DATE NULL,
    основание NVARCHAR(200) NULL,
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Кадровые_события
        PRIMARY KEY (id_кадрового_события),

    CONSTRAINT FK_КадровыеСобытия_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT FK_КадровыеСобытия_Виды
        FOREIGN KEY (id_вида_события)
        REFERENCES dbo.[Виды_кадровых_событий](id_вида_события),

    CONSTRAINT CK_КадровыеСобытия_ДатаПриказа
        CHECK
        (
            дата_приказа IS NULL
            OR дата_приказа <= дата_события
        )
);
GO


-- 2 Types of vacations
CREATE TABLE dbo.[Виды_отпусков]
(
    id_вида_отпуска INT IDENTITY(1,1) NOT NULL,
    наименование NVARCHAR(100) NOT NULL,
    описание NVARCHAR(300) NULL,
    оплачиваемый BIT NOT NULL
        CONSTRAINT DF_ВидыОтпусков_Оплачиваемый DEFAULT (1),

    CONSTRAINT PK_Виды_отпусков
        PRIMARY KEY (id_вида_отпуска),

    CONSTRAINT UQ_ВидыОтпусков_Наименование
        UNIQUE (наименование)
);
GO


-- 3 Vacations
CREATE TABLE dbo.[Отпуска]
(
    id_отпуска INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    id_вида_отпуска INT NOT NULL,
    дата_начала DATE NOT NULL,
    дата_окончания DATE NOT NULL,
    количество_дней DECIMAL(5,1) NOT NULL,
    номер_приказа NVARCHAR(30) NULL,
    дата_приказа DATE NULL,
    статус NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Отпуска_Статус DEFAULT (N'Запланирован'),
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Отпуска
        PRIMARY KEY (id_отпуска),

    CONSTRAINT FK_Отпуска_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT FK_Отпуска_Виды
        FOREIGN KEY (id_вида_отпуска)
        REFERENCES dbo.[Виды_отпусков](id_вида_отпуска),

    CONSTRAINT CK_Отпуска_Даты
        CHECK (дата_окончания >= дата_начала),

    CONSTRAINT CK_Отпуска_КоличествоДней
        CHECK (количество_дней > 0),

    CONSTRAINT CK_Отпуска_Статус
        CHECK (статус IN
        (N'Запланирован', N'Согласован', N'Отклонён',
         N'Завершён', N'Отменён')),

    CONSTRAINT CK_Отпуска_ДатаПриказа
        CHECK
        (
            дата_приказа IS NULL
            OR дата_приказа <= дата_начала
        )
);
GO


-- 4 Types of training
CREATE TABLE dbo.[Виды_обучения]
(
    id_вида_обучения INT IDENTITY(1,1) NOT NULL,
    наименование NVARCHAR(150) NOT NULL,
    описание NVARCHAR(300) NULL,
    периодичность_месяцев SMALLINT NULL,

    CONSTRAINT PK_Виды_обучения
        PRIMARY KEY (id_вида_обучения),

    CONSTRAINT UQ_ВидыОбучения_Наименование
        UNIQUE (наименование),

    CONSTRAINT CK_ВидыОбучения_Периодичность
        CHECK
        (
            периодичность_месяцев IS NULL
            OR периодичность_месяцев > 0
        )
);
GO

--5 Training and certification
CREATE TABLE dbo.[Обучение_и_аттестации]
(
    id_обучения INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    id_вида_обучения INT NOT NULL,
    наименование_организации NVARCHAR(150) NULL,
    дата_начала DATE NOT NULL,
    дата_окончания DATE NOT NULL,
    результат NVARCHAR(100) NULL,
    номер_документа NVARCHAR(50) NULL,
    дата_следующей_аттестации DATE NULL,
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Обучение_и_аттестации
        PRIMARY KEY (id_обучения),

    CONSTRAINT FK_Обучение_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT FK_Обучение_Виды
        FOREIGN KEY (id_вида_обучения)
        REFERENCES dbo.[Виды_обучения](id_вида_обучения),

    CONSTRAINT CK_Обучение_Даты
        CHECK (дата_окончания >= дата_начала),

    CONSTRAINT CK_Обучение_СледующаяАттестация
        CHECK
        (
            дата_следующей_аттестации IS NULL
            OR дата_следующей_аттестации >= дата_окончания
        )
);
GO

-- 6 Medical examinations
CREATE TABLE dbo.[Медицинские_осмотры]
(
    id_медосмотра INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    вид_осмотра NVARCHAR(100) NOT NULL,
    дата_осмотра DATE NOT NULL,
    результат NVARCHAR(100) NOT NULL,
    медицинская_организация NVARCHAR(150) NULL,
    дата_следующего_осмотра DATE NULL,
    номер_заключения NVARCHAR(50) NULL,
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Медицинские_осмотры
        PRIMARY KEY (id_медосмотра),

    CONSTRAINT FK_Медосмотры_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT CK_Медосмотры_СледующаяДата
        CHECK
        (
            дата_следующего_осмотра IS NULL
            OR дата_следующего_осмотра >= дата_осмотра
        )
);
GO

-- 7 Types of tolerances
CREATE TABLE dbo.[Виды_допусков]
(
    id_вида_допуска INT IDENTITY(1,1) NOT NULL,
    наименование NVARCHAR(150) NOT NULL,
    описание NVARCHAR(300) NULL,
    период_действия_месяцев SMALLINT NULL,

    CONSTRAINT PK_Виды_допусков
        PRIMARY KEY (id_вида_допуска),

    CONSTRAINT UQ_ВидыДопусков_Наименование
        UNIQUE (наименование),

    CONSTRAINT CK_ВидыДопусков_Период
        CHECK
        (
            период_действия_месяцев IS NULL
            OR период_действия_месяцев > 0
        )
);
GO


-- 8 Work permits
CREATE TABLE dbo.[Допуски_к_работам]
(
    id_допуска INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    id_вида_допуска INT NOT NULL,
    дата_выдачи DATE NOT NULL,
    дата_окончания DATE NULL,
    номер_документа NVARCHAR(50) NULL,
    выдавшая_организация NVARCHAR(150) NULL,
    статус NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Допуски_Статус DEFAULT (N'Действует'),
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Допуски_к_работам
        PRIMARY KEY (id_допуска),

    CONSTRAINT FK_Допуски_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT FK_Допуски_Виды
        FOREIGN KEY (id_вида_допуска)
        REFERENCES dbo.[Виды_допусков](id_вида_допуска),

    CONSTRAINT CK_Допуски_Даты
        CHECK
        (
            дата_окончания IS NULL
            OR дата_окончания >= дата_выдачи
        ),

    CONSTRAINT CK_Допуски_Статус
        CHECK (статус IN
        (N'Действует', N'Истёк', N'Приостановлен', N'Аннулирован'))
);
GO


-- 9 Index
CREATE NONCLUSTERED INDEX IX_КадровыеСобытия_Сотрудник
ON dbo.[Кадровые_события](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_КадровыеСобытия_Дата
ON dbo.[Кадровые_события](дата_события);
GO

CREATE NONCLUSTERED INDEX IX_Отпуска_Сотрудник
ON dbo.[Отпуска](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_Отпуска_Даты
ON dbo.[Отпуска](дата_начала, дата_окончания);
GO

CREATE NONCLUSTERED INDEX IX_Обучение_Сотрудник
ON dbo.[Обучение_и_аттестации](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_Обучение_СледующаяАттестация
ON dbo.[Обучение_и_аттестации](дата_следующей_аттестации);
GO

CREATE NONCLUSTERED INDEX IX_Медосмотры_Сотрудник
ON dbo.[Медицинские_осмотры](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_Медосмотры_СледующаяДата
ON dbo.[Медицинские_осмотры](дата_следующего_осмотра);
GO

CREATE NONCLUSTERED INDEX IX_Допуски_Сотрудник
ON dbo.[Допуски_к_работам](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_Допуски_Сроки
ON dbo.[Допуски_к_работам](дата_окончания);
GO

PRINT N'Таблицы кадровых процессов и индексы успешно созданы.';
GO


-- Check all tables
USE HRManagementDB;
GO

SELECT
    TABLE_NAME AS [Название таблицы]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

SELECT
    COUNT(*) AS [Количество таблиц]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE';
GO


-- check all counts foreign key
SELECT COUNT(*) AS [Количество внешних ключей]
FROM sys.foreign_keys;
GO


-- nothing
USE HRManagementDB;
GO

SELECT
    TABLE_NAME AS [Название таблицы]
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO