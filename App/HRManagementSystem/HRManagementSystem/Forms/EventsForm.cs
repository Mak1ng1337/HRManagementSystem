
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class EventsForm : Form
    {
        private DataGridView dgvEvents;
        private TextBox txtSearch;
        private ComboBox cmbEventType;
        private Button btnRefresh;
        private Label lblSummary;

        public EventsForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadEventTypes();
            LoadEvents();
        }

        private void InitializeInterface()
        {
            this.Text = "Журнал кадровых событий";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(1150, 650);
            this.MinimumSize = new Size(900, 500);

            Label lblSearch = new Label();
            lblSearch.Text = "Поиск:";
            lblSearch.Location = new Point(20, 20);
            lblSearch.AutoSize = true;

            txtSearch = new TextBox();
            txtSearch.Location = new Point(85, 17);
            txtSearch.Size = new Size(230, 25);
            txtSearch.TextChanged += (s, e) => LoadEvents();

            Label lblType = new Label();
            lblType.Text = "Вид события:";
            lblType.Location = new Point(335, 20);
            lblType.AutoSize = true;

            cmbEventType = new ComboBox();
            cmbEventType.Location = new Point(425, 17);
            cmbEventType.Size = new Size(230, 25);
            cmbEventType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEventType.SelectedIndexChanged +=
                (s, e) => LoadEvents();

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(675, 15);
            btnRefresh.Size = new Size(110, 30);
            btnRefresh.Click += (s, e) =>
            {
                LoadEventTypes();
                LoadEvents();
            };

            dgvEvents = new DataGridView();
            dgvEvents.Location = new Point(20, 65);
            dgvEvents.Size = new Size(1090, 480);
            dgvEvents.Anchor = AnchorStyles.Top |
                               AnchorStyles.Bottom |
                               AnchorStyles.Left |
                               AnchorStyles.Right;
            dgvEvents.ReadOnly = true;
            dgvEvents.AllowUserToAddRows = false;
            dgvEvents.AllowUserToDeleteRows = false;
            dgvEvents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvEvents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEvents.MultiSelect = false;
            dgvEvents.RowHeadersVisible = false;

            lblSummary = new Label();
            lblSummary.Location = new Point(20, 560);
            lblSummary.Size = new Size(900, 30);
            lblSummary.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSummary.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(lblType);
            this.Controls.Add(cmbEventType);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(dgvEvents);
            this.Controls.Add(lblSummary);
        }

        private void LoadEventTypes()
        {
            try
            {
                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter = new SqlDataAdapter(
                    @"SELECT
                          id_вида_события,
                          наименование
                      FROM dbo.Виды_кадровых_событий
                      ORDER BY наименование;", connection))
                {
                    adapter.Fill(table);
                }

                DataRow allRow = table.NewRow();
                allRow["id_вида_события"] = 0;
                allRow["наименование"] = "Все события";
                table.Rows.InsertAt(allRow, 0);

                cmbEventType.DataSource = table;
                cmbEventType.DisplayMember = "наименование";
                cmbEventType.ValueMember = "id_вида_события";
                cmbEventType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки видов кадровых событий:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadEvents()
        {
            if (cmbEventType.SelectedValue == null ||
                cmbEventType.SelectedValue is DataRowView)
                return;

            try
            {
                string query = @"
SELECT
    E.id_кадрового_события AS [ID],
    S.табельный_номер AS [Табельный номер],
    S.фамилия + N' ' + S.имя +
        CASE
            WHEN S.отчество IS NULL OR S.отчество = ''
            THEN N''
            ELSE N' ' + S.отчество
        END AS [Сотрудник],
    T.наименование AS [Вид события],
    E.дата_события AS [Дата события],
    E.номер_приказа AS [Номер приказа],
    E.основание AS [Основание],
    E.комментарий AS [Комментарий]
FROM dbo.Кадровые_события E
INNER JOIN dbo.Сотрудники S
    ON E.id_сотрудника = S.id_сотрудника
INNER JOIN dbo.Виды_кадровых_событий T
    ON E.id_вида_события = T.id_вида_события
WHERE
    (
        @Поиск = ''
        OR S.табельный_номер LIKE '%' + @Поиск + '%'
        OR S.фамилия LIKE '%' + @Поиск + '%'
        OR S.имя LIKE '%' + @Поиск + '%'
        OR E.номер_приказа LIKE '%' + @Поиск + '%'
    )
    AND
    (
        @ВидСобытия = 0
        OR E.id_вида_события = @ВидСобытия
    )
ORDER BY E.дата_события DESC,
         E.id_кадрового_события DESC;";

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
                        "@ВидСобытия", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbEventType.SelectedValue);

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }

                dgvEvents.DataSource = table;

                if (dgvEvents.Columns.Contains("ID"))
                    dgvEvents.Columns["ID"].Visible = false;

                lblSummary.Text =
                    "Всего кадровых событий: " + table.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки кадровых событий:\n" +
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
