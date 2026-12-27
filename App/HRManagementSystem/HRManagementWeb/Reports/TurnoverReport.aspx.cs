
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Configuration;
using System.Web.UI;

namespace HRManagementWeb.Reports
{
    public partial class TurnoverReport : Page
    {
        private string ConnectionString
        {
            get
            {
                return ConfigurationManager
                    .ConnectionStrings["HRManagementDB"]
                    .ConnectionString;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtStartDate.Text = new DateTime(
                    DateTime.Today.Year, 1, 1).ToString("yyyy-MM-dd");

                txtEndDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                LoadDepartments();
                LoadReport();
            }
        }

        protected void btnBuildReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadDepartments()
        {
            const string sql = @"
                SELECT id_подразделения, наименование
                FROM dbo.Подразделения
                WHERE активно = 1
                ORDER BY наименование;";

            using (SqlConnection connection =
                   new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();

                ddlDepartment.DataSource = command.ExecuteReader();
                ddlDepartment.DataTextField = "наименование";
                ddlDepartment.DataValueField = "id_подразделения";
                ddlDepartment.DataBind();
            }

            ddlDepartment.Items.Insert(
                0, new System.Web.UI.WebControls.ListItem(
                    "Все подразделения", "0"));
        }

        private void LoadReport()
        {
            DateTime startDate;
            DateTime endDate;

            if (!DateTime.TryParseExact(
                    txtStartDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out startDate))
            {
                ShowError("Укажите корректную дату начала периода.");
                return;
            }

            if (!DateTime.TryParseExact(
                    txtEndDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out endDate))
            {
                ShowError("Укажите корректную дату окончания периода.");
                return;
            }

            if (startDate > endDate)
            {
                ShowError("Дата начала не может быть позже даты окончания.");
                return;
            }

            string grouping = ddlGrouping.SelectedValue;
            string view = ddlView.SelectedValue;

            grouping = grouping == "Quarter"
                ? "Квартал"
                : "Месяц";

            view = view == "Department"
                ? "Подразделение"
                : "Организация";

            int departmentId = 0;

            if (!int.TryParse(ddlDepartment.SelectedValue, out departmentId))
                departmentId = 0;

            try
            {
                DataTable data = GetTurnoverData(
                    startDate,
                    endDate,
                    grouping,
                    view,
                    departmentId);

                BindReport(data);
            }
            catch (Exception ex)
            {
                ShowError("Не удалось сформировать отчёт: " + ex.Message);
            }
        }

        private DataTable GetTurnoverData(
            DateTime startDate,
            DateTime endDate,
            string grouping,
            string view,
            int departmentId)
        {
            const string sql = @"
;WITH Периоды AS
(
    SELECT
        CASE
            WHEN @Группировка = N'Квартал'
                THEN DATEADD(QUARTER, DATEDIFF(QUARTER, 0, @ДатаНачала), 0)
            ELSE DATEADD(MONTH, DATEDIFF(MONTH, 0, @ДатаНачала), 0)
        END AS НачалоПериода

    UNION ALL

    SELECT
        CASE
            WHEN @Группировка = N'Квартал'
                THEN DATEADD(QUARTER, 1, НачалоПериода)
            ELSE DATEADD(MONTH, 1, НачалоПериода)
        END
    FROM Периоды
    WHERE
        CASE
            WHEN @Группировка = N'Квартал'
                THEN DATEADD(QUARTER, 1, НачалоПериода)
            ELSE DATEADD(MONTH, 1, НачалоПериода)
        END <= @ДатаОкончания
),
ПериодыОтчета AS
(
    SELECT
        НачалоПериода,
        CASE
            WHEN DATEADD(DAY, -1,
                CASE
                    WHEN @Группировка = N'Квартал'
                        THEN DATEADD(QUARTER, 1, НачалоПериода)
                    ELSE DATEADD(MONTH, 1, НачалоПериода)
                END
            ) > @ДатаОкончания
                THEN @ДатаОкончания
            ELSE DATEADD(DAY, -1,
                CASE
                    WHEN @Группировка = N'Квартал'
                        THEN DATEADD(QUARTER, 1, НачалоПериода)
                    ELSE DATEADD(MONTH, 1, НачалоПериода)
                END
            )
        END AS КонецПериода,
        CASE
            WHEN НачалоПериода < @ДатаНачала
                THEN @ДатаНачала
            ELSE НачалоПериода
        END AS ФактическоеНачало
    FROM Периоды
),
ПодразделенияОтчета AS
(
    SELECT
        CAST(NULL AS INT) AS id_подразделения,
        N'Вся организация' AS Подразделение
    WHERE @Разрез = N'Организация'

    UNION ALL

    SELECT
        D.id_подразделения,
        D.наименование
    FROM dbo.Подразделения D
    WHERE @Разрез = N'Подразделение'
      AND (@Подразделение = 0
           OR D.id_подразделения = @Подразделение)
)
SELECT
    P.НачалоПериода AS [Период],
    P.КонецПериода AS [Конец периода],
    D.Подразделение AS [Подразделение],

    /* Принятые сотрудники */
    (
        SELECT COUNT(DISTINCT E.id_сотрудника)
        FROM dbo.Кадровые_события K
        INNER JOIN dbo.Виды_кадровых_событий V
            ON V.id_вида_события = K.id_вида_события
        INNER JOIN dbo.Сотрудники E
            ON E.id_сотрудника = K.id_сотрудника
        OUTER APPLY
        (
            SELECT TOP 1
                SP.id_подразделения
            FROM dbo.Назначения_сотрудников A
            INNER JOIN dbo.Штатные_позиции SP
                ON SP.id_штатной_позиции = A.id_штатной_позиции
            WHERE A.id_сотрудника = E.id_сотрудника
              AND A.основное_назначение = 1
            ORDER BY
                CASE
                    WHEN A.дата_начала <= K.дата_события
                     AND (A.дата_окончания IS NULL
                          OR A.дата_окончания >= K.дата_события)
                    THEN 0 ELSE 1
                END,
                CASE
                    WHEN K.дата_события < A.дата_начала
                        THEN DATEDIFF(DAY, K.дата_события, A.дата_начала)
                    WHEN A.дата_окончания IS NOT NULL
                     AND K.дата_события > A.дата_окончания
                        THEN DATEDIFF(DAY, A.дата_окончания, K.дата_события)
                    ELSE 0
                END,
                A.дата_начала DESC
        ) Назначение
        WHERE V.наименование = N'Прием на работу'
          AND K.дата_события >= P.ФактическоеНачало
          AND K.дата_события <= P.КонецПериода
          AND (
                @Разрез = N'Организация'
                OR Назначение.id_подразделения = D.id_подразделения
              )
    ) AS [Принято],

    /* Уволенные сотрудники */
    (
        SELECT COUNT(DISTINCT E.id_сотрудника)
        FROM dbo.Кадровые_события K
        INNER JOIN dbo.Виды_кадровых_событий V
            ON V.id_вида_события = K.id_вида_события
        INNER JOIN dbo.Сотрудники E
            ON E.id_сотрудника = K.id_сотрудника
        OUTER APPLY
        (
            SELECT TOP 1
                SP.id_подразделения
            FROM dbo.Назначения_сотрудников A
            INNER JOIN dbo.Штатные_позиции SP
                ON SP.id_штатной_позиции = A.id_штатной_позиции
            WHERE A.id_сотрудника = E.id_сотрудника
              AND A.основное_назначение = 1
            ORDER BY
                CASE
                    WHEN A.дата_начала <= K.дата_события
                     AND (A.дата_окончания IS NULL
                          OR A.дата_окончания >= K.дата_события)
                    THEN 0 ELSE 1
                END,
                CASE
                    WHEN K.дата_события < A.дата_начала
                        THEN DATEDIFF(DAY, K.дата_события, A.дата_начала)
                    WHEN A.дата_окончания IS NOT NULL
                     AND K.дата_события > A.дата_окончания
                        THEN DATEDIFF(DAY, A.дата_окончания, K.дата_события)
                    ELSE 0
                END,
                A.дата_начала DESC
        ) Назначение
        WHERE V.наименование = N'Увольнение'
          AND K.дата_события >= P.ФактическоеНачало
          AND K.дата_события <= P.КонецПериода
          AND (
                @Разрез = N'Организация'
                OR Назначение.id_подразделения = D.id_подразделения
              )
    ) AS [Уволено],

    /* Численность на начало периода */
    (
        SELECT COUNT(DISTINCT E.id_сотрудника)
        FROM dbo.Сотрудники E
        OUTER APPLY
        (
            SELECT TOP 1
                SP.id_подразделения
            FROM dbo.Назначения_сотрудников A
            INNER JOIN dbo.Штатные_позиции SP
                ON SP.id_штатной_позиции = A.id_штатной_позиции
            WHERE A.id_сотрудника = E.id_сотрудника
              AND A.основное_назначение = 1
            ORDER BY
                CASE
                    WHEN A.дата_начала < P.ФактическоеНачало
                     AND (A.дата_окончания IS NULL
                          OR A.дата_окончания >= DATEADD(DAY, -1, P.ФактическоеНачало))
                    THEN 0 ELSE 1
                END,
                CASE
                    WHEN DATEADD(DAY, -1, P.ФактическоеНачало) < A.дата_начала
                        THEN DATEDIFF(DAY,
                            DATEADD(DAY, -1, P.ФактическоеНачало), A.дата_начала)
                    WHEN A.дата_окончания IS NOT NULL
                     AND DATEADD(DAY, -1, P.ФактическоеНачало) > A.дата_окончания
                        THEN DATEDIFF(DAY,
                            A.дата_окончания, DATEADD(DAY, -1, P.ФактическоеНачало))
                    ELSE 0
                END,
                A.дата_начала DESC
        ) Назначение
        WHERE E.дата_приёма < P.ФактическоеНачало
          AND (E.дата_увольнения IS NULL
               OR E.дата_увольнения >= DATEADD(DAY, -1, P.ФактическоеНачало))
          AND (
                @Разрез = N'Организация'
                OR Назначение.id_подразделения = D.id_подразделения
              )
    ) AS [Численность на начало],

    /* Численность на конец периода */
    (
        SELECT COUNT(DISTINCT E.id_сотрудника)
        FROM dbo.Сотрудники E
        OUTER APPLY
        (
            SELECT TOP 1
                SP.id_подразделения
            FROM dbo.Назначения_сотрудников A
            INNER JOIN dbo.Штатные_позиции SP
                ON SP.id_штатной_позиции = A.id_штатной_позиции
            WHERE A.id_сотрудника = E.id_сотрудника
              AND A.основное_назначение = 1
            ORDER BY
                CASE
                    WHEN A.дата_начала <= P.КонецПериода
                     AND (A.дата_окончания IS NULL
                          OR A.дата_окончания >= P.КонецПериода)
                    THEN 0 ELSE 1
                END,
                CASE
                    WHEN P.КонецПериода < A.дата_начала
                        THEN DATEDIFF(DAY, P.КонецПериода, A.дата_начала)
                    WHEN A.дата_окончания IS NOT NULL
                     AND P.КонецПериода > A.дата_окончания
                        THEN DATEDIFF(DAY, A.дата_окончания, P.КонецПериода)
                    ELSE 0
                END,
                A.дата_начала DESC
        ) Назначение
        WHERE E.дата_приёма <= P.КонецПериода
          AND (E.дата_увольнения IS NULL
               OR E.дата_увольнения >= P.КонецПериода)
          AND (
                @Разрез = N'Организация'
                OR Назначение.id_подразделения = D.id_подразделения
              )
    ) AS [Численность на конец]

INTO #Результат
FROM ПериодыОтчета P
CROSS JOIN ПодразделенияОтчета D
OPTION (MAXRECURSION 0);

SELECT
    [Период],
    [Конец периода],
    [Подразделение],
    [Принято],
    [Уволено],
    [Численность на начало],
    [Численность на конец],

    CAST(
        ([Численность на начало] + [Численность на конец]) / 2.0
        AS DECIMAL(10,2)
    ) AS [Средняя численность],

    CAST(
        CASE
            WHEN ([Численность на начало] + [Численность на конец]) = 0
                THEN 0
            ELSE
                ([Принято] + [Уволено]) * 200.0 /
                ([Численность на начало] + [Численность на конец])
        END
        AS DECIMAL(10,2)
    ) AS [Коэффициент оборота процентов]

FROM #Результат
ORDER BY [Период], [Подразделение];

DROP TABLE #Результат;
";

            DataTable table = new DataTable();

            using (SqlConnection connection =
                   new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.CommandTimeout = 120;

                command.Parameters.Add(
                    "@ДатаНачала", SqlDbType.Date).Value = startDate.Date;

                command.Parameters.Add(
                    "@ДатаОкончания", SqlDbType.Date).Value = endDate.Date;

                command.Parameters.Add(
                    "@Группировка", SqlDbType.NVarChar, 20).Value = grouping;

                command.Parameters.Add(
                    "@Разрез", SqlDbType.NVarChar, 30).Value = view;

                command.Parameters.Add(
                    "@Подразделение", SqlDbType.Int).Value = departmentId;

                adapter.Fill(table);
            }

            return table;
        }

        private void BindReport(DataTable data)
        {
            gvTurnover.DataSource = data;
            gvTurnover.DataBind();

            int totalHired = 0;
            int totalFired = 0;
            decimal averageTotal = 0;

            foreach (DataRow row in data.Rows)
            {
                totalHired += Convert.ToInt32(row["Принято"]);
                totalFired += Convert.ToInt32(row["Уволено"]);

                averageTotal += Convert.ToDecimal(
                    row["Средняя численность"]);
            }

            decimal average = data.Rows.Count > 0
                ? averageTotal / data.Rows.Count
                : 0;

            decimal turnoverRate = average > 0
                ? (totalHired + totalFired) * 100m / average
                : 0;

            lblHired.Text = totalHired.ToString();
            lblFired.Text = totalFired.ToString();
            lblAverage.Text = average.ToString("N2");
            lblTurnoverRate.Text = turnoverRate.ToString("N2") + "%";

            BindChart(data);
        }

        private void BindChart(DataTable data)
        {
            var periods = data.AsEnumerable()
                .GroupBy(row => Convert.ToDateTime(row["Период"]))
                .OrderBy(group => group.Key)
                .Select(group => new
                {
                    Период = group.Key.ToString("dd.MM.yyyy"),
                    Принято = group.Sum(row =>
                        Convert.ToInt32(row["Принято"])),
                    Уволено = group.Sum(row =>
                        Convert.ToInt32(row["Уволено"]))
                })
                .ToList();

            int maxValue = 0;

            if (periods.Count > 0)
            {
                maxValue = periods
                    .SelectMany(p => new[] { p.Принято, p.Уволено })
                    .Max();
            }

            if (maxValue == 0)
                maxValue = 1;

            var chartData = periods.Select(p => new
            {
                Период = p.Период,
                Принято = p.Принято,
                Уволено = p.Уволено,
                ВысотаПринято = Math.Max(
                    p.Принято > 0 ? 3 : 0,
                    (int)Math.Round(p.Принято * 150.0 / maxValue)),
                ВысотаУволено = Math.Max(
                    p.Уволено > 0 ? 3 : 0,
                    (int)Math.Round(p.Уволено * 150.0 / maxValue))
            }).ToList();

            rptChart.DataSource = chartData;
            rptChart.DataBind();
        }

        private void ShowError(string message)
        {
            string safeMessage = message.Replace("\\", "\\\\")
                                        .Replace("'", "\\'")
                                        .Replace("\r", " ")
                                        .Replace("\n", " ");

            ClientScript.RegisterStartupScript(
                GetType(),
                "ReportError",
                "alert('" + safeMessage + "');",
                true);
        }
    }
}
