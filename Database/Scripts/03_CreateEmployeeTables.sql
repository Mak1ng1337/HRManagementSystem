
USE HRManagementDB;
GO

-- 1 Employees
CREATE TABLE dbo.[Сотрудники]
(
    id_сотрудника INT IDENTITY(1,1) NOT NULL,
    табельный_номер NVARCHAR(20) NOT NULL,
    фамилия NVARCHAR(50) NOT NULL,
    имя NVARCHAR(50) NOT NULL,
    отчество NVARCHAR(50) NULL,
    дата_рождения DATE NOT NULL,
    пол NVARCHAR(10) NOT NULL,
    телефон NVARCHAR(20) NULL,
    электронная_почта NVARCHAR(100) NULL,
    дата_приёма DATE NOT NULL,
    дата_увольнения DATE NULL,
    статус NVARCHAR(20) NOT NULL
        CONSTRAINT DF_Сотрудники_Статус DEFAULT (N'Работает'),

    CONSTRAINT PK_Сотрудники
        PRIMARY KEY (id_сотрудника),

    CONSTRAINT UQ_Сотрудники_ТабельныйНомер
        UNIQUE (табельный_номер),

    CONSTRAINT CK_Сотрудники_Пол
        CHECK (пол IN (N'Мужской', N'Женский')),

    CONSTRAINT CK_Сотрудники_Статус
        CHECK (статус IN
        (N'Работает', N'Уволен', N'В отпуске', N'Приостановлен')),

    CONSTRAINT CK_Сотрудники_Даты
        CHECK
        (
            дата_увольнения IS NULL
            OR дата_увольнения >= дата_приёма
        )
);
GO


-- 2 Employment contracts
CREATE TABLE dbo.[Трудовые_договоры]
(
    id_договора INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    номер_договора NVARCHAR(30) NOT NULL,
    дата_заключения DATE NOT NULL,
    дата_начала DATE NOT NULL,
    дата_окончания DATE NULL,
    тип_договора NVARCHAR(30) NOT NULL,
    основание_заключения NVARCHAR(200) NULL,
    статус NVARCHAR(20) NOT NULL
        CONSTRAINT DF_ТрудовыеДоговоры_Статус DEFAULT (N'Действует'),

    CONSTRAINT PK_Трудовые_договоры
        PRIMARY KEY (id_договора),

    CONSTRAINT FK_ТрудовыеДоговоры_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT UQ_ТрудовыеДоговоры_Номер
        UNIQUE (номер_договора),

    CONSTRAINT CK_ТрудовыеДоговоры_Тип
        CHECK (тип_договора IN
        (N'Бессрочный', N'Срочный')),

    CONSTRAINT CK_ТрудовыеДоговоры_Статус
        CHECK (статус IN
        (N'Действует', N'Расторгнут', N'Истёк')),

    CONSTRAINT CK_ТрудовыеДоговоры_Даты
        CHECK
        (
            дата_начала >= дата_заключения
            AND
            (
                дата_окончания IS NULL
                OR дата_окончания >= дата_начала
            )
        )
);
GO


-- 3 Employee appointments
CREATE TABLE dbo.[Назначения_сотрудников]
(
    id_назначения INT IDENTITY(1,1) NOT NULL,
    id_сотрудника INT NOT NULL,
    id_штатной_позиции INT NOT NULL,
    id_договора INT NOT NULL,
    дата_начала DATE NOT NULL,
    дата_окончания DATE NULL,
    размер_ставки DECIMAL(4,2) NOT NULL,
    основное_назначение BIT NOT NULL
        CONSTRAINT DF_Назначения_Основное DEFAULT (1),
    номер_приказа NVARCHAR(30) NULL,
    комментарий NVARCHAR(300) NULL,

    CONSTRAINT PK_Назначения_сотрудников
        PRIMARY KEY (id_назначения),

    CONSTRAINT FK_Назначения_Сотрудники
        FOREIGN KEY (id_сотрудника)
        REFERENCES dbo.[Сотрудники](id_сотрудника),

    CONSTRAINT FK_Назначения_ШтатныеПозиции
        FOREIGN KEY (id_штатной_позиции)
        REFERENCES dbo.[Штатные_позиции](id_штатной_позиции),

    CONSTRAINT FK_Назначения_Договоры
        FOREIGN KEY (id_договора)
        REFERENCES dbo.[Трудовые_договоры](id_договора),

    CONSTRAINT CK_Назначения_Ставка
        CHECK (размер_ставки > 0 AND размер_ставки <= 1),

    CONSTRAINT CK_Назначения_Даты
        CHECK
        (
            дата_окончания IS NULL
            OR дата_окончания >= дата_начала
        )
);
GO


-- 4 Types of personnel events
CREATE TABLE dbo.[Виды_кадровых_событий]
(
    id_вида_события INT IDENTITY(1,1) NOT NULL,
    наименование NVARCHAR(100) NOT NULL,
    описание NVARCHAR(300) NULL,

    CONSTRAINT PK_Виды_кадровых_событий
        PRIMARY KEY (id_вида_события),

    CONSTRAINT UQ_ВидыКадровыхСобытий_Наименование
        UNIQUE (наименование)
);
GO


-- 5 Index
CREATE NONCLUSTERED INDEX IX_Сотрудники_ФИО
ON dbo.[Сотрудники](фамилия, имя, отчество);
GO

CREATE NONCLUSTERED INDEX IX_ТрудовыеДоговоры_Сотрудник
ON dbo.[Трудовые_договоры](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_ТрудовыеДоговоры_Даты
ON dbo.[Трудовые_договоры](дата_начала, дата_окончания);
GO

CREATE NONCLUSTERED INDEX IX_Назначения_Сотрудник
ON dbo.[Назначения_сотрудников](id_сотрудника);
GO

CREATE NONCLUSTERED INDEX IX_Назначения_ШтатнаяПозиция
ON dbo.[Назначения_сотрудников](id_штатной_позиции);
GO

CREATE NONCLUSTERED INDEX IX_Назначения_Даты
ON dbo.[Назначения_сотрудников](дата_начала, дата_окончания);
GO

CREATE NONCLUSTERED INDEX IX_Назначения_Договор
ON dbo.[Назначения_сотрудников](id_договора);
GO

PRINT N'Таблицы кадрового учёта успешно созданы.';
GO
