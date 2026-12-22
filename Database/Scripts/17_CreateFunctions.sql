USE HRManagementDB;
GO

-- текущая ставка сотрудника
IF OBJECT_ID(
    N'dbo.fn_ПолучитьТекущуюСтавкуСотрудника',
    N'FN'
) IS NOT NULL
    DROP FUNCTION dbo.fn_ПолучитьТекущуюСтавкуСотрудника;
GO

CREATE FUNCTION dbo.fn_ПолучитьТекущуюСтавкуСотрудника
(
    @id_сотрудника INT,
    @Дата DATE
)
RETURNS DECIMAL(4,2)
AS
BEGIN
    DECLARE @Ставка DECIMAL(4,2);

    SELECT TOP 1
        @Ставка = A.размер_ставки
    FROM dbo.Назначения_сотрудников A
    WHERE A.id_сотрудника = @id_сотрудника
      AND A.основное_назначение = 1
      AND A.дата_начала <= @Дата
      AND (
            A.дата_окончания IS NULL
            OR A.дата_окончания >= @Дата
          )
    ORDER BY A.дата_начала DESC;

    RETURN @Ставка;
END;
GO


-- кол-во колендарных дней
IF OBJECT_ID(
    N'dbo.fn_КоличествоДнейОтпуска',
    N'FN'
) IS NOT NULL
    DROP FUNCTION dbo.fn_КоличествоДнейОтпуска;
GO

CREATE FUNCTION dbo.fn_КоличествоДнейОтпуска
(
    @ДатаНачала DATE,
    @ДатаОкончания DATE
)
RETURNS INT
AS
BEGIN
    DECLARE @КоличествоДней INT;

    IF @ДатаНачала IS NULL OR @ДатаОкончания IS NULL
        RETURN NULL;

    IF @ДатаОкончания < @ДатаНачала
        RETURN NULL;

    SET @КоличествоДней =
        DATEDIFF(DAY, @ДатаНачала, @ДатаОкончания) + 1;

    RETURN @КоличествоДней;
END;
GO

PRINT N'Функции успешно созданы.';
GO


USE HRManagementDB;
GO

-- Проверка расчёта календарных дней
SELECT
    dbo.fn_КоличествоДнейОтпуска(
        '20251201',
        '20251214'
    ) AS [Количество дней];
GO

-- Проверка текущей ставки первого сотрудника
SELECT
    dbo.fn_ПолучитьТекущуюСтавкуСотрудника(
        1,
        '20251231'
    ) AS [Размер ставки];
GO


