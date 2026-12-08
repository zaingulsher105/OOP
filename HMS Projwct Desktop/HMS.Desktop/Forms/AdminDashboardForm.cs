using HMS.Desktop.Models;
using HMS.Desktop.Services;
using HMS.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace HMS.Desktop.Forms
{
    public partial class AdminDashboardForm : Form
    {
        private readonly PatientService patientService;
        private readonly DoctorService doctorService;

        private string selectedPatientOriginalName = string.Empty;
        private string selectedDoctorOriginalName = string.Empty;

        public AdminDashboardForm(PatientService patientService, DoctorService doctorService)
        {
            InitializeComponent();
            this.patientService = patientService;
            this.doctorService = doctorService;
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            LoadPatientsGrid(patientService.GetAllPatients());
            LoadDoctorsGrid(doctorService.GetAllDoctors());
            RefreshCounts();
        }

        private void RefreshCounts()
        {
            totalPatientsLabel.Text = $"Total Patients: {patientService.CountPatients()}";
            totalDoctorsLabel.Text = $"Total Doctors: {doctorService.CountDoctors()}";
        }

        private void LoadPatientsGrid(List<PatientModel> patients)
        {
            patientsTable.Rows.Clear();
            foreach (PatientModel p in patients)
            {
                patientsTable.Rows.Add(p.Name, p.Age, p.Address, p.PhoneNumber, p.Disease);
            }
        }

        private void LoadDoctorsGrid(List<DoctorModel> doctors)
        {
            doctorsTable.Rows.Clear();
            foreach (DoctorModel d in doctors)
            {
                doctorsTable.Rows.Add(d.Name, d.Age, d.Address, d.PhoneNumber, d.Specialization);
            }
        }

        private void PatientTableToFields()
        {
            if (patientsTable.CurrentCell == null)
            {
                return;
            }

            int index = patientsTable.CurrentCell.RowIndex;
            if (index >= 0 && index < patientsTable.Rows.Count)
            {
                DataGridViewRow row = patientsTable.Rows[index];
                selectedPatientOriginalName = row.Cells[0].Value?.ToString() ?? string.Empty;
                pNameBox.Text = selectedPatientOriginalName;
                pAgeBox.Text = row.Cells[1].Value?.ToString() ?? string.Empty;
                pAddressBox.Text = row.Cells[2].Value?.ToString() ?? string.Empty;
                pPhoneBox.Text = row.Cells[3].Value?.ToString() ?? string.Empty;
                pDiseaseBox.Text = row.Cells[4].Value?.ToString() ?? string.Empty;
                patientStatusLabel.Text = string.Empty;
            }
        }

        private void DoctorTableToFields()
        {
            if (doctorsTable.CurrentCell == null)
            {
                return;
            }

            int index = doctorsTable.CurrentCell.RowIndex;
            if (index >= 0 && index < doctorsTable.Rows.Count)
            {
                DataGridViewRow row = doctorsTable.Rows[index];
                selectedDoctorOriginalName = row.Cells[0].Value?.ToString() ?? string.Empty;
                dNameBox.Text = selectedDoctorOriginalName;
                dAgeBox.Text = row.Cells[1].Value?.ToString() ?? string.Empty;
                dAddressBox.Text = row.Cells[2].Value?.ToString() ?? string.Empty;
                dPhoneBox.Text = row.Cells[3].Value?.ToString() ?? string.Empty;
                dSpecBox.Text = row.Cells[4].Value?.ToString() ?? string.Empty;
                doctorStatusLabel.Text = string.Empty;
            }
        }

        private bool TryBuildPatientFromInputs(out PatientModel patient)
        {
            patient = null;

            if (!ValidateTextBox(pNameBox, "Name", patientStatusLabel) ||
                !ValidateAgeBox(pAgeBox, patientStatusLabel) ||
                !ValidateTextBox(pAddressBox, "Address", patientStatusLabel) ||
                !ValidateTextBox(pPhoneBox, "Phone Number", patientStatusLabel) ||
                !ValidateTextBox(pDiseaseBox, "Disease", patientStatusLabel))
            {
                return false;
            }

            int age = int.Parse(pAgeBox.Text.Trim());
            patient = new PatientModel(
                pNameBox.Text.Trim(),
                age,
                pAddressBox.Text.Trim(),
                pPhoneBox.Text.Trim(),
                pDiseaseBox.Text.Trim());
            return true;
        }

        private bool TryBuildDoctorFromInputs(out DoctorModel doctor)
        {
            doctor = null;

            if (!ValidateTextBox(dNameBox, "Name", doctorStatusLabel) ||
                !ValidateAgeBox(dAgeBox, doctorStatusLabel) ||
                !ValidateTextBox(dAddressBox, "Address", doctorStatusLabel) ||
                !ValidateTextBox(dPhoneBox, "Phone Number", doctorStatusLabel) ||
                !ValidateTextBox(dSpecBox, "Specialization", doctorStatusLabel))
            {
                return false;
            }

            int age = int.Parse(dAgeBox.Text.Trim());
            doctor = new DoctorModel(
                dNameBox.Text.Trim(),
                age,
                dAddressBox.Text.Trim(),
                dPhoneBox.Text.Trim(),
                dSpecBox.Text.Trim());
            return true;
        }

        private static bool ValidateTextBox(TextBox box, string fieldName, Label statusTarget)
        {
            if (!ValidationHelper.IsValidCsvText(box.Text, out string error))
            {
                box.ForeColor = Color.Red;
                statusTarget.ForeColor = Color.Firebrick;
                statusTarget.Text = $"{fieldName}: {error}";
                box.Focus();
                return false;
            }

            box.ForeColor = Color.Black;
            return true;
        }

        private static bool ValidateAgeBox(TextBox ageBox, Label statusTarget)
        {
            if (!ValidationHelper.TryParseValidAge(ageBox.Text, out _))
            {
                ageBox.ForeColor = Color.Red;
                statusTarget.ForeColor = Color.Firebrick;
                statusTarget.Text = "Age must be between 1 and 150.";
                ageBox.Focus();
                return false;
            }

            ageBox.ForeColor = Color.Black;
            return true;
        }

        private void ClearPatientFields(bool clearStatus = true)
        {
            selectedPatientOriginalName = string.Empty;
            pNameBox.Clear();
            pAgeBox.Clear();
            pAddressBox.Clear();
            pPhoneBox.Clear();
            pDiseaseBox.Clear();

            pNameBox.ForeColor = Color.Black;
            pAgeBox.ForeColor = Color.Black;
            pAddressBox.ForeColor = Color.Black;
            pPhoneBox.ForeColor = Color.Black;
            pDiseaseBox.ForeColor = Color.Black;

            if (clearStatus)
            {
                patientStatusLabel.Text = string.Empty;
            }
        }

        private void ClearDoctorFields(bool clearStatus = true)
        {
            selectedDoctorOriginalName = string.Empty;
            dNameBox.Clear();
            dAgeBox.Clear();
            dAddressBox.Clear();
            dPhoneBox.Clear();
            dSpecBox.Clear();

            dNameBox.ForeColor = Color.Black;
            dAgeBox.ForeColor = Color.Black;
            dAddressBox.ForeColor = Color.Black;
            dPhoneBox.ForeColor = Color.Black;
            dSpecBox.ForeColor = Color.Black;

            if (clearStatus)
            {
                doctorStatusLabel.Text = string.Empty;
            }
        }

        private void addPatientButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryBuildPatientFromInputs(out PatientModel patient))
                {
                    return;
                }

                if (patientService.SearchPatient(patient.Name) != null)
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Patient with this name already exists.";
                    return;
                }

                patientService.AddPatient(patient);
                Logger.Log($"Admin added patient: {patient.Name}");
                LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
                RefreshCounts();
                ClearPatientFields(clearStatus: false);
                patientStatusLabel.ForeColor = Color.SeaGreen;
                patientStatusLabel.Text = "Patient added successfully.";
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.addPatientButton_Click", ex);
                patientStatusLabel.ForeColor = Color.Firebrick;
                patientStatusLabel.Text = "Error adding patient.";
            }
        }

        private void updatePatientButton_Click(object sender, EventArgs e)
        {
            try
            {
                string targetName = string.IsNullOrWhiteSpace(selectedPatientOriginalName)
                    ? pNameBox.Text.Trim()
                    : selectedPatientOriginalName;

                if (string.IsNullOrWhiteSpace(targetName))
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Select a patient row first to update.";
                    return;
                }

                if (!TryBuildPatientFromInputs(out PatientModel updated))
                {
                    return;
                }

                if (!string.Equals(targetName, updated.Name, StringComparison.OrdinalIgnoreCase) &&
                    patientService.SearchPatient(updated.Name) != null)
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Another patient already uses that name.";
                    return;
                }

                if (patientService.UpdatePatient(targetName, updated))
                {
                    Logger.Log($"Admin updated patient: {targetName} -> {updated.Name}");
                    selectedPatientOriginalName = updated.Name;
                    LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
                    RefreshCounts();
                    patientStatusLabel.ForeColor = Color.SeaGreen;
                    patientStatusLabel.Text = "Patient updated successfully.";
                }
                else
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Patient not found.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.updatePatientButton_Click", ex);
                patientStatusLabel.ForeColor = Color.Firebrick;
                patientStatusLabel.Text = "Error updating patient.";
            }
        }

        private void deletePatientButton_Click(object sender, EventArgs e)
        {
            try
            {
                string targetName = string.IsNullOrWhiteSpace(selectedPatientOriginalName)
                    ? pNameBox.Text.Trim()
                    : selectedPatientOriginalName;

                if (string.IsNullOrWhiteSpace(targetName))
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Select a patient row first to delete.";
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Delete patient '{targetName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                if (patientService.DeletePatient(targetName))
                {
                    Logger.Log($"Admin deleted patient: {targetName}");
                    LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
                    RefreshCounts();
                    ClearPatientFields(clearStatus: false);
                    patientStatusLabel.ForeColor = Color.SeaGreen;
                    patientStatusLabel.Text = "Patient deleted successfully.";
                }
                else
                {
                    patientStatusLabel.ForeColor = Color.Firebrick;
                    patientStatusLabel.Text = "Patient not found.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.deletePatientButton_Click", ex);
                patientStatusLabel.ForeColor = Color.Firebrick;
                patientStatusLabel.Text = "Error deleting patient.";
            }
        }

        private void clearPatientButton_Click(object sender, EventArgs e)
        {
            ClearPatientFields();
        }

        private void addDoctorButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TryBuildDoctorFromInputs(out DoctorModel doctor))
                {
                    return;
                }

                if (doctorService.SearchDoctor(doctor.Name) != null)
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Doctor with this name already exists.";
                    return;
                }

                doctorService.AddDoctor(doctor);
                Logger.Log($"Admin added doctor: {doctor.Name}");
                LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
                RefreshCounts();
                ClearDoctorFields(clearStatus: false);
                doctorStatusLabel.ForeColor = Color.SeaGreen;
                doctorStatusLabel.Text = "Doctor added successfully.";
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.addDoctorButton_Click", ex);
                doctorStatusLabel.ForeColor = Color.Firebrick;
                doctorStatusLabel.Text = "Error adding doctor.";
            }
        }

        private void updateDoctorButton_Click(object sender, EventArgs e)
        {
            try
            {
                string targetName = string.IsNullOrWhiteSpace(selectedDoctorOriginalName)
                    ? dNameBox.Text.Trim()
                    : selectedDoctorOriginalName;

                if (string.IsNullOrWhiteSpace(targetName))
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Select a doctor row first to update.";
                    return;
                }

                if (!TryBuildDoctorFromInputs(out DoctorModel updated))
                {
                    return;
                }

                if (!string.Equals(targetName, updated.Name, StringComparison.OrdinalIgnoreCase) &&
                    doctorService.SearchDoctor(updated.Name) != null)
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Another doctor already uses that name.";
                    return;
                }

                if (doctorService.UpdateDoctor(targetName, updated))
                {
                    Logger.Log($"Admin updated doctor: {targetName} -> {updated.Name}");
                    selectedDoctorOriginalName = updated.Name;
                    LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
                    RefreshCounts();
                    doctorStatusLabel.ForeColor = Color.SeaGreen;
                    doctorStatusLabel.Text = "Doctor updated successfully.";
                }
                else
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Doctor not found.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.updateDoctorButton_Click", ex);
                doctorStatusLabel.ForeColor = Color.Firebrick;
                doctorStatusLabel.Text = "Error updating doctor.";
            }
        }

        private void deleteDoctorButton_Click(object sender, EventArgs e)
        {
            try
            {
                string targetName = string.IsNullOrWhiteSpace(selectedDoctorOriginalName)
                    ? dNameBox.Text.Trim()
                    : selectedDoctorOriginalName;

                if (string.IsNullOrWhiteSpace(targetName))
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Select a doctor row first to delete.";
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Delete doctor '{targetName}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }

                if (doctorService.DeleteDoctor(targetName))
                {
                    Logger.Log($"Admin deleted doctor: {targetName}");
                    LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
                    RefreshCounts();
                    ClearDoctorFields(clearStatus: false);
                    doctorStatusLabel.ForeColor = Color.SeaGreen;
                    doctorStatusLabel.Text = "Doctor deleted successfully.";
                }
                else
                {
                    doctorStatusLabel.ForeColor = Color.Firebrick;
                    doctorStatusLabel.Text = "Doctor not found.";
                }
            }
            catch (Exception ex)
            {
                Logger.LogException("AdminDashboardForm.deleteDoctorButton_Click", ex);
                doctorStatusLabel.ForeColor = Color.Firebrick;
                doctorStatusLabel.Text = "Error deleting doctor.";
            }
        }

        private void clearDoctorButton_Click(object sender, EventArgs e)
        {
            ClearDoctorFields();
        }

        private void patientSearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
        }

        private void doctorSearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
        }

        private void SortPatientsAction()
        {
            patientService.SortPatients();
            LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
            patientStatusLabel.ForeColor = Color.SeaGreen;
            patientStatusLabel.Text = "Patients sorted alphabetically.";
        }

        private void SortDoctorsAction()
        {
            doctorService.SortDoctors();
            LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
            doctorStatusLabel.ForeColor = Color.SeaGreen;
            doctorStatusLabel.Text = "Doctors sorted alphabetically.";
        }

        private void OpenBillingScreen()
        {
            string initialPatient = selectedPatientOriginalName;
            using (BillingForm billingForm = new BillingForm(patientService, initialPatient))
            {
                billingForm.ShowDialog(this);
            }
        }

        private void sortPatientsButton_Click(object sender, EventArgs e)
        {
            SortPatientsAction();
        }

        private void sortDoctorsButton_Click(object sender, EventArgs e)
        {
            SortDoctorsAction();
        }

        private void openBillingButton_Click(object sender, EventArgs e)
        {
            OpenBillingScreen();
        }

        private void patientsTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            PatientTableToFields();
        }

        private void patientsTable_KeyUp(object sender, KeyEventArgs e)
        {
            PatientTableToFields();
        }

        private void patientsTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                pNameBox.Focus();
            }
        }

        private void doctorsTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DoctorTableToFields();
        }

        private void doctorsTable_KeyUp(object sender, KeyEventArgs e)
        {
            DoctorTableToFields();
        }

        private void doctorsTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                dNameBox.Focus();
            }
        }

        private void PatientField_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox box)
            {
                box.ForeColor = box.Text.Contains(",") ? Color.Red : Color.Black;
            }
        }

        private void pAgeBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pAgeBox.Text))
            {
                pAgeBox.ForeColor = Color.Black;
                return;
            }

            pAgeBox.ForeColor = ValidationHelper.TryParseValidAge(pAgeBox.Text, out _)
                ? Color.Black
                : Color.Red;
        }

        private void DoctorField_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox box)
            {
                box.ForeColor = box.Text.Contains(",") ? Color.Red : Color.Black;
            }
        }

        private void dAgeBox_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(dAgeBox.Text))
            {
                dAgeBox.ForeColor = Color.Black;
                return;
            }

            dAgeBox.ForeColor = ValidationHelper.TryParseValidAge(dAgeBox.Text, out _)
                ? Color.Black
                : Color.Red;
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Logger.Log("Admin logged out.");
            Close();
        }

        private void patientsTabMenuItem_Click(object sender, EventArgs e)
        {
            managementTabControl.SelectedTab = patientsTabPage;
        }

        private void doctorsTabMenuItem_Click(object sender, EventArgs e)
        {
            managementTabControl.SelectedTab = doctorsTabPage;
        }

        private void billingMenuItem_Click(object sender, EventArgs e)
        {
            OpenBillingScreen();
        }

        private void logoutMenuItem_Click(object sender, EventArgs e)
        {
            Logger.Log("Admin logged out.");
            Close();
        }

        private void sortPatientsMenuItem_Click(object sender, EventArgs e)
        {
            managementTabControl.SelectedTab = patientsTabPage;
            SortPatientsAction();
        }

        private void sortDoctorsMenuItem_Click(object sender, EventArgs e)
        {
            managementTabControl.SelectedTab = doctorsTabPage;
            SortDoctorsAction();
        }

        private void refreshMenuItem_Click(object sender, EventArgs e)
        {
            LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
            LoadDoctorsGrid(doctorService.FilterDoctors(doctorSearchBox.Text));
            RefreshCounts();
        }
    }
}
