using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class EmployeeDetailsForm : Form
    {
        private readonly int employeeId;

        public EmployeeDetailsForm(int idСотрудника)
        {
            InitializeComponent();
            employeeId = idСотрудника;
            LoadEmployeeDetails();
        }

        private void LoadEmployeeDetails()
        {
            try
            {
                string query = @"
                    SELECT
                        табельный_номер,
                        фамилия,
                        имя,
                        отчество,
                        дата_рождения,
                        дата_приёма,
                        статус
                    FROM dbo.Сотрудники
                    WHERE id_сотрудника = @EmployeeId;";

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@EmployeeId", SqlDbType.Int).Value = employeeId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtPersonnelNumber.Text =
                                reader["табельный_номер"].ToString();
                            txtLastName.Text =
                                reader["фамилия"].ToString();
                            txtFirstName.Text =
                                reader["имя"].ToString();
                            txtMiddleName.Text =
                                reader["отчество"].ToString();
                            txtBirthDate.Text =
                                Convert.ToDateTime(reader["дата_рождения"])
                                .ToString("dd.MM.yyyy");
                            txtHireDate.Text =
                                Convert.ToDateTime(reader["дата_приёма"])
                                .ToString("dd.MM.yyyy");
                            txtStatus.Text =
                                reader["статус"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Сотрудник не найден.");
                            Close();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки карточки сотрудника:\n" + ex.Message);
            }
        }

        // Обработчики, на которые ссылается Designer.cs.
        // Изменение текста в этих полях не требуется.
        private void txtPersonnelNumber_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
    }
}