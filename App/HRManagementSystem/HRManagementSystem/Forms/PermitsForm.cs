using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class PermitsForm : Form
    {
        private DataGridView dgvPermits;
        private TextBox txtSearch;
        private ComboBox cmbPermitType;
        private ComboBox cmbStatus;
        private Label lblCount;
        private Button btnRefresh;

        public PermitsForm()
        {
            InitializeComponent();
            BuildInterface();
            LoadPermitTypes();
            LoadPermits();
        }

        private void BuildInterface()
        {
            Text = "Допуски к работам";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1200, 700);
            MinimumSize = new Size(950, 550);
            BackColor = Color.White;

            Label lblTitle = new Label
            {
                Text = "Допуски к работам",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.SteelBlue,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            Label lblSearch = new Label
            {
                Text = "Поиск:",
                AutoSize = true,
                Location = new Point(22, 75)
            };

            txtSearch = new TextBox
            {
                Location = new Point(80, 71),
                Width = 250,
                Font = new Font("Segoe UI", 10)
            };

            txtSearch.TextChanged += (s, e) => LoadPermits();

            Label lblType = new Label
            {
                Text = "Вид допуска:",
                AutoSize = true,
                Location = new Point(350, 75)
            };

            cmbPermitType = new ComboBox
            {
                Location = new Point(435, 71),
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbPermitType.SelectedIndexChanged += (s, e) =>
            {
                if (cmbPermitType.SelectedValue != null &&
                    !(cmbPermitType.SelectedValue is DataRowView))
                {
                    LoadPermits();
                }
            };

            Label lblStatus = new Label
            {
                Text = "Статус:",
                AutoSize = true,
                Location = new Point(685, 75)
            };

            cmbStatus = new ComboBox
            {
                Location = new Point(745, 71),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Все статусы",
                "Действует",
                "Истёк",
                "Приостановлен",
                "Аннулирован"
            });

            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (s, e) => LoadPermits();

            btnRefresh = new Button
            {
                Text = "Обновить",
                Location = new Point(945, 69),
                Size = new Size(110, 30),
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnRefresh.Click += (s, e) => LoadPermits();

            dgvPermits = new DataGridView
            {
                Location = new Point(20, 120),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                         AnchorStyles.Left | AnchorStyles.Right,
                Size = new Size(1140, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                AutoGenerateColumns = true
            };

            dgvPermits.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvPermits.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            lblCount = new Label
            {
                Text = "Записей: 0",
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(20, 615),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblType);
            Controls.Add(cmbPermitType);
            Controls.Add(lblStatus);
            Controls.Add(cmbStatus);
            Controls.Add(btnRefresh);
            Controls.Add(dgvPermits);
            Controls.Add(lblCount);
        }

        private void LoadPermitTypes()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT id_вида_допуска, наименование
                        FROM dbo.Виды_допусков
                        ORDER BY наименование;";

                    using (SqlDataAdapter adapter =
                           new SqlDataAdapter(query, connection))
                    {
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        DataRow allRow = table.NewRow();
                        allRow["id_вида_допуска"] = 0;
                        allRow["наименование"] = "Все виды";
                        table.Rows.InsertAt(allRow, 0);

                        cmbPermitType.DataSource = table;
                        cmbPermitType.DisplayMember = "наименование";
                        cmbPermitType.ValueMember = "id_вида_допуска";
                        cmbPermitType.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить виды допусков.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadPermits()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            d.id_допуска AS [ID],
                            s.табельный_номер AS [Табельный номер],
                            s.фамилия AS [Фамилия],
                            s.имя AS [Имя],
                            s.отчество AS [Отчество],
                            v.наименование AS [Вид допуска],
                            d.дата_выдачи AS [Дата выдачи],
                            d.дата_окончания AS [Дата окончания],
                            d.номер_документа AS [Номер документа],
                            d.выдавшая_организация AS [Выдавшая организация],
                            d.статус AS [Статус],
                            d.комментарий AS [Комментарий]
                        FROM dbo.Допуски_к_работам d
                        INNER JOIN dbo.Сотрудники s
                            ON d.id_сотрудника = s.id_сотрудника
                        INNER JOIN dbo.Виды_допусков v
                            ON d.id_вида_допуска = v.id_вида_допуска
                        WHERE
                            (
                                @Search = N''
                                OR s.табельный_номер LIKE N'%' + @Search + N'%'
                                OR s.фамилия LIKE N'%' + @Search + N'%'
                                OR s.имя LIKE N'%' + @Search + N'%'
                                OR d.номер_документа LIKE N'%' + @Search + N'%'
                            )
                            AND
                            (
                                @PermitTypeId = 0
                                OR d.id_вида_допуска = @PermitTypeId
                            )
                            AND
                            (
                                @Status = N'Все статусы'
                                OR d.статус = @Status
                            )
                        ORDER BY
                            s.фамилия,
                            s.имя,
                            d.дата_выдачи DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
                            .Value = txtSearch.Text.Trim();

                        int permitTypeId = 0;

                        if (cmbPermitType.SelectedValue != null &&
                            !(cmbPermitType.SelectedValue is DataRowView))
                        {
                            permitTypeId = Convert.ToInt32(
                                cmbPermitType.SelectedValue);
                        }

                        command.Parameters.Add("@PermitTypeId", SqlDbType.Int)
                            .Value = permitTypeId;

                        string status = cmbStatus.SelectedItem == null
                            ? "Все статусы"
                            : cmbStatus.SelectedItem.ToString();

                        command.Parameters.Add("@Status", SqlDbType.NVarChar, 20)
                            .Value = status;

                        using (SqlDataAdapter adapter =
                               new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvPermits.DataSource = table;
                            lblCount.Text = "Записей: " + table.Rows.Count;

                            if (dgvPermits.Columns["ID"] != null)
                                dgvPermits.Columns["ID"].Visible = false;

                            if (dgvPermits.Columns["Комментарий"] != null)
                                dgvPermits.Columns["Комментарий"].FillWeight = 150;

                            if (dgvPermits.Columns["Выдавшая организация"] != null)
                                dgvPermits.Columns["Выдавшая организация"].FillWeight = 130;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить допуски к работам.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}