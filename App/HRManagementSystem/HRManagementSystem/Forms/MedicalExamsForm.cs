
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class MedicalExamsForm : Form
    {
        private DataGridView dgvExams;
        private TextBox txtSearch;
        private ComboBox cmbExamType;
        private ComboBox cmbResult;
        private Button btnRefresh;
        private Label lblSummary;

        public MedicalExamsForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadExamTypes();
            LoadResults();
            LoadExams();
        }

        private void InitializeInterface()
        {
            this.Text = "Медицинские осмотры";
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
            txtSearch.TextChanged += (s, e) => LoadExams();

            Label lblType = new Label();
            lblType.Text = "Вид осмотра:";
            lblType.Location = new Point(290, 20);
            lblType.AutoSize = true;

            cmbExamType = new ComboBox();
            cmbExamType.Location = new Point(380, 17);
            cmbExamType.Size = new Size(210, 25);
            cmbExamType.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbExamType.SelectedIndexChanged +=
                (s, e) => LoadExams();

            Label lblResult = new Label();
            lblResult.Text = "Результат:";
            lblResult.Location = new Point(605, 20);
            lblResult.AutoSize = true;

            cmbResult = new ComboBox();
            cmbResult.Location = new Point(680, 17);
            cmbResult.Size = new Size(190, 25);
            cmbResult.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbResult.SelectedIndexChanged +=
                (s, e) => LoadExams();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(890, 15);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) =>
            {
                LoadExamTypes();
                LoadResults();
                LoadExams();
            };

            dgvExams = new DataGridView();
            dgvExams.Location = new Point(15, 65);
            dgvExams.Size = new Size(1200, 490);
            dgvExams.Anchor = AnchorStyles.Top |
                              AnchorStyles.Bottom |
                              AnchorStyles.Left |
                              AnchorStyles.Right;
            dgvExams.ReadOnly = true;
            dgvExams.AllowUserToAddRows = false;
            dgvExams.AllowUserToDeleteRows = false;
            dgvExams.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvExams.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvExams.MultiSelect = false;
            dgvExams.RowHeadersVisible = false;

            lblSummary = new Label();
            lblSummary.Location = new Point(15, 570);
            lblSummary.Size = new Size(900, 30);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblType);
            this.Controls.Add(cmbExamType);
            this.Controls.Add(lblResult);
            this.Controls.Add(cmbResult);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvExams);
            this.Controls.Add(lblSummary);
        }

        // Загрузка фактических видов осмотров из базы
        private void LoadExamTypes()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT DISTINCT вид_осмотра
                      FROM dbo.Медицинские_осмотры
                      ORDER BY вид_осмотра;", connection))
                {
                    adapter.Fill(table);
                }

                DataTable filterTable = new DataTable();
                filterTable.Columns.Add("Значение", typeof(string));

                filterTable.Rows.Add("Все виды");

                foreach (DataRow row in table.Rows)
                    filterTable.Rows.Add(row["вид_осмотра"].ToString());

                cmbExamType.DataSource = filterTable;
                cmbExamType.DisplayMember = "Значение";
                cmbExamType.ValueMember = "Значение";
                cmbExamType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки видов медосмотров:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Загрузка фактических результатов из базы
        private void LoadResults()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT DISTINCT результат
                      FROM dbo.Медицинские_осмотры
                      ORDER BY результат;", connection))
                {
                    adapter.Fill(table);
                }

                DataTable filterTable = new DataTable();
                filterTable.Columns.Add("Значение", typeof(string));

                filterTable.Rows.Add("Все результаты");

                foreach (DataRow row in table.Rows)
                    filterTable.Rows.Add(row["результат"].ToString());

                cmbResult.DataSource = filterTable;
                cmbResult.DisplayMember = "Значение";
                cmbResult.ValueMember = "Значение";
                cmbResult.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки результатов медосмотров:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadExams()
        {
            if (cmbExamType.SelectedValue == null ||
                cmbExamType.SelectedValue is DataRowView)
                return;

            if (cmbResult.SelectedValue == null ||
                cmbResult.SelectedValue is DataRowView)
                return;

            try
            {
                string query = @"
SELECT
    M.id_медосмотра AS [ID],
    S.табельный_номер AS [Табельный номер],
    S.фамилия + N' ' + S.имя +
        CASE
            WHEN S.отчество IS NULL OR S.отчество = ''
            THEN N''
            ELSE N' ' + S.отчество
        END AS [Сотрудник],
    M.вид_осмотра AS [Вид осмотра],
    M.дата_осмотра AS [Дата осмотра],
    M.результат AS [Результат],
    M.медицинская_организация AS [Медицинская организация],
    M.дата_следующего_осмотра AS [Следующий осмотр],
    M.номер_заключения AS [Номер заключения],
    M.комментарий AS [Комментарий]
FROM dbo.Медицинские_осмотры M
INNER JOIN dbo.Сотрудники S
    ON M.id_сотрудника = S.id_сотрудника
WHERE
    (
        @Поиск = ''
        OR S.табельный_номер LIKE '%' + @Поиск + '%'
        OR S.фамилия LIKE '%' + @Поиск + '%'
        OR S.имя LIKE '%' + @Поиск + '%'
        OR M.номер_заключения LIKE '%' + @Поиск + '%'
    )
    AND
    (
        @ВидОсмотра = N'Все виды'
        OR M.вид_осмотра = @ВидОсмотра
    )
    AND
    (
        @Результат = N'Все результаты'
        OR M.результат = @Результат
    )
ORDER BY M.дата_осмотра DESC, M.id_медосмотра DESC;";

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
                        "@ВидОсмотра", SqlDbType.NVarChar, 100).Value =
                        cmbExamType.SelectedValue.ToString();

                    command.Parameters.Add(
                        "@Результат", SqlDbType.NVarChar, 100).Value =
                        cmbResult.SelectedValue.ToString();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(resultTable);
                    }
                }

                dgvExams.DataSource = resultTable;

                if (dgvExams.Columns.Contains("ID"))
                    dgvExams.Columns["ID"].Visible = false;

                lblSummary.Text =
                    "Всего медицинских осмотров: " +
                    resultTable.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки медицинских осмотров:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
