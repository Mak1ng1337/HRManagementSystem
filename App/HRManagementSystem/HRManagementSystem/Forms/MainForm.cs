using System;
using System.Windows.Forms;
using HRManagementSystem.Data;
using HRManagementSystem.Forms;

namespace HRManagementSystem
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            CheckDatabaseConnection();

            btnEmployees.Click += btnEmployees_Click;
            btnContracts.Click += btnContracts_Click;
            btnStaffPositions.Click += btnStaffPositions_Click;
            btnTransfers.Click += btnTransfers_Click;
            btnEvents.Click += btnEvents_Click;
            btnVacations.Click += btnVacations_Click;
            btnTraining.Click += btnTraining_Click;
            btnMedical.Click += btnMedical_Click;
            btnPermits.Click += btnPermits_Click;
            btnReports.Click += btnReports_Click;
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            using (EmployeesForm form = new EmployeesForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnContracts_Click(object sender, EventArgs e)
        {
            using (ContractsForm form = new ContractsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnStaffPositions_Click(object sender, EventArgs e)
        {
            using (StaffPositionsForm form = new StaffPositionsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnTransfers_Click(object sender, EventArgs e)
        {
            using (TransfersForm form = new TransfersForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            using (EventsForm form = new EventsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnVacations_Click(object sender, EventArgs e)
        {
            using (VacationsForm form = new VacationsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnTraining_Click(object sender, EventArgs e)
        {
            using (TrainingForm form = new TrainingForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnMedical_Click(object sender, EventArgs e)
        {
            using (MedicalExamsForm form = new MedicalExamsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnPermits_Click(object sender, EventArgs e)
        {
            using (PermitsForm form = new PermitsForm())
            {
                form.ShowDialog(this);
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "https://localhost:44365/Reports/StaffingReport",
                        UseShellExecute = true
                    });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось открыть веб-отчёты: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CheckDatabaseConnection()
        {
            bool connected = DatabaseConnection.TestConnection();

            if (connected)
            {
                MessageBox.Show(
                    "Подключение к базе данных HRManagementDB успешно!",
                    "Проверка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Не удалось подключиться к базе данных HRManagementDB.",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}