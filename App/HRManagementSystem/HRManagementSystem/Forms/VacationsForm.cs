
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class VacationsForm : Form
    {
        private DataGridView dgvVacations;
        private TextBox txtSearch;
        private ComboBox cmbVacationType;
        private ComboBox cmbStatus;
        private Button btnRefresh;
        private Label lblSummary;

        public VacationsForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadVacationTypes();
            LoadStatuses();
            LoadVacations();
        }

        private void InitializeInterface()
        {
            this.Text = "Журнал отпусков";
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
            txtSearch.TextChanged += (s, e) => LoadVacations();

            Label lblType = new Label();
            lblType.Text = "Вид отпуска:";
            lblType.Location = new Point(290, 20);
            lblType.AutoSize = true;

            cmbVacationType = new ComboBox();
            cmbVacationType.Location = new Point(380, 17);
            cmbVacationType.Size = new Size(210, 25);
            cmbVacationType.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbVacationType.SelectedIndexChanged +=
                (s, e) => LoadVacations();

            Label lblStatus = new Label();
            lblStatus.Text = "Статус:";
            lblStatus.Location = new Point(605, 20);
            lblStatus.AutoSize = true;

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(665, 17);
            cmbStatus.Size = new Size(170, 25);
            cmbStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[]
            {
                "Все статусы",
                "Запланирован",
                "Согласован",
                "Отклонён",
                "Завершён",
                "Отменён"
            });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged +=
                (s, e) => LoadVacations();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(855, 15);
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.Click += (s, e) => LoadVacations();

            dgvVacations = new DataGridView();
            dgvVacations.Location = new Point(15, 65);
            dgvVacations.Size = new Size(1200, 490);
            dgvVacations.Anchor = AnchorStyles.Top |
                                  AnchorStyles.Bottom |
                                  AnchorStyles.Left |
                                  AnchorStyles.Right;
            dgvVacations.ReadOnly = true;
            dgvVacations.AllowUserToAddRows = false;
            dgvVacations.AllowUserToDeleteRows = false;
            dgvVacations.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvVacations.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvVacations.MultiSelect = false;
            dgvVacations.RowHeadersVisible = false;

            lblSummary = new Label();
            lblSummary.Location = new Point(15, 570);
            lblSummary.Size = new Size(900, 30);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblType);
            this.Controls.Add(cmbVacationType);
            this.Controls.Add(lblStatus);
            this.Controls.Add(cmbStatus);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvVacations);
            this.Controls.Add(lblSummary);
        }

        private void LoadVacationTypes()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT id_вида_отпуска, наименование
                      FROM dbo.Виды_отпусков
                      ORDER BY наименование;", connection))
                {
                    adapter.Fill(table);
                }

                DataRow allRow = table.NewRow();
                allRow["id_вида_отпуска"] = 0;
                allRow["наименование"] = "Все виды";
                table.Rows.InsertAt(allRow, 0);

                cmbVacationType.DataSource = table;
                cmbVacationType.DisplayMember = "наименование";
                cmbVacationType.ValueMember = "id_вида_отпуска";
                cmbVacationType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки видов отпусков:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadStatuses()
        {
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[]
            {
                "Все статусы",
                "Запланирован",
                "Согласован",
                "Отклонён",
                "Завершён",
                "Отменён"
            });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadVacations()
        {
            if (cmbVacationType.SelectedValue == null ||
                cmbVacationType.SelectedValue is DataRowView)
                return;

            if (cmbStatus.SelectedIndex < 0)
                return;

            try
            {
                string query = @"
SELECT
    V.id_отпуска AS [ID],
    S.табельный_номер AS [Табельный номер],
    S.фамилия + N' ' + S.имя +
        CASE
            WHEN S.отчество IS NULL OR S.отчество = ''
            THEN N''
            ELSE N' ' + S.отчество
        END AS [Сотрудник],
    T.наименование AS [Вид отпуска],
    V.дата_начала AS [Дата начала],
    V.дата_окончания AS [Дата окончания],
    V.количество_дней AS [Количество дней],
    V.номер_приказа AS [Номер приказа],
    V.дата_приказа AS [Дата приказа],
    V.статус AS [Статус],
    V.комментарий AS [Комментарий]
FROM dbo.Отпуска V
INNER JOIN dbo.Сотрудники S
    ON V.id_сотрудника = S.id_сотрудника
INNER JOIN dbo.Виды_отпусков T
    ON V.id_вида_отпуска = T.id_вида_отпуска
WHERE
    (
        @Поиск = ''
        OR S.табельный_номер LIKE '%' + @Поиск + '%'
        OR S.фамилия LIKE '%' + @Поиск + '%'
        OR S.имя LIKE '%' + @Поиск + '%'
        OR V.номер_приказа LIKE '%' + @Поиск + '%'
    )
    AND
    (
        @ВидОтпуска = 0
        OR V.id_вида_отпуска = @ВидОтпуска
    )
    AND
    (
        @Статус = N'Все статусы'
        OR V.статус = @Статус
    )
ORDER BY V.дата_начала DESC, V.id_отпуска DESC;";

                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Поиск", SqlDbType.NVarChar, 200).Value =
                        txtSearch.Text.Trim();

                    command.Parameters.Add(
                        "@ВидОтпуска", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbVacationType.SelectedValue);

                    command.Parameters.Add(
                        "@Статус", SqlDbType.NVarChar, 30).Value =
                        cmbStatus.SelectedItem.ToString();

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }

                dgvVacations.DataSource = table;

                if (dgvVacations.Columns.Contains("ID"))
                    dgvVacations.Columns["ID"].Visible = false;

                lblSummary.Text =
                    "Всего записей об отпусках: " + table.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки отпусков:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
