
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using HRManagementSystem.Data;

namespace HRManagementSystem.Forms
{
    public partial class TransfersForm : Form
    {
        public TransfersForm()
        {
            InitializeComponent();

            this.Text = "Кадровый перевод сотрудника";

            cmbEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPosition.DropDownStyle = ComboBoxStyle.DropDownList;

            numRate.DecimalPlaces = 2;
            numRate.Minimum = 0.01M;
            numRate.Maximum = 1.00M;
            numRate.Increment = 0.25M;
            numRate.Value = 1.00M;

            dtpTransferDate.Value = DateTime.Today;
            dtpOrderDate.Value = DateTime.Today;

            btnTransfer.Click += btnTransfer_Click;
            btnCancel.Click += btnCancel_Click;
            dtpTransferDate.ValueChanged += dtpTransferDate_ValueChanged;

            LoadEmployees();
            LoadPositions();
        }

        // Загрузка сотрудников, которые работают в организации
        private void LoadEmployees()
        {
            try
            {
                string query = @"
SELECT
    id_сотрудника,
    табельный_номер,
    фамилия + N' ' + имя +
        CASE
            WHEN отчество IS NULL OR отчество = ''
            THEN N''
            ELSE N' ' + отчество
        END AS ФИО
FROM dbo.Сотрудники
WHERE статус = N'Работает'
ORDER BY фамилия, имя;";

                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(table);
                }

                cmbEmployee.DataSource = table;
                cmbEmployee.DisplayMember = "ФИО";
                cmbEmployee.ValueMember = "id_сотрудника";
                cmbEmployee.SelectedIndex = -1;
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

        // Загрузка штатных позиций со свободными ставками
        private void LoadPositions()
        {
            try
            {
                string query = @"
SELECT
    P.id_штатной_позиции,
    D.наименование + N' — ' +
    J.наименование + N' (' +
    G.наименование + N')' AS Название,
    P.количество_ставок -
        ISNULL(A.занято_ставок, 0) AS Свободно
FROM dbo.Штатные_позиции P
INNER JOIN dbo.Подразделения D
    ON P.id_подразделения = D.id_подразделения
INNER JOIN dbo.Должности J
    ON P.id_должности = J.id_должности
INNER JOIN dbo.Графики_работы G
    ON P.id_графика = G.id_графика
LEFT JOIN
(
    SELECT
        id_штатной_позиции,
        SUM(размер_ставки) AS занято_ставок
    FROM dbo.Назначения_сотрудников
    WHERE дата_начала <= @Дата
      AND (дата_окончания IS NULL OR дата_окончания >= @Дата)
      AND основное_назначение = 1
    GROUP BY id_штатной_позиции
) A
    ON P.id_штатной_позиции = A.id_штатной_позиции
WHERE P.активна = 1
  AND P.дата_начала <= @Дата
  AND (P.дата_окончания IS NULL OR P.дата_окончания >= @Дата)
  AND P.количество_ставок -
      ISNULL(A.занято_ставок, 0) > 0
ORDER BY D.наименование, J.наименование;";

                DataTable table = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Дата", SqlDbType.Date).Value =
                        dtpTransferDate.Value.Date;

                    using (SqlDataAdapter adapter =
                        new SqlDataAdapter(command))
                    {
                        adapter.Fill(table);
                    }
                }

                cmbPosition.DataSource = table;
                cmbPosition.DisplayMember = "Название";
                cmbPosition.ValueMember = "id_штатной_позиции";
                cmbPosition.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки штатных позиций:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dtpTransferDate_ValueChanged(
            object sender, EventArgs e)
        {
            LoadPositions();
        }

        // Оформление перевода через хранимую процедуру
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (cmbPosition.SelectedValue == null)
            {
                MessageBox.Show("Выберите новую штатную позицию.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOrderNumber.Text))
            {
                MessageBox.Show("Введите номер приказа.");
                return;
            }

            if (txtOrderNumber.Text.Trim().Length > 30)
            {
                MessageBox.Show("Номер приказа не должен превышать 30 символов.");
                return;
            }

            if (dtpOrderDate.Value.Date > dtpTransferDate.Value.Date)
            {
                MessageBox.Show(
                    "Дата приказа не может быть позже даты перевода.");
                return;
            }

            if (cmbPosition.SelectedItem is DataRowView position)
            {
                decimal freeRates = Convert.ToDecimal(position["Свободно"]);

                if (numRate.Value > freeRates)
                {
                    MessageBox.Show(
                        "Выбранная ставка превышает количество свободных ставок.\n" +
                        "Свободно: " + freeRates);
                    return;
                }
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                using (SqlCommand command =
                    new SqlCommand(
                        "dbo.usp_ОформитьПереводСотрудника",
                        connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(
                        "@id_сотрудника", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbEmployee.SelectedValue);

                    command.Parameters.Add(
                        "@id_целевой_штатной_позиции", SqlDbType.Int).Value =
                        Convert.ToInt32(cmbPosition.SelectedValue);

                    command.Parameters.Add(
                        "@ДатаПеревода", SqlDbType.Date).Value =
                        dtpTransferDate.Value.Date;

                    SqlParameter rateParameter =
                        command.Parameters.Add(
                            "@Ставка", SqlDbType.Decimal);

                    rateParameter.Precision = 4;
                    rateParameter.Scale = 2;
                    rateParameter.Value = numRate.Value;

                    command.Parameters.Add(
                        "@НомерПриказа", SqlDbType.NVarChar, 30).Value =
                        txtOrderNumber.Text.Trim();

                    command.Parameters.Add(
                        "@ДатаПриказа", SqlDbType.Date).Value =
                        dtpOrderDate.Value.Date;

                    command.Parameters.Add(
                        "@Основание", SqlDbType.NVarChar, 200).Value =
                        string.IsNullOrWhiteSpace(txtBasis.Text)
                            ? (object)DBNull.Value
                            : txtBasis.Text.Trim();

                    command.Parameters.Add(
                        "@Комментарий", SqlDbType.NVarChar, 300).Value =
                        string.IsNullOrWhiteSpace(txtComment.Text)
                            ? (object)DBNull.Value
                            : txtComment.Text.Trim();

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "Перевод сотрудника успешно оформлен!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPositions();

                txtOrderNumber.Clear();
                txtBasis.Clear();
                txtComment.Clear();
                cmbEmployee.SelectedIndex = -1;
                cmbPosition.SelectedIndex = -1;
                numRate.Value = 1.00M;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось оформить перевод.\n\n" + ex.Message,
                    "Ошибка оформления перевода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
