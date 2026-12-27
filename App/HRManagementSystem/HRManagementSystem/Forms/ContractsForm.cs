
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class ContractsForm : Form
    {
        private DataGridView dgvContracts;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnAdd;
        private Button btnEdit;
        private Label lblCount;

        public ContractsForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadContracts();
        }

        private void InitializeInterface()
        {
            this.Text = "Трудовые договоры";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "Трудовые договоры";
            lblTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitle.ForeColor = Color.SteelBlue;
            lblTitle.Location = new Point(25, 20);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(25, 85);
            txtSearch.Size = new Size(250, 30);
            txtSearch.Font = new Font("Segoe UI", 10);
            this.Controls.Add(txtSearch);

            cmbStatus = new ComboBox();
            cmbStatus.Location = new Point(290, 85);
            cmbStatus.Size = new Size(180, 30);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[]
            {
                "Все договоры",
                "Действует",
                "Истёк",
                "Расторгнут"
            });
            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            btnSearch = new Button();
            btnSearch.Text = "Найти";
            btnSearch.Location = new Point(485, 83);
            btnSearch.Size = new Size(100, 32);
            btnSearch.Click += (s, e) => LoadContracts();
            this.Controls.Add(btnSearch);

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(595, 83);
            btnRefresh.Size = new Size(110, 32);
            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbStatus.SelectedIndex = 0;
                LoadContracts();
            };
            this.Controls.Add(btnRefresh);

            btnAdd = new Button();
            btnAdd.Text = "Добавить договор";
            btnAdd.Location = new Point(715, 83);
            btnAdd.Size = new Size(160, 32);
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = new Button();
            btnEdit.Text = "Редактировать";
            btnEdit.Location = new Point(885, 83);
            btnEdit.Size = new Size(150, 32);
            btnEdit.Click += btnEdit_Click;
            this.Controls.Add(btnEdit);

            dgvContracts = new DataGridView();
            dgvContracts.Location = new Point(25, 140);
            dgvContracts.Size = new Size(1030, 450);
            dgvContracts.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvContracts.ReadOnly = true;
            dgvContracts.AllowUserToAddRows = false;
            dgvContracts.AllowUserToDeleteRows = false;
            dgvContracts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvContracts.MultiSelect = false;
            dgvContracts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvContracts.BackgroundColor = Color.White;
            dgvContracts.BorderStyle = BorderStyle.Fixed3D;

            this.Controls.Add(dgvContracts);

            lblCount = new Label();
            lblCount.Location = new Point(25, 610);
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblCount);
        }

        private void LoadContracts()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            D.id_договора AS [ID],
                            S.табельный_номер AS [Табельный номер],
                            S.фамилия + N' ' + S.имя +
                                CASE
                                    WHEN S.отчество IS NULL THEN N''
                                    ELSE N' ' + S.отчество
                                END AS [Сотрудник],
                            D.номер_договора AS [Номер договора],
                            D.дата_заключения AS [Дата заключения],
                            D.дата_начала AS [Дата начала],
                            D.дата_окончания AS [Дата окончания],
                            D.тип_договора AS [Тип договора],
                            D.статус AS [Статус]
                        FROM dbo.Трудовые_договоры D
                        INNER JOIN dbo.Сотрудники S
                            ON D.id_сотрудника = S.id_сотрудника
                        WHERE
                            (
                                @Search = N''
                                OR S.табельный_номер LIKE N'%' + @Search + N'%'
                                OR S.фамилия LIKE N'%' + @Search + N'%'
                                OR S.имя LIKE N'%' + @Search + N'%'
                                OR D.номер_договора LIKE N'%' + @Search + N'%'
                            )
                            AND
                            (
                                @Status = N'Все договоры'
                                OR D.статус = @Status
                            )
                        ORDER BY D.дата_заключения DESC;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Search", SqlDbType.NVarChar, 100)
                            .Value = txtSearch.Text.Trim();

                        command.Parameters.Add(
                            "@Status", SqlDbType.NVarChar, 30)
                            .Value = cmbStatus.SelectedItem.ToString();

                        DataTable table = new DataTable();

                        connection.Open();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(table);
                        }

                        dgvContracts.DataSource = table;
                        dgvContracts.Columns["ID"].Visible = false;

                        lblCount.Text =
                            "Найдено договоров: " + table.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки договоров:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedContractId()
        {
            if (dgvContracts.CurrentRow == null)
            {
                MessageBox.Show(
                    "Сначала выберите договор в таблице.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return Convert.ToInt32(
                dgvContracts.CurrentRow.Cells["ID"].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (ContractEditForm form = new ContractEditForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadContracts();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedContractId();

            if (!id.HasValue)
                return;

            using (ContractEditForm form =
                new ContractEditForm(id.Value))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    LoadContracts();
            }
        }
    }
}
