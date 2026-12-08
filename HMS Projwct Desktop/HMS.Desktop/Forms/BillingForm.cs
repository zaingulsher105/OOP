using HMS.Desktop.Models;
using HMS.Desktop.Services;
using HMS.Desktop.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HMS.Desktop.Forms
{
    public partial class BillingForm : Form
    {
        private readonly PatientService patientService;
        private readonly string initialPatientName;
        private PatientModel selectedPatient;

        public BillingForm(PatientService patientService, string initialPatientName = "")
        {
            InitializeComponent();
            this.patientService = patientService;
            this.initialPatientName = initialPatientName ?? string.Empty;
        }

        private void BillingForm_Load(object sender, EventArgs e)
        {
            LoadPatientsGrid(patientService.GetAllPatients());

            if (!string.IsNullOrWhiteSpace(initialPatientName))
            {
                SelectPatientInGrid(initialPatientName);
            }
            else if (patientsTable.Rows.Count > 0)
            {
                patientsTable.CurrentCell = patientsTable.Rows[0].Cells[0];
                TableToPatientSelection();
            }

            CalculateBill();
        }

        private void LoadPatientsGrid(List<PatientModel> patients)
        {
            patientsTable.Rows.Clear();
            foreach (PatientModel p in patients)
            {
                patientsTable.Rows.Add(p.Name, p.Age, p.Disease);
            }
        }

        private void SelectPatientInGrid(string name)
        {
            for (int i = 0; i < patientsTable.Rows.Count; i++)
            {
                string rowName = patientsTable.Rows[i].Cells[0].Value?.ToString();
                if (string.Equals(rowName, name, StringComparison.OrdinalIgnoreCase))
                {
                    patientsTable.ClearSelection();
                    patientsTable.Rows[i].Selected = true;
                    patientsTable.CurrentCell = patientsTable.Rows[i].Cells[0];
                    TableToPatientSelection();
                    return;
                }
            }
        }

        private void TableToPatientSelection()
        {
            if (patientsTable.CurrentCell == null)
            {
                return;
            }

            int index = patientsTable.CurrentCell.RowIndex;
            if (index >= 0 && index < patientsTable.Rows.Count)
            {
                string name = patientsTable.Rows[index].Cells[0].Value?.ToString() ?? string.Empty;
                selectedPatient = patientService.SearchPatient(name);
                if (selectedPatient != null)
                {
                    selectedPatientValueLabel.Text = $"{selectedPatient.Name} (Age: {selectedPatient.Age}, Disease: {selectedPatient.Disease})";
                    billingStatusLabel.Text = string.Empty;
                    CalculateBill();
                }
            }
        }

        private bool TryReadInputs(out int days, out double doctorFee, out double medicineCost)
        {
            days = 0;
            doctorFee = 0;
            medicineCost = 0;
            bool valid = true;

            if (!int.TryParse(daysBox.Text.Trim(), out days) || days < 0)
            {
                daysBox.ForeColor = Color.Red;
                valid = false;
            }
            else
            {
                daysBox.ForeColor = Color.Black;
            }

            if (string.IsNullOrWhiteSpace(doctorFeeBox.Text))
            {
                doctorFee = 0;
                doctorFeeBox.ForeColor = Color.Black;
            }
            else if (!double.TryParse(doctorFeeBox.Text.Trim(), out doctorFee) || doctorFee < 0)
            {
                doctorFeeBox.ForeColor = Color.Red;
                valid = false;
            }
            else
            {
                doctorFeeBox.ForeColor = Color.Black;
            }

            if (string.IsNullOrWhiteSpace(medicineCostBox.Text))
            {
                medicineCost = 0;
                medicineCostBox.ForeColor = Color.Black;
            }
            else if (!double.TryParse(medicineCostBox.Text.Trim(), out medicineCost) || medicineCost < 0)
            {
                medicineCostBox.ForeColor = Color.Red;
                valid = false;
            }
            else
            {
                medicineCostBox.ForeColor = Color.Black;
            }

            return valid;
        }

        private void CalculateBill()
        {
            try
            {
                if (!TryReadInputs(out int days, out double doctorFee, out double medicineCost))
                {
                    roomChargesValueLabel.Text = "0.00";
                    totalBillValueLabel.Text = "0.00";
                    billingStatusLabel.ForeColor = Color.Firebrick;
                    billingStatusLabel.Text = "Please enter valid non-negative numeric values.";
                    return;
                }

                billingStatusLabel.Text = string.Empty;
                double roomCharges = patientService.CalculateRoomCharges(days);
                double totalBill = patientService.CalculateTotalBill(days, doctorFee, medicineCost);

                roomChargesValueLabel.Text = $"{roomCharges:N2}";
                totalBillValueLabel.Text = $"{totalBill:N2}";
            }
            catch (Exception ex)
            {
                Logger.LogException("BillingForm.CalculateBill", ex);
                roomChargesValueLabel.Text = "0.00";
                totalBillValueLabel.Text = "0.00";
            }
        }

        private void BuildReceiptPreview()
        {
            if (selectedPatient == null)
            {
                billingStatusLabel.ForeColor = Color.Firebrick;
                billingStatusLabel.Text = "Please select a patient from the list first.";
                return;
            }

            if (!TryReadInputs(out int days, out double doctorFee, out double medicineCost))
            {
                billingStatusLabel.ForeColor = Color.Firebrick;
                billingStatusLabel.Text = "Fix invalid billing numbers before generating receipt.";
                return;
            }

            double roomCharges = patientService.CalculateRoomCharges(days);
            double totalBill = patientService.CalculateTotalBill(days, doctorFee, medicineCost);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("        HOSPITAL MANAGEMENT SYSTEM        ");
            sb.AppendLine("              PATIENT INVOICE             ");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Date        : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Patient     : {selectedPatient.Name}");
            sb.AppendLine($"Age / Phone : {selectedPatient.Age} / {selectedPatient.PhoneNumber}");
            sb.AppendLine($"Disease     : {selectedPatient.Disease}");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Days Admitted : {days}");
            sb.AppendLine($"Room Charges  : {roomCharges,12:N2}");
            sb.AppendLine($"Doctor Fee    : {doctorFee,12:N2}");
            sb.AppendLine($"Medicine Cost : {medicineCost,12:N2}");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"TOTAL BILL    : {totalBill,12:N2}");
            sb.AppendLine("==========================================");

            receiptBox.Text = sb.ToString();
            billingStatusLabel.ForeColor = Color.SeaGreen;
            billingStatusLabel.Text = "Receipt generated.";
        }

        private void patientSearchBox_TextChanged(object sender, EventArgs e)
        {
            LoadPatientsGrid(patientService.FilterPatients(patientSearchBox.Text));
        }

        private void patientsTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            TableToPatientSelection();
        }

        private void patientsTable_KeyUp(object sender, KeyEventArgs e)
        {
            TableToPatientSelection();
        }

        private void patientsTable_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                daysBox.Focus();
                daysBox.SelectAll();
            }
        }

        private void BillingInput_TextChanged(object sender, EventArgs e)
        {
            CalculateBill();
        }

        private void daysBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                doctorFeeBox.Focus();
                doctorFeeBox.SelectAll();
            }
        }

        private void doctorFeeBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                medicineCostBox.Focus();
                medicineCostBox.SelectAll();
            }
        }

        private void medicineCostBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BuildReceiptPreview();
            }
        }

        private void generateReceiptButton_Click(object sender, EventArgs e)
        {
            BuildReceiptPreview();
        }

        private void saveReceiptButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(receiptBox.Text))
                {
                    BuildReceiptPreview();
                }

                if (selectedPatient == null || string.IsNullOrWhiteSpace(receiptBox.Text))
                {
                    return;
                }

                string billsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bills");
                if (!Directory.Exists(billsDir))
                {
                    Directory.CreateDirectory(billsDir);
                }

                string safeName = string.Join("_", selectedPatient.Name.Split(Path.GetInvalidFileNameChars()));
                string fileName = $"Bill_{safeName}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string fullPath = Path.Combine(billsDir, fileName);

                File.WriteAllText(fullPath, receiptBox.Text);
                Logger.Log($"Saved bill receipt for '{selectedPatient.Name}' to {fullPath}");

                billingStatusLabel.ForeColor = Color.SeaGreen;
                billingStatusLabel.Text = $"Receipt saved: bills\\{fileName}";
            }
            catch (Exception ex)
            {
                Logger.LogException("BillingForm.saveReceiptButton_Click", ex);
                billingStatusLabel.ForeColor = Color.Firebrick;
                billingStatusLabel.Text = "Failed to save receipt file. Check log for details.";
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void totalsPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
