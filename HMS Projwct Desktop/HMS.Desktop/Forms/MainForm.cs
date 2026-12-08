using HMS.Desktop.Services;
using System;
using System.Windows.Forms;

namespace HMS.Desktop.Forms
{
    public partial class MainForm : Form
    {
        private readonly PatientService patientService;
        private readonly DoctorService doctorService;

        public MainForm(PatientService patientService, DoctorService doctorService)
        {
            InitializeComponent();
            this.patientService = patientService;
            this.doctorService = doctorService;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshSummaryCounts();
        }

        private void RefreshSummaryCounts()
        {
            patientsCountValueLabel.Text = patientService.CountPatients().ToString();
            doctorsCountValueLabel.Text = doctorService.CountDoctors().ToString();
        }

        private void OpenAdminPortal()
        {
            using (AdminLoginForm loginForm = new AdminLoginForm())
            {
                if (loginForm.ShowDialog(this) == DialogResult.OK)
                {
                    using (AdminDashboardForm dashboard = new AdminDashboardForm(patientService, doctorService))
                    {
                        this.Hide();
                        dashboard.ShowDialog(this);
                        this.Show();
                    }
                    RefreshSummaryCounts();
                }
            }
        }

        private void OpenPatientRegistration()
        {
            using (PatientRegistrationForm regForm = new PatientRegistrationForm(patientService))
            {
                regForm.ShowDialog(this);
            }
            RefreshSummaryCounts();
        }

        private void adminPortalButton_Click(object sender, EventArgs e)
        {
            OpenAdminPortal();
        }

        private void registerPatientButton_Click(object sender, EventArgs e)
        {
            OpenPatientRegistration();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void adminLoginMenuItem_Click(object sender, EventArgs e)
        {
            OpenAdminPortal();
        }

        private void registerPatientMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientRegistration();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void aboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Hospital Management System (HMS Desktop)\n" +
                "Converted from C# Console Application to WinForms (.NET Framework 4.7.2).\n\n" +
                "Features:\n" +
                "• Patient Registration & Full CRUD\n" +
                "• Doctor Directory & Management\n" +
                "• Live Hospital Billing & Receipt Generator",
                "About HMS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
