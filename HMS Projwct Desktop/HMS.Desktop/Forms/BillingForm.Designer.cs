namespace HMS.Desktop.Forms
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.leftPanel = new System.Windows.Forms.Panel();
            this.patientsTable = new System.Windows.Forms.DataGridView();
            this.billPatientColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billPatientColAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.billPatientColDisease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.searchPanel = new System.Windows.Forms.Panel();
            this.patientSearchBox = new System.Windows.Forms.TextBox();
            this.selectPatientHeaderLabel = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.closeButton = new System.Windows.Forms.Button();
            this.saveReceiptButton = new System.Windows.Forms.Button();
            this.generateReceiptButton = new System.Windows.Forms.Button();
            this.receiptBox = new System.Windows.Forms.RichTextBox();
            this.receiptPreviewLabel = new System.Windows.Forms.Label();
            this.billingStatusLabel = new System.Windows.Forms.Label();
            this.totalsPanel = new System.Windows.Forms.Panel();
            this.totalBillValueLabel = new System.Windows.Forms.Label();
            this.totalBillTitleLabel = new System.Windows.Forms.Label();
            this.roomChargesValueLabel = new System.Windows.Forms.Label();
            this.roomChargesTitleLabel = new System.Windows.Forms.Label();
            this.medicineCostBox = new System.Windows.Forms.TextBox();
            this.medicineCostLabel = new System.Windows.Forms.Label();
            this.doctorFeeBox = new System.Windows.Forms.TextBox();
            this.doctorFeeLabel = new System.Windows.Forms.Label();
            this.daysBox = new System.Windows.Forms.TextBox();
            this.daysLabel = new System.Windows.Forms.Label();
            this.selectedPatientValueLabel = new System.Windows.Forms.Label();
            this.selectedPatientTitleLabel = new System.Windows.Forms.Label();
            this.billingTitleLabel = new System.Windows.Forms.Label();
            this.leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.patientsTable)).BeginInit();
            this.searchPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.totalsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // leftPanel
            // 
            this.leftPanel.BackColor = System.Drawing.Color.White;
            this.leftPanel.Controls.Add(this.patientsTable);
            this.leftPanel.Controls.Add(this.searchPanel);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Padding = new System.Windows.Forms.Padding(12);
            this.leftPanel.Size = new System.Drawing.Size(370, 561);
            this.leftPanel.TabIndex = 0;
            // 
            // patientsTable
            // 
            this.patientsTable.AllowUserToAddRows = false;
            this.patientsTable.AllowUserToDeleteRows = false;
            this.patientsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.patientsTable.BackgroundColor = System.Drawing.Color.White;
            this.patientsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.patientsTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.billPatientColName,
            this.billPatientColAge,
            this.billPatientColDisease});
            this.patientsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.patientsTable.Location = new System.Drawing.Point(12, 82);
            this.patientsTable.MultiSelect = false;
            this.patientsTable.Name = "patientsTable";
            this.patientsTable.ReadOnly = true;
            this.patientsTable.RowHeadersVisible = false;
            this.patientsTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.patientsTable.Size = new System.Drawing.Size(346, 467);
            this.patientsTable.TabIndex = 1;
            this.patientsTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.patientsTable_CellClick);
            this.patientsTable.KeyDown += new System.Windows.Forms.KeyEventHandler(this.patientsTable_KeyDown);
            this.patientsTable.KeyUp += new System.Windows.Forms.KeyEventHandler(this.patientsTable_KeyUp);
            // 
            // billPatientColName
            // 
            this.billPatientColName.HeaderText = "Patient Name";
            this.billPatientColName.Name = "billPatientColName";
            this.billPatientColName.ReadOnly = true;
            // 
            // billPatientColAge
            // 
            this.billPatientColAge.FillWeight = 45F;
            this.billPatientColAge.HeaderText = "Age";
            this.billPatientColAge.Name = "billPatientColAge";
            this.billPatientColAge.ReadOnly = true;
            // 
            // billPatientColDisease
            // 
            this.billPatientColDisease.HeaderText = "Disease";
            this.billPatientColDisease.Name = "billPatientColDisease";
            this.billPatientColDisease.ReadOnly = true;
            // 
            // searchPanel
            // 
            this.searchPanel.Controls.Add(this.patientSearchBox);
            this.searchPanel.Controls.Add(this.selectPatientHeaderLabel);
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchPanel.Location = new System.Drawing.Point(12, 12);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(346, 70);
            this.searchPanel.TabIndex = 0;
            // 
            // patientSearchBox
            // 
            this.patientSearchBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.patientSearchBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.patientSearchBox.Location = new System.Drawing.Point(0, 34);
            this.patientSearchBox.Name = "patientSearchBox";
            this.patientSearchBox.Size = new System.Drawing.Size(346, 25);
            this.patientSearchBox.TabIndex = 1;
            this.patientSearchBox.TextChanged += new System.EventHandler(this.patientSearchBox_TextChanged);
            // 
            // selectPatientHeaderLabel
            // 
            this.selectPatientHeaderLabel.AutoSize = true;
            this.selectPatientHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.selectPatientHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(92)))));
            this.selectPatientHeaderLabel.Location = new System.Drawing.Point(0, 4);
            this.selectPatientHeaderLabel.Name = "selectPatientHeaderLabel";
            this.selectPatientHeaderLabel.Size = new System.Drawing.Size(202, 21);
            this.selectPatientHeaderLabel.TabIndex = 0;
            this.selectPatientHeaderLabel.Text = "Select Patient (or Search)";
            // 
            // rightPanel
            // 
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.rightPanel.Controls.Add(this.closeButton);
            this.rightPanel.Controls.Add(this.saveReceiptButton);
            this.rightPanel.Controls.Add(this.generateReceiptButton);
            this.rightPanel.Controls.Add(this.receiptBox);
            this.rightPanel.Controls.Add(this.receiptPreviewLabel);
            this.rightPanel.Controls.Add(this.billingStatusLabel);
            this.rightPanel.Controls.Add(this.totalsPanel);
            this.rightPanel.Controls.Add(this.medicineCostBox);
            this.rightPanel.Controls.Add(this.medicineCostLabel);
            this.rightPanel.Controls.Add(this.doctorFeeBox);
            this.rightPanel.Controls.Add(this.doctorFeeLabel);
            this.rightPanel.Controls.Add(this.daysBox);
            this.rightPanel.Controls.Add(this.daysLabel);
            this.rightPanel.Controls.Add(this.selectedPatientValueLabel);
            this.rightPanel.Controls.Add(this.selectedPatientTitleLabel);
            this.rightPanel.Controls.Add(this.billingTitleLabel);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(370, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Padding = new System.Windows.Forms.Padding(20);
            this.rightPanel.Size = new System.Drawing.Size(514, 561);
            this.rightPanel.TabIndex = 1;
            // 
            // closeButton
            // 
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(234)))), ((int)(((byte)(240)))));
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.closeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.closeButton.Location = new System.Drawing.Point(384, 504);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(106, 36);
            this.closeButton.TabIndex = 15;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // saveReceiptButton
            // 
            this.saveReceiptButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.saveReceiptButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.saveReceiptButton.FlatAppearance.BorderSize = 0;
            this.saveReceiptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveReceiptButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.saveReceiptButton.ForeColor = System.Drawing.Color.White;
            this.saveReceiptButton.Location = new System.Drawing.Point(198, 504);
            this.saveReceiptButton.Name = "saveReceiptButton";
            this.saveReceiptButton.Size = new System.Drawing.Size(166, 36);
            this.saveReceiptButton.TabIndex = 14;
            this.saveReceiptButton.Text = "Save Receipt to File";
            this.saveReceiptButton.UseVisualStyleBackColor = false;
            this.saveReceiptButton.Click += new System.EventHandler(this.saveReceiptButton_Click);
            // 
            // generateReceiptButton
            // 
            this.generateReceiptButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.generateReceiptButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(157)))), ((int)(((byte)(143)))));
            this.generateReceiptButton.FlatAppearance.BorderSize = 0;
            this.generateReceiptButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.generateReceiptButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.generateReceiptButton.ForeColor = System.Drawing.Color.White;
            this.generateReceiptButton.Location = new System.Drawing.Point(22, 504);
            this.generateReceiptButton.Name = "generateReceiptButton";
            this.generateReceiptButton.Size = new System.Drawing.Size(166, 36);
            this.generateReceiptButton.TabIndex = 13;
            this.generateReceiptButton.Text = "Generate Receipt";
            this.generateReceiptButton.UseVisualStyleBackColor = false;
            this.generateReceiptButton.Click += new System.EventHandler(this.generateReceiptButton_Click);
            // 
            // receiptBox
            // 
            this.receiptBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.receiptBox.BackColor = System.Drawing.Color.White;
            this.receiptBox.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.receiptBox.Location = new System.Drawing.Point(22, 342);
            this.receiptBox.Name = "receiptBox";
            this.receiptBox.ReadOnly = true;
            this.receiptBox.Size = new System.Drawing.Size(468, 148);
            this.receiptBox.TabIndex = 12;
            this.receiptBox.Text = "";
            // 
            // receiptPreviewLabel
            // 
            this.receiptPreviewLabel.AutoSize = true;
            this.receiptPreviewLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.receiptPreviewLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(72)))));
            this.receiptPreviewLabel.Location = new System.Drawing.Point(20, 318);
            this.receiptPreviewLabel.Name = "receiptPreviewLabel";
            this.receiptPreviewLabel.Size = new System.Drawing.Size(105, 17);
            this.receiptPreviewLabel.TabIndex = 11;
            this.receiptPreviewLabel.Text = "Receipt Preview";
            // 
            // billingStatusLabel
            // 
            this.billingStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.billingStatusLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.billingStatusLabel.Location = new System.Drawing.Point(20, 290);
            this.billingStatusLabel.Name = "billingStatusLabel";
            this.billingStatusLabel.Size = new System.Drawing.Size(470, 22);
            this.billingStatusLabel.TabIndex = 10;
            // 
            // totalsPanel
            // 
            this.totalsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.totalsPanel.BackColor = System.Drawing.Color.White;
            this.totalsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.totalsPanel.Controls.Add(this.totalBillValueLabel);
            this.totalsPanel.Controls.Add(this.totalBillTitleLabel);
            this.totalsPanel.Controls.Add(this.roomChargesValueLabel);
            this.totalsPanel.Controls.Add(this.roomChargesTitleLabel);
            this.totalsPanel.Location = new System.Drawing.Point(22, 206);
            this.totalsPanel.Name = "totalsPanel";
            this.totalsPanel.Size = new System.Drawing.Size(468, 76);
            this.totalsPanel.TabIndex = 9;
            this.totalsPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.totalsPanel_Paint);
            // 
            // totalBillValueLabel
            // 
            this.totalBillValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.totalBillValueLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.totalBillValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(92)))));
            this.totalBillValueLabel.Location = new System.Drawing.Point(254, 40);
            this.totalBillValueLabel.Name = "totalBillValueLabel";
            this.totalBillValueLabel.Size = new System.Drawing.Size(198, 28);
            this.totalBillValueLabel.TabIndex = 3;
            this.totalBillValueLabel.Text = "0.00";
            this.totalBillValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // totalBillTitleLabel
            // 
            this.totalBillTitleLabel.AutoSize = true;
            this.totalBillTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.totalBillTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.totalBillTitleLabel.Location = new System.Drawing.Point(14, 42);
            this.totalBillTitleLabel.Name = "totalBillTitleLabel";
            this.totalBillTitleLabel.Size = new System.Drawing.Size(81, 21);
            this.totalBillTitleLabel.TabIndex = 2;
            this.totalBillTitleLabel.Text = "Total Bill:";
            // 
            // roomChargesValueLabel
            // 
            this.roomChargesValueLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.roomChargesValueLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.roomChargesValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.roomChargesValueLabel.Location = new System.Drawing.Point(254, 12);
            this.roomChargesValueLabel.Name = "roomChargesValueLabel";
            this.roomChargesValueLabel.Size = new System.Drawing.Size(198, 22);
            this.roomChargesValueLabel.TabIndex = 1;
            this.roomChargesValueLabel.Text = "0.00";
            this.roomChargesValueLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // roomChargesTitleLabel
            // 
            this.roomChargesTitleLabel.AutoSize = true;
            this.roomChargesTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roomChargesTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.roomChargesTitleLabel.Location = new System.Drawing.Point(14, 12);
            this.roomChargesTitleLabel.Name = "roomChargesTitleLabel";
            this.roomChargesTitleLabel.Size = new System.Drawing.Size(184, 19);
            this.roomChargesTitleLabel.TabIndex = 0;
            this.roomChargesTitleLabel.Text = "Room Charges (2,000 / day):";
            // 
            // medicineCostBox
            // 
            this.medicineCostBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.medicineCostBox.Location = new System.Drawing.Point(340, 162);
            this.medicineCostBox.Name = "medicineCostBox";
            this.medicineCostBox.Size = new System.Drawing.Size(150, 26);
            this.medicineCostBox.TabIndex = 8;
            this.medicineCostBox.Text = "0";
            this.medicineCostBox.TextChanged += new System.EventHandler(this.BillingInput_TextChanged);
            this.medicineCostBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.medicineCostBox_KeyUp);
            // 
            // medicineCostLabel
            // 
            this.medicineCostLabel.AutoSize = true;
            this.medicineCostLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.medicineCostLabel.Location = new System.Drawing.Point(338, 138);
            this.medicineCostLabel.Name = "medicineCostLabel";
            this.medicineCostLabel.Size = new System.Drawing.Size(91, 17);
            this.medicineCostLabel.TabIndex = 7;
            this.medicineCostLabel.Text = "Medicine Cost";
            // 
            // doctorFeeBox
            // 
            this.doctorFeeBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.doctorFeeBox.Location = new System.Drawing.Point(180, 162);
            this.doctorFeeBox.Name = "doctorFeeBox";
            this.doctorFeeBox.Size = new System.Drawing.Size(148, 26);
            this.doctorFeeBox.TabIndex = 6;
            this.doctorFeeBox.Text = "0";
            this.doctorFeeBox.TextChanged += new System.EventHandler(this.BillingInput_TextChanged);
            this.doctorFeeBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.doctorFeeBox_KeyUp);
            // 
            // doctorFeeLabel
            // 
            this.doctorFeeLabel.AutoSize = true;
            this.doctorFeeLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.doctorFeeLabel.Location = new System.Drawing.Point(178, 138);
            this.doctorFeeLabel.Name = "doctorFeeLabel";
            this.doctorFeeLabel.Size = new System.Drawing.Size(72, 17);
            this.doctorFeeLabel.TabIndex = 5;
            this.doctorFeeLabel.Text = "Doctor Fee";
            // 
            // daysBox
            // 
            this.daysBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.daysBox.Location = new System.Drawing.Point(22, 162);
            this.daysBox.Name = "daysBox";
            this.daysBox.Size = new System.Drawing.Size(146, 26);
            this.daysBox.TabIndex = 4;
            this.daysBox.Text = "1";
            this.daysBox.TextChanged += new System.EventHandler(this.BillingInput_TextChanged);
            this.daysBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.daysBox_KeyUp);
            // 
            // daysLabel
            // 
            this.daysLabel.AutoSize = true;
            this.daysLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.daysLabel.Location = new System.Drawing.Point(20, 138);
            this.daysLabel.Name = "daysLabel";
            this.daysLabel.Size = new System.Drawing.Size(104, 17);
            this.daysLabel.TabIndex = 3;
            this.daysLabel.Text = "Number of Days";
            // 
            // selectedPatientValueLabel
            // 
            this.selectedPatientValueLabel.AutoSize = true;
            this.selectedPatientValueLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.selectedPatientValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(157)))), ((int)(((byte)(143)))));
            this.selectedPatientValueLabel.Location = new System.Drawing.Point(20, 96);
            this.selectedPatientValueLabel.Name = "selectedPatientValueLabel";
            this.selectedPatientValueLabel.Size = new System.Drawing.Size(157, 20);
            this.selectedPatientValueLabel.TabIndex = 2;
            this.selectedPatientValueLabel.Text = "(No patient selected)";
            // 
            // selectedPatientTitleLabel
            // 
            this.selectedPatientTitleLabel.AutoSize = true;
            this.selectedPatientTitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.selectedPatientTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(108)))), ((int)(((byte)(123)))));
            this.selectedPatientTitleLabel.Location = new System.Drawing.Point(20, 72);
            this.selectedPatientTitleLabel.Name = "selectedPatientTitleLabel";
            this.selectedPatientTitleLabel.Size = new System.Drawing.Size(100, 17);
            this.selectedPatientTitleLabel.TabIndex = 1;
            this.selectedPatientTitleLabel.Text = "Selected Patient";
            // 
            // billingTitleLabel
            // 
            this.billingTitleLabel.AutoSize = true;
            this.billingTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.billingTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(76)))), ((int)(((byte)(92)))));
            this.billingTitleLabel.Location = new System.Drawing.Point(18, 22);
            this.billingTitleLabel.Name = "billingTitleLabel";
            this.billingTitleLabel.Size = new System.Drawing.Size(205, 30);
            this.billingTitleLabel.TabIndex = 0;
            this.billingTitleLabel.Text = "Patient Bill Invoice";
            // 
            // BillingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "BillingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Patient Billing - HMS";
            this.Load += new System.EventHandler(this.BillingForm_Load);
            this.leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.patientsTable)).EndInit();
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.rightPanel.ResumeLayout(false);
            this.rightPanel.PerformLayout();
            this.totalsPanel.ResumeLayout(false);
            this.totalsPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel leftPanel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label selectPatientHeaderLabel;
        private System.Windows.Forms.TextBox patientSearchBox;
        private System.Windows.Forms.DataGridView patientsTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn billPatientColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn billPatientColAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn billPatientColDisease;
        private System.Windows.Forms.Panel rightPanel;
        private System.Windows.Forms.Label billingTitleLabel;
        private System.Windows.Forms.Label selectedPatientTitleLabel;
        private System.Windows.Forms.Label selectedPatientValueLabel;
        private System.Windows.Forms.Label daysLabel;
        private System.Windows.Forms.TextBox daysBox;
        private System.Windows.Forms.Label doctorFeeLabel;
        private System.Windows.Forms.TextBox doctorFeeBox;
        private System.Windows.Forms.Label medicineCostLabel;
        private System.Windows.Forms.TextBox medicineCostBox;
        private System.Windows.Forms.Panel totalsPanel;
        private System.Windows.Forms.Label roomChargesTitleLabel;
        private System.Windows.Forms.Label roomChargesValueLabel;
        private System.Windows.Forms.Label totalBillTitleLabel;
        private System.Windows.Forms.Label totalBillValueLabel;
        private System.Windows.Forms.Label billingStatusLabel;
        private System.Windows.Forms.Label receiptPreviewLabel;
        private System.Windows.Forms.RichTextBox receiptBox;
        private System.Windows.Forms.Button generateReceiptButton;
        private System.Windows.Forms.Button saveReceiptButton;
        private System.Windows.Forms.Button closeButton;
    }
}
