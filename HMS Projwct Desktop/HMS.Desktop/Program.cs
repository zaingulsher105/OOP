using HMS.Desktop.Forms;
using HMS.Desktop.Services;
using HMS.Desktop.Utils;
using System;
using System.Windows.Forms;

namespace HMS.Desktop
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the HMS Desktop application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                Logger.Log("HMS Desktop application starting...");
                PatientService patientService = new PatientService();
                DoctorService doctorService = new DoctorService();

                Application.Run(new MainForm(patientService, doctorService));
            }
            catch (Exception ex)
            {
                Logger.LogException("Program.Main", ex);
                MessageBox.Show(
                    "An unexpected error occurred while starting the application. Please check the log file.",
                    "HMS Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
