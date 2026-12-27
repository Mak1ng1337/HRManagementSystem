
using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Globalization;
using System.Web.UI.WebControls;

namespace HRManagementWeb.Reports
{
    public partial class StaffingReport : System.Web.UI.Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["HRManagementDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtReportDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

                LoadDepartments();
                LoadPositions();
                LoadSchedules();

                LoadReport();
            }
        }

        private DataTable ExecuteQuery(
            string query,
            Action<SqlCommand> parameters = null)
        {
            DataTable table = new DataTable();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.CommandTimeout = 60;

                if (parameters != null)
                    parameters(command);

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
            }

            return table;
        }

        private void LoadDepartments()
        {
            string query = @"
SELECT -1 AS id_подразделения,
       N'Все подразделения' AS наименование
UNION ALL
SELECT id_подразделения, наименование
FROM dbo.Подразделения
WHERE активно = 1
ORDER BY id_подразделения;";

            ddlDepartment.DataSource = ExecuteQuery(query);
            ddlDepartment.DataTextField = "наименование";
            ddlDepartment.DataValueField = "id_подразделения";
            ddlDepartment.DataBind();
        }

        private void LoadPositions()
        {
            string query = @"
SELECT -1 AS id_должности,
       N'Все должности' AS наименование
UNION ALL
SELECT id_должности, наименование
FROM dbo.Должности
WHERE активна = 1
ORDER BY id_должности;";

            ddlPosition.DataSource = ExecuteQuery(query);
            ddlPosition.DataTextField = "наименование";
            ddlPosition.DataValueField = "id_должности";
            ddlPosition.DataBind();
        }

        private void LoadSchedules()
        {
            string query = @"
SELECT -1 AS id_графика,
       N'Все графики' AS наименование
UNION ALL
SELECT id_графика, наименование
FROM dbo.Графики_работы
WHERE активен = 1
ORDER BY id_графика;";

            ddlSchedule.DataSource = ExecuteQuery(query);
            ddlSchedule.DataTextField = "наименование";
            ddlSchedule.DataValueField = "id_графика";
            ddlSchedule.DataBind();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            lblError.Text = "";

            try
            {
                DateTime reportDate;

                if (!DateTime.TryParseExact(
                    txtReportDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out reportDate))
                {
                    lblError.Text = "Укажите корректную дату среза.";
                    return;
                }

                int departmentId = Convert.ToInt32(ddlDepartment.SelectedValue);
                int positionId = Convert.ToInt32(ddlPosition.SelectedValue);
                int scheduleId = Convert.ToInt32(ddlSchedule.SelectedValue);

                string vacancyStatus = ddlVacancyStatus.SelectedValue;

                double threshold;

                if (!double.TryParse(
                    txtThreshold.Text.Replace(',', '.'),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out threshold))
                {
                    lblError.Text = "Укажите корректный порог укомплектованности.";
                    return;
                }

                DataTable staffing = GetStaffing(
                    reportDate,
                    departmentId,
                    positionId,
                    scheduleId,
                    vacancyStatus,
                    threshold);

                DataTable contracts = GetExpiringContracts(reportDate);

                gvStaffing.DataSource = staffing;
                gvStaffing.DataBind();

                gvExpiringContracts.DataSource = contracts;
                gvExpiringContracts.DataBind();

                decimal staffRates = 0;
                decimal occupiedRates = 0;
                decimal vacantRates = 0;

                foreach (DataRow row in staffing.Rows)
                {
                    staffRates += Convert.ToDecimal(row["Штатные ставки"]);
                    occupiedRates += Convert.ToDecimal(row["Занято ставок"]);
                    vacantRates += Convert.ToDecimal(row["Вакантные ставки"]);
                }

                decimal percentage = staffRates == 0
                    ? 0
                    : occupiedRates / staffRates * 100;

                lblStaffRates.Text =
                    staffRates.ToString("N2");

                lblOccupiedRates.Text =
                    occupiedRates.ToString("N2");

                lblVacantRates.Text =
                    vacantRates.ToString("N2");

                lblStaffingPercent.Text =
                    percentage.ToString("N2") + " %";
            }
            catch (Exception ex)
            {
                lblError.Text =
                    "Ошибка формирования отчёта: " + ex.Message;
            }
        }

        private DataTable GetStaffing(
            DateTime reportDate,
            int departmentId,
            int positionId,
            int scheduleId,
            string vacancyStatus,
            double threshold)
        {
            string query = @"
SELECT
    @ДатаСреза AS [Дата среза запроса],
    S.id_штатной_позиции AS [ID позиции],
    D.наименование AS [Подразделение],
    J.наименование AS [Должность],
    G.наименование AS [График работы],

    S.количество_ставок AS [Штатные ставки],

    ISNULL(A.занято_ставок, 0) AS [Занято ставок],

    S.количество_ставок -
        ISNULL(A.занято_ставок, 0) AS [Вакантные ставки],

    ISNULL(A.количество_сотрудников, 0)
        AS [Количество сотрудников],

    CAST(
        CASE
            WHEN S.количество_ставок = 0 THEN 0
            ELSE ISNULL(A.занято_ставок, 0)
                 * 100.0 / S.количество_ставок
        END AS DECIMAL(5,2)
    ) AS [Укомплектованность процентов],

    S.дата_начала AS [Дата начала позиции],
    S.дата_окончания AS [Дата окончания позиции]

FROM dbo.Штатные_позиции S

INNER JOIN dbo.Подразделения D
    ON D.id_подразделения = S.id_подразделения

INNER JOIN dbo.Должности J
    ON J.id_должности = S.id_должности

INNER JOIN dbo.Графики_работы G
    ON G.id_графика = S.id_графика

LEFT JOIN
(
    SELECT
        A.id_штатной_позиции,
        SUM(A.размер_ставки) AS занято_ставок,
        COUNT(DISTINCT A.id_сотрудника)
            AS количество_сотрудников

    FROM dbo.Назначения_сотрудников A

    WHERE A.основное_назначение = 1
      AND A.дата_начала <= @ДатаСреза
      AND (
            A.дата_окончания IS NULL
            OR A.дата_окончания >= @ДатаСреза
          )

    GROUP BY A.id_штатной_позиции
) A
    ON A.id_штатной_позиции = S.id_штатной_позиции

WHERE S.активна = 1

  AND S.дата_начала <= @ДатаСреза

  AND (
        S.дата_окончания IS NULL
        OR S.дата_окончания >= @ДатаСреза
      )

  AND (
        @Подразделение = -1
        OR S.id_подразделения = @Подразделение
      )

  AND (
        @Должность = -1
        OR S.id_должности = @Должность
      )

  AND (
        @ГрафикРаботы = -1
        OR S.id_графика = @ГрафикРаботы
      )

  AND (
        @СтатусВакансии = N'Все'

        OR (
            @СтатусВакансии = N'Полностью'
            AND ISNULL(A.занято_ставок, 0) >= S.количество_ставок
        )

        OR (
            @СтатусВакансии = N'Частично'
            AND ISNULL(A.занято_ставок, 0) > 0
            AND ISNULL(A.занято_ставок, 0) < S.количество_ставок
        )

        OR (
            @СтатусВакансии = N'Вакантные'
            AND ISNULL(A.занято_ставок, 0) = 0
        )
      )

  AND (
        @ПорогУкомплектованности = -1
        OR
        (
            CASE
                WHEN S.количество_ставок = 0 THEN 0
                ELSE ISNULL(A.занято_ставок, 0)
                     * 100.0 / S.количество_ставок
            END
        ) < @ПорогУкомплектованности
      )

ORDER BY
    D.наименование,
    J.наименование;";

            return ExecuteQuery(query, command =>
            {
                command.Parameters.Add("@ДатаСреза", SqlDbType.Date)
                    .Value = reportDate;

                command.Parameters.Add("@Подразделение", SqlDbType.Int)
                    .Value = departmentId;

                command.Parameters.Add("@Должность", SqlDbType.Int)
                    .Value = positionId;

                command.Parameters.Add("@ГрафикРаботы", SqlDbType.Int)
                    .Value = scheduleId;

                command.Parameters.Add("@СтатусВакансии", SqlDbType.NVarChar, 30)
                    .Value = vacancyStatus;

                command.Parameters.Add("@ПорогУкомплектованности", SqlDbType.Float)
                    .Value = threshold;
            });
        }

        private DataTable GetExpiringContracts(DateTime reportDate)
        {
            string query = @"
SELECT TOP 10
    E.табельный_номер AS [Табельный номер],
    E.фамилия AS [Фамилия],
    E.имя AS [Имя],
    E.отчество AS [Отчество],
    T.номер_договора AS [Номер договора],
    T.дата_окончания AS [Дата окончания договора],
    DATEDIFF(
        DAY,
        @ДатаСреза,
        T.дата_окончания
    ) AS [Осталось дней]

FROM dbo.Трудовые_договоры T

INNER JOIN dbo.Сотрудники E
    ON E.id_сотрудника = T.id_сотрудника

WHERE T.тип_договора = N'Срочный'
  AND T.статус = N'Действует'
  AND T.дата_окончания IS NOT NULL
  AND T.дата_окончания >= @ДатаСреза

ORDER BY
    T.дата_окончания ASC;";

            return ExecuteQuery(query, command =>
            {
                command.Parameters.Add("@ДатаСреза", SqlDbType.Date)
                    .Value = reportDate;
            });
        }
    }
}
