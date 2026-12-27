
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class StaffPositionsForm : Form
    {
        private DataGridView dgvPositions;
        private TextBox txtSearch;
        private ComboBox cmbVacancyStatus;
        private Button btnRefresh;
        private Label lblSummary;

        public StaffPositionsForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadStaffPositions();
        }

        private void InitializeInterface()
        {
            this.Text = "Штатное расписание";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1200, 650);
            this.MinimumSize = new Size(900, 500);

            Label lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Location = new Point(20, 20);
            lblSearch.AutoSize = true;

            txtSearch = new TextBox();
            txtSearch.Location = new Point(85, 17);
            txtSearch.Size = new Size(250, 25);
            txtSearch.TextChanged += (s, e) => LoadStaffPositions();

            Label lblStatus = new Label();
            lblStatus.Text = "Состояние:";
            lblStatus.Location = new Point(355, 20);
            lblStatus.AutoSize = true;

            cmbVacancyStatus = new ComboBox();
            cmbVacancyStatus.Location = new Point(435, 17);
            cmbVacancyStatus.Size = new Size(220, 25);
            cmbVacancyStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVacancyStatus.Items.AddRange(new object[]
            {
                "Все позиции",
                "Есть вакансии",
                "Без вакансий"
            });
            cmbVacancyStatus.SelectedIndex = 0;
            cmbVacancyStatus.SelectedIndexChanged +=
                (s, e) => LoadStaffPositions();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(675, 15);
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.Click += (s, e) => LoadStaffPositions();

            dgvPositions = new DataGridView();
            dgvPositions.Location = new Point(20, 65);
            dgvPositions.Size = new Size(1140, 470);
            dgvPositions.Anchor = AnchorStyles.Top |
                                  AnchorStyles.Bottom |
                                  AnchorStyles.Left |
                                  AnchorStyles.Right;
            dgvPositions.ReadOnly = true;
            dgvPositions.AllowUserToAddRows = false;
            dgvPositions.AllowUserToDeleteRows = false;
            dgvPositions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPositions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPositions.MultiSelect = false;
            dgvPositions.RowHeadersVisible = false;

            lblSummary = new Label();
            lblSummary.Location = new Point(20, 550);
            lblSummary.Size = new Size(800, 30);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbVacancyStatus);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvPositions);
            this.Controls.Add(lblSummary);
        }

        private void LoadStaffPositions()
        {
            try
            {
                string query = @"
SELECT
    P.id_штатной_позиции AS [ID],
    D.наименование AS [Подразделение],
    J.наименование AS [Должность],
    G.наименование AS [График работы],
    P.количество_ставок AS [Штатные ставки],
    ISNULL(A.занято_ставок, 0) AS [Занято ставок],
    P.количество_ставок -
        ISNULL(A.занято_ставок, 0) AS [Свободно ставок],
    P.разряд_категория AS [Разряд / категория],
    P.дата_начала AS [Дата начала],
    P.дата_окончания AS [Дата окончания]
FROM dbo.Штатные_позиции P
INNER JOIN dbo.Подразделения D
    ON P.id_подразделения = D.id_подразделения
INNER JOIN dbo.Должности J
    ON P.id_должности = J.id_должности
INNER JOIN dbo.Графики_работы G
    ON P.id_графика = G.id_графика
LEFT JOIN
(
    SELECT
        id_штатной_позиции,
        SUM(размер_ставки) AS занято_ставок
    FROM dbo.Назначения_сотрудников
    WHERE дата_начала <= @Дата
      AND (дата_окончания IS NULL OR дата_окончания >= @Дата)
      AND основное_назначение = 1
    GROUP BY id_штатной_позиции
) A
    ON P.id_штатной_позиции = A.id_штатной_позиции
WHERE P.активна = 1
  AND P.дата_начала <= @Дата
  AND (P.дата_окончания IS NULL OR P.дата_окончания >= @Дата)
  AND
  (
      @Поиск = ''
      OR D.наименование LIKE '%' + @Поиск + '%'
      OR J.наименование LIKE '%' + @Поиск + '%'
      OR G.наименование LIKE '%' + @Поиск + '%'
  )
  AND
  (
      @Состояние = 0
      OR (@Состояние = 1 AND
          P.количество_ставок - ISNULL(A.занято_ставок, 0) > 0)
      OR (@Состояние = 2 AND
          P.количество_ставок - ISNULL(A.занято_ставок, 0) <= 0)
  )
ORDER BY D.наименование, J.наименование;";

                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Дата", SqlDbType.Date).Value =
                        DateTime.Today;

                    command.Parameters.Add("@Поиск", SqlDbType.NVarChar, 200)
                        .Value = txtSearch.Text.Trim();

                    command.Parameters.Add("@Состояние", SqlDbType.Int).Value =
                        cmbVacancyStatus.SelectedIndex;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }

                dgvPositions.DataSource = table;

                if (dgvPositions.Columns.Contains("ID"))
                    dgvPositions.Columns["ID"].Visible = false;

                decimal total = 0;
                decimal occupied = 0;
                decimal vacant = 0;

                foreach (DataRow row in table.Rows)
                {
                    total += Convert.ToDecimal(row["Штатные ставки"]);
                    occupied += Convert.ToDecimal(row["Занято ставок"]);
                    vacant += Convert.ToDecimal(row["Свободно ставок"]);
                }

                lblSummary.Text =
                    "Позиций: " + table.Rows.Count +
                    " | Штатных ставок: " + total +
                    " | Занято: " + occupied +
                    " | Свободно: " + vacant;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить штатное расписание.\n\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
