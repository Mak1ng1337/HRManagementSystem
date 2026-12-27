
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem
{
    public partial class EmployeesForm : Form
    {
        private DataGridView dgvEmployees;
        private TextBox txtSearch;
        private ComboBox cmbStatus;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnDetails;
        private Button btnAdd;
        private Button btnEdit;
        private Label lblCount;

        public EmployeesForm()
        {
            InitializeComponent();
            InitializeInterface();
            LoadEmployees();
        }

        private void InitializeInterface()
        {
            this.Text = "Список сотрудников";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "Сотрудники";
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
                "Все сотрудники",
                "Работает",
                "В отпуске",
                "Приостановлен",
                "Уволен"
            });

            cmbStatus.SelectedIndex = 0;
            this.Controls.Add(cmbStatus);

            btnSearch = new Button();
            btnSearch.Text = "Найти";
            btnSearch.Location = new Point(485, 83);
            btnSearch.Size = new Size(100, 32);
            btnSearch.Click += (s, e) => LoadEmployees();
            this.Controls.Add(btnSearch);

            btnRefresh = new Button();
            btnRefresh.Text = "Обновить";
            btnRefresh.Location = new Point(595, 83);
            btnRefresh.Size = new Size(110, 32);

            btnRefresh.Click += (s, e) =>
            {
                txtSearch.Clear();
                cmbStatus.SelectedIndex = 0;
                LoadEmployees();
            };

            this.Controls.Add(btnRefresh);

            btnDetails = new Button();
            btnDetails.Text = "Карточка сотрудника";
            btnDetails.Location = new Point(715, 83);
            btnDetails.Size = new Size(170, 32);
            btnDetails.Click += btnDetails_Click;
            this.Controls.Add(btnDetails);

            btnAdd = new Button();
            btnAdd.Text = "Добавить сотрудника";
            btnAdd.Location = new Point(895, 83);
            btnAdd.Size = new Size(160, 32);
            btnAdd.Click += btnAdd_Click;
            this.Controls.Add(btnAdd);

            btnEdit = new Button();
            btnEdit.Text = "Редактировать";
            btnEdit.Location = new Point(25, 605);
            btnEdit.Size = new Size(150, 32);
            btnEdit.Click += btnEdit_Click;
            this.Controls.Add(btnEdit);

            dgvEmployees = new DataGridView();
            dgvEmployees.Location = new Point(25, 140);
            dgvEmployees.Size = new Size(1030, 450);

            dgvEmployees.Anchor =
                AnchorStyles.Top |
                AnchorStyles.Bottom |
                AnchorStyles.Left |
                AnchorStyles.Right;

            dgvEmployees.ReadOnly = true;
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.AllowUserToDeleteRows = false;
            dgvEmployees.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.BorderStyle = BorderStyle.Fixed3D;

            this.Controls.Add(dgvEmployees);

            lblCount = new Label();
            lblCount.Location = new Point(200, 610);
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 10);
            this.Controls.Add(lblCount);
        }

        private void LoadEmployees()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            E.id_сотрудника AS [ID],
                            E.табельный_номер AS [Табельный номер],
                            E.фамилия AS [Фамилия],
                            E.имя AS [Имя],
                            E.отчество AS [Отчество],
                            E.дата_рождения AS [Дата рождения],
                            E.дата_приёма AS [Дата приёма],
                            E.статус AS [Статус]
                        FROM dbo.Сотрудники E
                        WHERE
                            (
                                @Search = N''
                                OR E.табельный_номер LIKE N'%' + @Search + N'%'
                                OR E.фамилия LIKE N'%' + @Search + N'%'
                                OR E.имя LIKE N'%' + @Search + N'%'
                                OR E.отчество LIKE N'%' + @Search + N'%'
                            )
                            AND
                            (
                                @Status = N'Все сотрудники'
                                OR E.статус = @Status
                            )
                        ORDER BY E.фамилия, E.имя;";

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

                        dgvEmployees.DataSource = table;
                        dgvEmployees.Columns["ID"].Visible = false;

                        lblCount.Text =
                            "Найдено сотрудников: " + table.Rows.Count;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки сотрудников:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedEmployeeId()
        {
            if (dgvEmployees.CurrentRow == null)
            {
                MessageBox.Show(
                    "Сначала выберите сотрудника в таблице.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return null;
            }

            return Convert.ToInt32(
                dgvEmployees.CurrentRow.Cells["ID"].Value);
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            int? employeeId = GetSelectedEmployeeId();

            if (!employeeId.HasValue)
                return;

            using (HRManagementSystem.Forms.EmployeeDetailsForm detailsForm =
                new HRManagementSystem.Forms.EmployeeDetailsForm(employeeId.Value))
            {
                detailsForm.ShowDialog(this);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (HRManagementSystem.Forms.EmployeeEditForm editForm =
                new HRManagementSystem.Forms.EmployeeEditForm())
            {
                if (editForm.ShowDialog(this) == DialogResult.OK)
                    LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? employeeId = GetSelectedEmployeeId();

            if (!employeeId.HasValue)
                return;

            using (HRManagementSystem.Forms.EmployeeEditForm editForm =
                new HRManagementSystem.Forms.EmployeeEditForm(employeeId.Value))
            {
                if (editForm.ShowDialog(this) == DialogResult.OK)
                    LoadEmployees();
            }
        }
    }
}
