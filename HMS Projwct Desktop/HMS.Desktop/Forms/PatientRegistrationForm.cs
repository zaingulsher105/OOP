using HMS.Desktop.Models;
using HMS.Desktop.Services;
using HMS.Desktop.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HMS.Desktop.Forms
{
    public partial class PatientRegistrationForm : Form
    {
        private readonly PatientService patientService;

        public PatientRegistrationForm(PatientService patientService)
        {
            InitializeComponent();
            this.patientService = patientService;
        }

        private void RegisterPatient()
        {
            try
            {
                if (!ValidateField(nameBox, "Name") ||
                    !ValidateAge() ||
                    !ValidateField(addressBox, "Address") ||
                    !ValidateField(phoneBox, "Phone Number") ||
                    !ValidateField(diseaseBox, "Disease"))
                {
                    return;
                }

                string name = nameBox.Text.Trim();
                if (patientService.SearchPatient(name) != null)
                {
                    nameBox.ForeColor = Color.Red;
                    statusLabel.ForeColor = Color.Firebrick;
                    statusLabel.Text = "A patient with this name already exists.";
                    return;
                }

                int age = int.Parse(ageBox.Text.Trim());
                PatientModel patient = new PatientModel(
                    name,
                    age,
                    addressBox.Text.Trim(),
                    phoneBox.Text.Trim(),
                    diseaseBox.Text.Trim());

                patientService.AddPatient(patient);
                Logger.Log($"Registered new patient: {patient.Name}");

                statusLabel.ForeColor = Color.SeaGreen;
                statusLabel.Text = "Patient registered successfully.";
                ClearFields(clearStatus: false);
                nameBox.Focus();
            }
            catch (Exception ex)
            {
                Logger.LogException("PatientRegistrationForm.RegisterPatient", ex);
                statusLabel.ForeColor = Color.Firebrick;
                statusLabel.Text = "Unable to register patient. Check log for details.";
            }
        }

        private bool ValidateField(TextBox box, string label)
        {
            if (!ValidationHelper.IsValidCsvText(box.Text, out string error))
            {
                box.ForeColor = Color.Red;
                statusLabel.ForeColor = Color.Firebrick;
                statusLabel.Text = $"{label}: {error}";
                box.Focus();
                return false;
            }

            box.ForeColor = Color.Black;
            return true;
        }

        private bool ValidateAge()
        {
            if (!ValidationHelper.TryParseValidAge(ageBox.Text, out _))
            {
                ageBox.ForeColor = Color.Red;
                statusLabel.ForeColor = Color.Firebrick;
                statusLabel.Text = "Age must be a valid number between 1 and 150.";
                ageBox.Focus();
                return false;
            }

            ageBox.ForeColor = Color.Black;
            return true;
        }

        private void ClearFields(bool clearStatus = true)
        {
            nameBox.Clear();
            ageBox.Clear();
            addressBox.Clear();
            phoneBox.Clear();
            diseaseBox.Clear();

            nameBox.ForeColor = Color.Black;
            ageBox.ForeColor = Color.Black;
            addressBox.ForeColor = Color.Black;
            phoneBox.ForeColor = Color.Black;
            diseaseBox.ForeColor = Color.Black;

            if (clearStatus)
            {
                statusLabel.Text = string.Empty;
            }
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            RegisterPatient();
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
            nameBox.Focus();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Field_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox box)
            {
                box.ForeColor = box.Text.Contains(",") ? Color.Red : Color.Black;
            }
        }

        private void ageBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ageBox.Text))
            {
                ageBox.ForeColor = Color.Black;
                return;
            }

            ageBox.ForeColor = ValidationHelper.TryParseValidAge(ageBox.Text, out _)
                ? Color.Black
                : Color.Red;
        }

        private void nameBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) ageBox.Focus();
        }

        private void ageBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) addressBox.Focus();
        }

        private void addressBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) phoneBox.Focus();
        }

        private void phoneBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) diseaseBox.Focus();
        }

        private void diseaseBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) RegisterPatient();
        }
    }
}
