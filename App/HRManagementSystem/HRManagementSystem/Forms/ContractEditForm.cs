
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class ContractEditForm : Form
    {
        private int? contractId = null;

        public ContractEditForm()
        {
            InitializeComponent();

            InitializeLists();
            LoadEmployees();

            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;
            chkNoEndDate.CheckedChanged += chkNoEndDate_CheckedChanged;
        }

        // Конструктор для редактирования договора
        public ContractEditForm(int id) : this()
        {
            contractId = id;
            this.Text = "Редактирование трудового договора";

            LoadContractData();
        }

        private void InitializeLists()
        {
            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Clear();
            cmbType.Items.Add("Срочный");
            cmbType.Items.Add("Бессрочный");

            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Действует");
            cmbStatus.Items.Add("Истёк");
            cmbStatus.Items.Add("Расторгнут");

            cmbType.SelectedIndex = 0;
            cmbStatus.SelectedItem = "Действует";

            dtpConclusionDate.Value = DateTime.Today;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today;

            txtNumber.Clear();
            txtBasis.Clear();

            chkNoEndDate.Checked = false;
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
                            id_сотрудника,
                            табельный_номер,
                            фамилия + N' ' + имя +
                                CASE
                                    WHEN отчество IS NULL THEN N''
                                    ELSE N' ' + отчество
                                END AS ФИО
                        FROM dbo.Сотрудники
                        ORDER BY фамилия, имя;";

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection))
                    {
                        DataTable employees = new DataTable();
                        adapter.Fill(employees);

                        cmbEmployee.DataSource = employees;
                        cmbEmployee.DisplayMember = "ФИО";
                        cmbEmployee.ValueMember = "id_сотрудника";
                        cmbEmployee.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки списка сотрудников:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadContractData()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            id_сотрудника,
                            номер_договора,
                            дата_заключения,
                            дата_начала,
                            дата_окончания,
                            тип_договора,
                            основание_заключения,
                            статус
                        FROM dbo.Трудовые_договоры
                        WHERE id_договора = @Id;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Id", SqlDbType.Int).Value = contractId.Value;

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Договор не найден.");
                                this.Close();
                                return;
                            }

                            cmbEmployee.SelectedValue =
                                Convert.ToInt32(reader["id_сотрудника"]);

                            txtNumber.Text =
                                reader["номер_договора"].ToString();

                            dtpConclusionDate.Value =
                                Convert.ToDateTime(reader["дата_заключения"]);

                            dtpStartDate.Value =
                                Convert.ToDateTime(reader["дата_начала"]);

                            if (reader["дата_окончания"] == DBNull.Value)
                            {
                                chkNoEndDate.Checked = true;
                            }
                            else
                            {
                                chkNoEndDate.Checked = false;
                                dtpEndDate.Value =
                                    Convert.ToDateTime(reader["дата_окончания"]);
                            }

                            cmbType.SelectedItem =
                                reader["тип_договора"].ToString();

                            txtBasis.Text =
                                reader["основание_заключения"] == DBNull.Value
                                    ? ""
                                    : reader["основание_заключения"].ToString();

                            cmbStatus.SelectedItem =
                                reader["статус"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки договора:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.Close();
            }
        }

        private void chkNoEndDate_CheckedChanged(object sender, EventArgs e)
        {
            dtpEndDate.Enabled = !chkNoEndDate.Checked;

            if (chkNoEndDate.Checked)
                cmbType.SelectedItem = "Бессрочный";
            else if (cmbType.SelectedItem == null ||
                     cmbType.SelectedItem.ToString() == "Бессрочный")
                cmbType.SelectedItem = "Срочный";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNumber.Text))
            {
                MessageBox.Show("Введите номер договора.");
                return;
            }

            if (cmbType.SelectedIndex == -1 ||
                cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип договора и статус.");
                return;
            }

            if (dtpConclusionDate.Value.Date > dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "Дата заключения не может быть позже даты начала договора.");
                return;
            }

            if (!chkNoEndDate.Checked &&
                dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show(
                    "Дата окончания не может быть раньше даты начала.");
                return;
            }

            bool isIndefinite = chkNoEndDate.Checked;

            if (isIndefinite && cmbType.SelectedItem.ToString() != "Бессрочный")
            {
                MessageBox.Show(
                    "Для бессрочного договора выберите соответствующий тип.");
                return;
            }

            if (!isIndefinite && cmbType.SelectedItem.ToString() != "Срочный")
            {
                MessageBox.Show(
                    "Для срочного договора укажите дату окончания.");
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Трудовые_договоры
                        WHERE номер_договора = @Number
                          AND (@Id IS NULL OR id_договора <> @Id);";

                    using (SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.Add(
                            "@Number", SqlDbType.NVarChar, 30)
                            .Value = txtNumber.Text.Trim();

                        checkCommand.Parameters.Add(
                            "@Id", SqlDbType.Int)
                            .Value = contractId.HasValue
                                ? (object)contractId.Value
                                : DBNull.Value;

                        if (Convert.ToInt32(checkCommand.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show(
                                "Договор с таким номером уже существует.");
                            return;
                        }
                    }

                    string query;

                    if (contractId.HasValue)
                    {
                        query = @"
                            UPDATE dbo.Трудовые_договоры
                            SET
                                id_сотрудника = @EmployeeId,
                                номер_договора = @Number,
                                дата_заключения = @ConclusionDate,
                                дата_начала = @StartDate,
                                дата_окончания = @EndDate,
                                тип_договора = @Type,
                                основание_заключения = @Basis,
                                статус = @Status
                            WHERE id_договора = @Id;";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO dbo.Трудовые_договоры
                            (
                                id_сотрудника,
                                номер_договора,
                                дата_заключения,
                                дата_начала,
                                дата_окончания,
                                тип_договора,
                                основание_заключения,
                                статус
                            )
                            VALUES
                            (
                                @EmployeeId,
                                @Number,
                                @ConclusionDate,
                                @StartDate,
                                @EndDate,
                                @Type,
                                @Basis,
                                @Status
                            );";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@EmployeeId", SqlDbType.Int)
                            .Value = Convert.ToInt32(cmbEmployee.SelectedValue);

                        command.Parameters.Add(
                            "@Number", SqlDbType.NVarChar, 30)
                            .Value = txtNumber.Text.Trim();

                        command.Parameters.Add(
                            "@ConclusionDate", SqlDbType.Date)
                            .Value = dtpConclusionDate.Value.Date;

                        command.Parameters.Add(
                            "@StartDate", SqlDbType.Date)
                            .Value = dtpStartDate.Value.Date;

                        command.Parameters.Add(
                            "@EndDate", SqlDbType.Date)
                            .Value = isIndefinite
                                ? (object)DBNull.Value
                                : dtpEndDate.Value.Date;

                        command.Parameters.Add(
                            "@Type", SqlDbType.NVarChar, 30)
                            .Value = cmbType.SelectedItem.ToString();

                        command.Parameters.Add(
                            "@Basis", SqlDbType.NVarChar, 200)
                            .Value = string.IsNullOrWhiteSpace(txtBasis.Text)
                                ? (object)DBNull.Value
                                : txtBasis.Text.Trim();

                        command.Parameters.Add(
                            "@Status", SqlDbType.NVarChar, 20)
                            .Value = cmbStatus.SelectedItem.ToString();

                        if (contractId.HasValue)
                        {
                            command.Parameters.Add(
                                "@Id", SqlDbType.Int)
                                .Value = contractId.Value;
                        }

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show("Договор не найден или не изменён.");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    contractId.HasValue
                        ? "Договор успешно обновлён!"
                        : "Договор успешно добавлен!",
                    "Сохранение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Ошибка базы данных:\n" + ex.Message,
                    "Ошибка SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения договора:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Существующие обработчики событий из Designer.cs
        private void dtpConclusionDate_ValueChanged(object sender, EventArgs e)
        {
        }

        private void lblStartDate_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
