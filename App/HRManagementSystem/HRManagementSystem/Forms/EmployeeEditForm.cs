
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class EmployeeEditForm : Form
    {
        private int? employeeId = null;

        public EmployeeEditForm()
        {
            InitializeComponent();
            InitializeLists();

            btnCancel.Click += btnCancel_Click;
        }

        // Конструктор для редактирования существующего сотрудника
        public EmployeeEditForm(int id) : this()
        {
            employeeId = id;
            this.Text = "Редактирование сотрудника";

            LoadEmployeeData();
        }

        private void InitializeLists()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Мужской");
            cmbGender.Items.Add("Женский");
            cmbGender.SelectedIndex = -1;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("Работает");
            cmbStatus.Items.Add("В отпуске");
            cmbStatus.Items.Add("Приостановлен");
            cmbStatus.Items.Add("Уволен");

            cmbStatus.SelectedItem = "Работает";
        }

        private void LoadEmployeeData()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT
                            табельный_номер,
                            фамилия,
                            имя,
                            отчество,
                            дата_рождения,
                            пол,
                            телефон,
                            электронная_почта,
                            дата_приёма,
                            статус
                        FROM dbo.Сотрудники
                        WHERE id_сотрудника = @Id;";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Id", SqlDbType.Int).Value = employeeId.Value;

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Сотрудник не найден.",
                                    "Ошибка",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                this.Close();
                                return;
                            }

                            txtPersonnelNumber.Text =
                                reader["табельный_номер"].ToString();

                            txtLastName.Text =
                                reader["фамилия"].ToString();

                            txtFirstName.Text =
                                reader["имя"].ToString();

                            txtMiddleName.Text =
                                reader["отчество"] == DBNull.Value
                                    ? ""
                                    : reader["отчество"].ToString();

                            dtpBirthDate.Value =
                                Convert.ToDateTime(reader["дата_рождения"]);

                            cmbGender.SelectedItem =
                                reader["пол"].ToString();

                            txtPhone.Text =
                                reader["телефон"] == DBNull.Value
                                    ? ""
                                    : reader["телефон"].ToString();

                            txtEmail.Text =
                                reader["электронная_почта"] == DBNull.Value
                                    ? ""
                                    : reader["электронная_почта"].ToString();

                            dtpHireDate.Value =
                                Convert.ToDateTime(reader["дата_приёма"]);

                            cmbStatus.SelectedItem =
                                reader["статус"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки данных сотрудника:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPersonnelNumber.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show(
                    "Заполните табельный номер, фамилию и имя.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (cmbGender.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите пол сотрудника.");
                return;
            }

            if (cmbStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите статус сотрудника.");
                return;
            }

            if (dtpBirthDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show(
                    "Дата рождения должна быть раньше сегодняшнего дня.");
                return;
            }

            if (dtpHireDate.Value.Date < dtpBirthDate.Value.Date)
            {
                MessageBox.Show(
                    "Дата приёма не может быть раньше даты рождения.");
                return;
            }

            string personnelNumber = txtPersonnelNumber.Text.Trim();

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.Сотрудники
                        WHERE табельный_номер = @Number
                          AND (@Id IS NULL OR id_сотрудника <> @Id);";

                    using (SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.Add(
                            "@Number", SqlDbType.NVarChar, 20)
                            .Value = personnelNumber;

                        checkCommand.Parameters.Add(
                            "@Id", SqlDbType.Int)
                            .Value = employeeId.HasValue
                                ? (object)employeeId.Value
                                : DBNull.Value;

                        int count = Convert.ToInt32(
                            checkCommand.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show(
                                "Сотрудник с таким табельным номером уже существует.",
                                "Дубликат",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string query;

                    if (employeeId.HasValue)
                    {
                        query = @"
                            UPDATE dbo.Сотрудники
                            SET
                                табельный_номер = @Number,
                                фамилия = @LastName,
                                имя = @FirstName,
                                отчество = @MiddleName,
                                дата_рождения = @BirthDate,
                                пол = @Gender,
                                телефон = @Phone,
                                электронная_почта = @Email,
                                дата_приёма = @HireDate,
                                статус = @Status
                            WHERE id_сотрудника = @Id;";
                    }
                    else
                    {
                        query = @"
                            INSERT INTO dbo.Сотрудники
                            (
                                табельный_номер,
                                фамилия,
                                имя,
                                отчество,
                                дата_рождения,
                                пол,
                                телефон,
                                электронная_почта,
                                дата_приёма,
                                статус
                            )
                            VALUES
                            (
                                @Number,
                                @LastName,
                                @FirstName,
                                @MiddleName,
                                @BirthDate,
                                @Gender,
                                @Phone,
                                @Email,
                                @HireDate,
                                @Status
                            );";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@Number", SqlDbType.NVarChar, 20)
                            .Value = personnelNumber;

                        command.Parameters.Add(
                            "@LastName", SqlDbType.NVarChar, 50)
                            .Value = txtLastName.Text.Trim();

                        command.Parameters.Add(
                            "@FirstName", SqlDbType.NVarChar, 50)
                            .Value = txtFirstName.Text.Trim();

                        command.Parameters.Add(
                            "@MiddleName", SqlDbType.NVarChar, 50)
                            .Value = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                                ? (object)DBNull.Value
                                : txtMiddleName.Text.Trim();

                        command.Parameters.Add(
                            "@BirthDate", SqlDbType.Date)
                            .Value = dtpBirthDate.Value.Date;

                        command.Parameters.Add(
                            "@Gender", SqlDbType.NVarChar, 10)
                            .Value = cmbGender.SelectedItem.ToString();

                        command.Parameters.Add(
                            "@Phone", SqlDbType.NVarChar, 20)
                            .Value = string.IsNullOrWhiteSpace(txtPhone.Text)
                                ? (object)DBNull.Value
                                : txtPhone.Text.Trim();

                        command.Parameters.Add(
                            "@Email", SqlDbType.NVarChar, 100)
                            .Value = string.IsNullOrWhiteSpace(txtEmail.Text)
                                ? (object)DBNull.Value
                                : txtEmail.Text.Trim();

                        command.Parameters.Add(
                            "@HireDate", SqlDbType.Date)
                            .Value = dtpHireDate.Value.Date;

                        command.Parameters.Add(
                            "@Status", SqlDbType.NVarChar, 20)
                            .Value = cmbStatus.SelectedItem.ToString();

                        if (employeeId.HasValue)
                        {
                            command.Parameters.Add(
                                "@Id", SqlDbType.Int)
                                .Value = employeeId.Value;
                        }

                        int affectedRows = command.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "Запись не найдена или изменения не сохранены.",
                                "Информация",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    employeeId.HasValue
                        ? "Данные сотрудника успешно обновлены!"
                        : "Сотрудник успешно добавлен!",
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
                    "Ошибка сохранения сотрудника:\n" + ex.Message,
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
    }
}
