
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class TrainingForm : Form
    {
        private DataGridView dgvTraining;
        private TextBox txtSearch;
        private ComboBox cmbTrainingType;
        private ComboBox cmbResult;
        private Button btnRefresh;
        private Label lblSummary;

        public TrainingForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadTrainingTypes();
            InitializeResults();
            LoadTraining();
        }

        private void InitializeInterface()
        {
            this.Text = "Обучение и аттестации";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1250, 650);
            this.MinimumSize = new Size(950, 500);

            Label lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Location = new Point(15, 20);
            lblSearch.AutoSize = true;

            txtSearch = new TextBox();
            txtSearch.Location = new Point(75, 17);
            txtSearch.Size = new Size(200, 25);
            txtSearch.TextChanged += (s, e) => LoadTraining();

            Label lblType = new Label();
            lblType.Text = "Вид обучения:";
            lblType.Location = new Point(290, 20);
            lblType.AutoSize = true;

            cmbTrainingType = new ComboBox();
            cmbTrainingType.Location = new Point(385, 17);
            cmbTrainingType.Size = new Size(220, 25);
            cmbTrainingType.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbTrainingType.SelectedIndexChanged +=
                (s, e) => LoadTraining();

            Label lblResult = new Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new Point(620, 20);
            lblResult.AutoSize = true;

            cmbResult = new ComboBox();
            cmbResult.Location = new Point(695, 17);
            cmbResult.Size = new Size(160, 25);
            cmbResult.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbResult.SelectedIndexChanged +=
                (s, e) => LoadTraining();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(875, 15);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) =>
            {
                LoadTrainingTypes();
                InitializeResults();
                LoadTraining();
            };

            dgvTraining = new DataGridView();
            dgvTraining.Location = new Point(15, 65);
            dgvTraining.Size = new Size(1200, 490);
            dgvTraining.Anchor = AnchorStyles.Top |
                                 AnchorStyles.Bottom |
                                 AnchorStyles.Left |
                                 AnchorStyles.Right;
            dgvTraining.ReadOnly = true;
            dgvTraining.AllowUserToAddRows = false;
            dgvTraining.AllowUserToDeleteRows = false;
            dgvTraining.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTraining.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTraining.MultiSelect = false;
            dgvTraining.RowHeadersVisible = false;

            lblSummary = new Label();
            lblSummary.Location = new Point(15, 570);
            lblSummary.Size = new Size(900, 30);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblType);
            this.Controls.Add(cmbTrainingType);
            this.Controls.Add(lblResult);
            this.Controls.Add(cmbResult);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvTraining);
            this.Controls.Add(lblSummary);
        }

        private void LoadTrainingTypes()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT id_вида_обучения, наименование
                      FROM dbo.Виды_обучения
                      ORDER BY наименование;", connection))
                {
                    adapter.Fill(table);
                }

                DataRow allRow = table.NewRow();
                allRow["id_вида_обучения"] = 0;
                allRow["наименование"] = "Все виды";
                table.Rows.InsertAt(allRow, 0);

                cmbTrainingType.DataSource = table;
                cmbTrainingType.DisplayMember = "наименование";
                cmbTrainingType.ValueMember = "id_вида_обучения";
                cmbTrainingType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки видов обучения:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Получаем реальные значения результата из базы данных
        private void InitializeResults()
        {
            try
            {
                DataTable table = new DataTable();

                table.Columns.Add("Значение", typeof(string));

                DataRow allRow = table.NewRow();
                allRow["Значение"] = "Все результаты";
                table.Rows.Add(allRow);

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(
                    @"SELECT DISTINCT результат
                      FROM dbo.Обучение_и_аттестации
                      ORDER BY результат;", connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DataRow row = table.NewRow();

                            row["Значение"] = reader.IsDBNull(0)
                                ? "(Не указан)"
                                : reader.GetString(0);

                            bool exists = false;

                            foreach (DataRow existingRow in table.Rows)
                            {
                                if (existingRow["Значение"].ToString() ==
                                    row["Значение"].ToString())
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (!exists)
                                table.Rows.Add(row);
                        }
                    }
                }

                cmbResult.DataSource = table;
                cmbResult.DisplayMember = "Значение";
                cmbResult.ValueMember = "Значение";
                cmbResult.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки результатов обучения:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadTraining()
        {
            if (cmbTrainingType.SelectedValue == null ||
                cmbTrainingType.SelectedValue is DataRowView)
                return;

            if (cmbResult.SelectedValue == null ||
                cmbResult.SelectedValue is DataRowView)
                return;

            try
            {
                string query = @"
SELECT
    T.id_обучения AS [ID],
    S.табельный_номер AS [Табельный номер],
    S.фамилия + N' ' + S.имя +
        CASE
            WHEN S.отчество IS NULL OR S.отчество = ''
            THEN N''
            ELSE N' ' + S.отчество
        END AS [Сотрудник],
    V.наименование AS [Вид обучения],
    T.наименование_организации AS [Организация обучения],
    T.дата_начала AS [Дата начала],
    T.дата_окончания AS [Дата окончания],
    T.дата_следующей_аттестации AS [Следующая аттестация],
    T.результат AS [Результат],
    T.номер_документа AS [Номер документа],
    T.комментарий AS [Комментарий]
FROM dbo.Обучение_и_аттестации T
INNER JOIN dbo.Сотрудники S
    ON T.id_сотрудника = S.id_сотрудника
INNER JOIN dbo.Виды_обучения V
    ON T.id_вида_обучения = V.id_вида_обучения
WHERE
    (
        @Поиск = ''
        OR S.табельный_номер LIKE '%' + @Поиск + '%'
        OR S.фамилия LIKE '%' + @Поиск + '%'
        OR S.имя LIKE '%' + @Поиск + '%'
        OR T.номер_документа LIKE '%' + @Поиск + '%'
    )
    AND
    (
        @ВидОбучения = 0
        OR T.id_вида_обучения = @ВидОбучения
    )
    AND
    (
        @Результат = N'Все результаты'
        OR (@Результат = N'(Не указан)' AND T.результат IS NULL)
        OR T.результат = @Результат
    )
ORDER BY T.дата_начала DESC, T.id_обучения DESC;";

                DataTable resultTable = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Поиск", SqlDbType.NVarChar, 200).Value =
                        txtSearch.Text.Trim();

                    command.Parameters.Add(
                        "@ВидОбучения", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbTrainingType.SelectedValue);

                    command.Parameters.Add(
                        "@Результат", SqlDbType.NVarChar, 100).Value =
                        cmbResult.SelectedValue.ToString();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(resultTable);
                    }
                }

                dgvTraining.DataSource = resultTable;

                if (dgvTraining.Columns.Contains("ID"))
                    dgvTraining.Columns["ID"].Visible = false;

                lblSummary.Text =
                    "Всего записей об обучении: " +
                    resultTable.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки обучения и аттестаций:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
