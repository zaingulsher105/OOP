namespace HMS.Desktop.Forms
{
    partial class AdminDashboardForm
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
            this.adminMenuStrip = new System.Windows.Forms.MenuStrip();
            this.navigationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.patientsTabMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.doctorsTabMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.billingMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logoutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortPatientsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sortDoctorsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refreshMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topHeaderPanel = new System.Windows.Forms.Panel();
            this.logoutButton = new System.Windows.Forms.Button();
            this.totalDoctorsLabel = new System.Windows.Forms.Label();
            this.totalPatientsLabel = new System.Windows.Forms.Label();
            this.dashboardTitleLabel = new System.Windows.Forms.Label();
            this.managementTabControl = new System.Windows.Forms.TabControl();
            this.patientsTabPage = new System.Windows.Forms.TabPage();
            this.patientsTable = new System.Windows.Forms.DataGridView();
            this.patientColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientColAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientColAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientColPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientColDisease = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patientToolbarPanel = new System.Windows.Forms.Panel();
            this.openBillingButton = new System.Windows.Forms.Button();
            this.sortPatientsButton = new System.Windows.Forms.Button();
            this.patientSearchBox = new System.Windows.Forms.TextBox();
            this.patientSearchLabel = new System.Windows.Forms.Label();
            this.patientEditorPanel = new System.Windows.Forms.Panel();
            this.patientStatusLabel = new System.Windows.Forms.Label();
            this.clearPatientButton = new System.Windows.Forms.Button();
            this.deletePatientButton = new System.Windows.Forms.Button();
            this.updatePatientButton = new System.Windows.Forms.Button();
            this.addPatientButton = new System.Windows.Forms.Button();
            this.pDiseaseBox = new System.Windows.Forms.TextBox();
            this.pDiseaseLabel = new System.Windows.Forms.Label();
            this.pPhoneBox = new System.Windows.Forms.TextBox();
            this.pPhoneLabel = new System.Windows.Forms.Label();
            this.pAddressBox = new System.Windows.Forms.TextBox();
            this.pAddressLabel = new System.Windows.Forms.Label();
            this.pAgeBox = new System.Windows.Forms.TextBox();
            this.pAgeLabel = new System.Windows.Forms.Label();
            this.pNameBox = new System.Windows.Forms.TextBox();
            this.pNameLabel = new System.Windows.Forms.Label();
            this.patientFormTitleLabel = new System.Windows.Forms.Label();
            this.doctorsTabPage = new System.Windows.Forms.TabPage();
            this.doctorsTable = new System.Windows.Forms.DataGridView();
            this.doctorColName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doctorColAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doctorColAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doctorColPhone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doctorColSpec = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.doctorToolbarPanel = new System.Windows.Forms.Panel();
            this.sortDoctorsButton = new System.Windows.Forms.Button();
            this.doctorSearchBox = new System.Windows.Forms.TextBox();
            this.doctorSearchLabel = new System.Windows.Forms.Label();
            this.doctorEditorPanel = new System.Windows.Forms.Panel();
            this.doctorStatusLabel = new System.Windows.Forms.Label();
            this.clearDoctorButton = new System.Windows.Forms.Button();
            this.deleteDoctorButton = new System.Windows.Forms.Button();
            this.updateDoctorButton = new System.Windows.Forms.Button();
            this.addDoctorButton = new System.Windows.Forms.Button();
            this.dSpecBox = new System.Windows.Forms.TextBox();
            this.dSpecLabel = new System.Windows.Forms.Label();
            this.dPhoneBox = new System.Windows.Forms.TextBox();
            this.dPhoneLabel = new System.Windows.Forms.Label();
            this.dAddressBox = new System.Windows.Forms.TextBox();
            this.dAddressLabel = new System.Windows.Forms.Label();
            this.dAgeBox = new System.Windows.Forms.TextBox();
            this.dAgeLabel = new System.Windows.Forms.Label();
            this.dNameBox = new System.Windows.Forms.TextBox();
            this.dNameLabel = new System.Windows.Forms.Label();
            this.doctorFormTitleLabel = new System.Windows.Forms.Label();
            this.adminMenuStrip.SuspendLayout();
            this.topHeaderPanel.SuspendLayout();
            this.managementTabControl.SuspendLayout();
            this.patientsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.patientsTable)).BeginInit();
            this.patientToolbarPanel.SuspendLayout();
            this.patientEditorPanel.SuspendLayout();
            this.doctorsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.doctorsTable)).BeginInit();
            this.doctorToolbarPanel.SuspendLayout();
            this.doctorEditorPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // adminMenuStrip
            // 
            this.adminMenuStrip.BackColor = System.Drawing.Color.White;
            this.adminMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.adminMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.navigationToolStripMenuItem,
            this.actionsToolStripMenuItem});
            this.adminMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.adminMenuStrip.Name = "adminMenuStrip";
            this.adminMenuStrip.Size = new System.Drawing.Size(1024, 26);
            this.adminMenuStrip.TabIndex = 0;
            // 
            // navigationToolStripMenuItem
            // 
            this.navigationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.patientsTabMenuItem,
            this.doctorsTabMenuItem,
            this.billingMenuItem,
            this.logoutMenuItem});
            this.navigationToolStripMenuItem.Name = "navigationToolStripMenuItem";
            this.navigationToolStripMenuItem.Size = new System.Drawing.Size(81, 22);
            this.navigationToolStripMenuItem.Text = "Navigation";
            // 
            // patientsTabMenuItem
            // 
            this.patientsTabMenuItem.Name = "patientsTabMenuItem";
            this.patientsTabMenuItem.Size = new System.Drawing.Size(180, 22);
            this.patientsTabMenuItem.Text = "Patients";
            this.patientsTabMenuItem.Click += new System.EventHandler(this.patientsTabMenuItem_Click);
            // 
            // doctorsTabMenuItem
            // 
            this.doctorsTabMenuItem.Name = "doctorsTabMenuItem";
            this.doctorsTabMenuItem.Size = new System.Drawing.Size(180, 22);
            this.doctorsTabMenuItem.Text = "Doctors";
            this.doctorsTabMenuItem.Click += new System.EventHandler(this.doctorsTabMenuItem_Click);
            // 
            // billingMenuItem
            // 
            this.billingMenuItem.Name = "billingMenuItem";
            this.billingMenuItem.Size = new System.Drawing.Size(180, 22);
            this.billingMenuItem.Text = "Generate Bill";
            this.billingMenuItem.Click += new System.EventHandler(this.billingMenuItem_Click);
            // 
            // logoutMenuItem
            // 
            this.logoutMenuItem.Name = "logoutMenuItem";
            this.logoutMenuItem.Size = new System.Drawing.Size(180, 22);
            this.logoutMenuItem.Text = "Logout";
            this.logoutMenuItem.Click += new System.EventHandler(this.logoutMenuItem_Click);
            // 
            // actionsToolStripMenuItem
            // 
            this.actionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sortPatientsMenuItem,
            this.sortDoctorsMenuItem,
            this.refreshMenuItem});
            this.actionsToolStripMenuItem.Name = "actionsToolStripMenuItem";
            this.actionsToolStripMenuItem.Size = new System.Drawing.Size(60, 22);
            this.actionsToolStripMenuItem.Text = "Actions";
            // 
            // sortPatientsMenuItem
            // 
            this.sortPatientsMenuItem.Name = "sortPatientsMenuItem";
            this.sortPatientsMenuItem.Size = new System.Drawing.Size(196, 22);
            this.sortPatientsMenuItem.Text = "Sort Patients by Name";
            this.sortPatientsMenuItem.Click += new System.EventHandler(this.sortPatientsMenuItem_Click);
            // 
            // sortDoctorsMenuItem
            // 
            this.sortDoctorsMenuItem.Name = "sortDoctorsMenuItem";
            this.sortDoctorsMenuItem.Size = new System.Drawing.Size(196, 22);
            this.sortDoctorsMenuItem.Text = "Sort Doctors by Name";
            this.sortDoctorsMenuItem.Click += new System.EventHandler(this.sortDoctorsMenuItem_Click);
            // 
            // refreshMenuItem
            // 
            this.refreshMenuItem.Name = "refreshMenuItem";
            this.refreshMenuItem.Size = new System.Drawing.Size(196, 22);
            this.refreshMenuItem.Text = "Refresh Data";
            this.refreshMenuItem.Click += new System.EventHandler(this.refreshMenuItem_Click);
            // 
            // topHeaderPanel
            // 
            this.topHeaderPanel.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.topHeaderPanel.Controls.Add(this.logoutButton);
            this.topHeaderPanel.Controls.Add(this.totalDoctorsLabel);
            this.topHeaderPanel.Controls.Add(this.totalPatientsLabel);
            this.topHeaderPanel.Controls.Add(this.dashboardTitleLabel);
            this.topHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topHeaderPanel.Location = new System.Drawing.Point(0, 26);
            this.topHeaderPanel.Name = "topHeaderPanel";
            this.topHeaderPanel.Size = new System.Drawing.Size(1024, 68);
            this.topHeaderPanel.TabIndex = 1;
            // 
            // logoutButton
            // 
            this.logoutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(224, 242, 245);
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.logoutButton.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.logoutButton.Location = new System.Drawing.Point(910, 18);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(92, 32);
            this.logoutButton.TabIndex = 3;
            this.logoutButton.Text = "Logout";
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // totalDoctorsLabel
            // 
            this.totalDoctorsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.totalDoctorsLabel.AutoSize = true;
            this.totalDoctorsLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.totalDoctorsLabel.ForeColor = System.Drawing.Color.FromArgb(212, 234, 240);
            this.totalDoctorsLabel.Location = new System.Drawing.Point(752, 24);
            this.totalDoctorsLabel.Name = "totalDoctorsLabel";
            this.totalDoctorsLabel.Size = new System.Drawing.Size(124, 19);
            this.totalDoctorsLabel.TabIndex = 2;
            this.totalDoctorsLabel.Text = "Total Doctors: 0";
            // 
            // totalPatientsLabel
            // 
            this.totalPatientsLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.totalPatientsLabel.AutoSize = true;
            this.totalPatientsLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.totalPatientsLabel.ForeColor = System.Drawing.Color.FromArgb(212, 234, 240);
            this.totalPatientsLabel.Location = new System.Drawing.Point(598, 24);
            this.totalPatientsLabel.Name = "totalPatientsLabel";
            this.totalPatientsLabel.Size = new System.Drawing.Size(126, 19);
            this.totalPatientsLabel.TabIndex = 1;
            this.totalPatientsLabel.Text = "Total Patients: 0";
            // 
            // dashboardTitleLabel
            // 
            this.dashboardTitleLabel.AutoSize = true;
            this.dashboardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.dashboardTitleLabel.ForeColor = System.Drawing.Color.White;
            this.dashboardTitleLabel.Location = new System.Drawing.Point(20, 18);
            this.dashboardTitleLabel.Name = "dashboardTitleLabel";
            this.dashboardTitleLabel.Size = new System.Drawing.Size(256, 30);
            this.dashboardTitleLabel.TabIndex = 0;
            this.dashboardTitleLabel.Text = "HMS Admin Dashboard";
            // 
            // managementTabControl
            // 
            this.managementTabControl.Controls.Add(this.patientsTabPage);
            this.managementTabControl.Controls.Add(this.doctorsTabPage);
            this.managementTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.managementTabControl.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.managementTabControl.Location = new System.Drawing.Point(0, 94);
            this.managementTabControl.Name = "managementTabControl";
            this.managementTabControl.SelectedIndex = 0;
            this.managementTabControl.Size = new System.Drawing.Size(1024, 547);
            this.managementTabControl.TabIndex = 2;
            // 
            // patientsTabPage
            // 
            this.patientsTabPage.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this.patientsTabPage.Controls.Add(this.patientsTable);
            this.patientsTabPage.Controls.Add(this.patientToolbarPanel);
            this.patientsTabPage.Controls.Add(this.patientEditorPanel);
            this.patientsTabPage.Location = new System.Drawing.Point(4, 26);
            this.patientsTabPage.Name = "patientsTabPage";
            this.patientsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.patientsTabPage.Size = new System.Drawing.Size(1016, 517);
            this.patientsTabPage.TabIndex = 0;
            this.patientsTabPage.Text = "Patients Management";
            // 
            // patientsTable
            // 
            this.patientsTable.AllowUserToAddRows = false;
            this.patientsTable.AllowUserToDeleteRows = false;
            this.patientsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.patientsTable.BackgroundColor = System.Drawing.Color.White;
            this.patientsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.patientsTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.patientColName,
            this.patientColAge,
            this.patientColAddress,
            this.patientColPhone,
            this.patientColDisease});
            this.patientsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.patientsTable.Location = new System.Drawing.Point(12, 68);
            this.patientsTable.MultiSelect = false;
            this.patientsTable.Name = "patientsTable";
            this.patientsTable.ReadOnly = true;
            this.patientsTable.RowHeadersVisible = false;
            this.patientsTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.patientsTable.Size = new System.Drawing.Size(672, 437);
            this.patientsTable.TabIndex = 1;
            this.patientsTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.patientsTable_CellClick);
            this.patientsTable.KeyDown += new System.Windows.Forms.KeyEventHandler(this.patientsTable_KeyDown);
            this.patientsTable.KeyUp += new System.Windows.Forms.KeyEventHandler(this.patientsTable_KeyUp);
            // 
            // patientColName
            // 
            this.patientColName.HeaderText = "Name";
            this.patientColName.Name = "patientColName";
            this.patientColName.ReadOnly = true;
            // 
            // patientColAge
            // 
            this.patientColAge.FillWeight = 45F;
            this.patientColAge.HeaderText = "Age";
            this.patientColAge.Name = "patientColAge";
            this.patientColAge.ReadOnly = true;
            // 
            // patientColAddress
            // 
            this.patientColAddress.HeaderText = "Address";
            this.patientColAddress.Name = "patientColAddress";
            this.patientColAddress.ReadOnly = true;
            // 
            // patientColPhone
            // 
            this.patientColPhone.HeaderText = "Phone";
            this.patientColPhone.Name = "patientColPhone";
            this.patientColPhone.ReadOnly = true;
            // 
            // patientColDisease
            // 
            this.patientColDisease.HeaderText = "Disease";
            this.patientColDisease.Name = "patientColDisease";
            this.patientColDisease.ReadOnly = true;
            // 
            // patientToolbarPanel
            // 
            this.patientToolbarPanel.BackColor = System.Drawing.Color.White;
            this.patientToolbarPanel.Controls.Add(this.openBillingButton);
            this.patientToolbarPanel.Controls.Add(this.sortPatientsButton);
            this.patientToolbarPanel.Controls.Add(this.patientSearchBox);
            this.patientToolbarPanel.Controls.Add(this.patientSearchLabel);
            this.patientToolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.patientToolbarPanel.Location = new System.Drawing.Point(12, 12);
            this.patientToolbarPanel.Name = "patientToolbarPanel";
            this.patientToolbarPanel.Size = new System.Drawing.Size(672, 56);
            this.patientToolbarPanel.TabIndex = 0;
            // 
            // openBillingButton
            // 
            this.openBillingButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.openBillingButton.BackColor = System.Drawing.Color.FromArgb(42, 157, 143);
            this.openBillingButton.FlatAppearance.BorderSize = 0;
            this.openBillingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openBillingButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.openBillingButton.ForeColor = System.Drawing.Color.White;
            this.openBillingButton.Location = new System.Drawing.Point(536, 12);
            this.openBillingButton.Name = "openBillingButton";
            this.openBillingButton.Size = new System.Drawing.Size(124, 32);
            this.openBillingButton.TabIndex = 3;
            this.openBillingButton.Text = "Generate Bill";
            this.openBillingButton.UseVisualStyleBackColor = false;
            this.openBillingButton.Click += new System.EventHandler(this.openBillingButton_Click);
            // 
            // sortPatientsButton
            // 
            this.sortPatientsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sortPatientsButton.BackColor = System.Drawing.Color.FromArgb(29, 53, 87);
            this.sortPatientsButton.FlatAppearance.BorderSize = 0;
            this.sortPatientsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sortPatientsButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.sortPatientsButton.ForeColor = System.Drawing.Color.White;
            this.sortPatientsButton.Location = new System.Drawing.Point(414, 12);
            this.sortPatientsButton.Name = "sortPatientsButton";
            this.sortPatientsButton.Size = new System.Drawing.Size(112, 32);
            this.sortPatientsButton.TabIndex = 2;
            this.sortPatientsButton.Text = "Sort A-Z";
            this.sortPatientsButton.UseVisualStyleBackColor = false;
            this.sortPatientsButton.Click += new System.EventHandler(this.sortPatientsButton_Click);
            // 
            // patientSearchBox
            // 
            this.patientSearchBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.patientSearchBox.Location = new System.Drawing.Point(74, 15);
            this.patientSearchBox.Name = "patientSearchBox";
            this.patientSearchBox.Size = new System.Drawing.Size(326, 25);
            this.patientSearchBox.TabIndex = 1;
            this.patientSearchBox.TextChanged += new System.EventHandler(this.patientSearchBox_TextChanged);
            // 
            // patientSearchLabel
            // 
            this.patientSearchLabel.AutoSize = true;
            this.patientSearchLabel.Location = new System.Drawing.Point(14, 18);
            this.patientSearchLabel.Name = "patientSearchLabel";
            this.patientSearchLabel.Size = new System.Drawing.Size(54, 19);
            this.patientSearchLabel.TabIndex = 0;
            this.patientSearchLabel.Text = "Search:";
            // 
            // patientEditorPanel
            // 
            this.patientEditorPanel.BackColor = System.Drawing.Color.White;
            this.patientEditorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.patientEditorPanel.Controls.Add(this.patientStatusLabel);
            this.patientEditorPanel.Controls.Add(this.clearPatientButton);
            this.patientEditorPanel.Controls.Add(this.deletePatientButton);
            this.patientEditorPanel.Controls.Add(this.updatePatientButton);
            this.patientEditorPanel.Controls.Add(this.addPatientButton);
            this.patientEditorPanel.Controls.Add(this.pDiseaseBox);
            this.patientEditorPanel.Controls.Add(this.pDiseaseLabel);
            this.patientEditorPanel.Controls.Add(this.pPhoneBox);
            this.patientEditorPanel.Controls.Add(this.pPhoneLabel);
            this.patientEditorPanel.Controls.Add(this.pAddressBox);
            this.patientEditorPanel.Controls.Add(this.pAddressLabel);
            this.patientEditorPanel.Controls.Add(this.pAgeBox);
            this.patientEditorPanel.Controls.Add(this.pAgeLabel);
            this.patientEditorPanel.Controls.Add(this.pNameBox);
            this.patientEditorPanel.Controls.Add(this.pNameLabel);
            this.patientEditorPanel.Controls.Add(this.patientFormTitleLabel);
            this.patientEditorPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.patientEditorPanel.Location = new System.Drawing.Point(684, 12);
            this.patientEditorPanel.Name = "patientEditorPanel";
            this.patientEditorPanel.Padding = new System.Windows.Forms.Padding(16);
            this.patientEditorPanel.Size = new System.Drawing.Size(320, 493);
            this.patientEditorPanel.TabIndex = 2;
            // 
            // patientStatusLabel
            // 
            this.patientStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.patientStatusLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.patientStatusLabel.Location = new System.Drawing.Point(18, 434);
            this.patientStatusLabel.Name = "patientStatusLabel";
            this.patientStatusLabel.Size = new System.Drawing.Size(282, 42);
            this.patientStatusLabel.TabIndex = 15;
            // 
            // clearPatientButton
            // 
            this.clearPatientButton.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
            this.clearPatientButton.FlatAppearance.BorderSize = 0;
            this.clearPatientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearPatientButton.Location = new System.Drawing.Point(166, 386);
            this.clearPatientButton.Name = "clearPatientButton";
            this.clearPatientButton.Size = new System.Drawing.Size(134, 34);
            this.clearPatientButton.TabIndex = 14;
            this.clearPatientButton.Text = "Clear Fields";
            this.clearPatientButton.UseVisualStyleBackColor = false;
            this.clearPatientButton.Click += new System.EventHandler(this.clearPatientButton_Click);
            // 
            // deletePatientButton
            // 
            this.deletePatientButton.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.deletePatientButton.FlatAppearance.BorderSize = 0;
            this.deletePatientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deletePatientButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.deletePatientButton.ForeColor = System.Drawing.Color.White;
            this.deletePatientButton.Location = new System.Drawing.Point(20, 386);
            this.deletePatientButton.Name = "deletePatientButton";
            this.deletePatientButton.Size = new System.Drawing.Size(136, 34);
            this.deletePatientButton.TabIndex = 13;
            this.deletePatientButton.Text = "Delete Patient";
            this.deletePatientButton.UseVisualStyleBackColor = false;
            this.deletePatientButton.Click += new System.EventHandler(this.deletePatientButton_Click);
            // 
            // updatePatientButton
            // 
            this.updatePatientButton.BackColor = System.Drawing.Color.FromArgb(29, 53, 87);
            this.updatePatientButton.FlatAppearance.BorderSize = 0;
            this.updatePatientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updatePatientButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.updatePatientButton.ForeColor = System.Drawing.Color.White;
            this.updatePatientButton.Location = new System.Drawing.Point(166, 342);
            this.updatePatientButton.Name = "updatePatientButton";
            this.updatePatientButton.Size = new System.Drawing.Size(134, 34);
            this.updatePatientButton.TabIndex = 12;
            this.updatePatientButton.Text = "Update Patient";
            this.updatePatientButton.UseVisualStyleBackColor = false;
            this.updatePatientButton.Click += new System.EventHandler(this.updatePatientButton_Click);
            // 
            // addPatientButton
            // 
            this.addPatientButton.BackColor = System.Drawing.Color.FromArgb(42, 157, 143);
            this.addPatientButton.FlatAppearance.BorderSize = 0;
            this.addPatientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addPatientButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.addPatientButton.ForeColor = System.Drawing.Color.White;
            this.addPatientButton.Location = new System.Drawing.Point(20, 342);
            this.addPatientButton.Name = "addPatientButton";
            this.addPatientButton.Size = new System.Drawing.Size(136, 34);
            this.addPatientButton.TabIndex = 11;
            this.addPatientButton.Text = "Add Patient";
            this.addPatientButton.UseVisualStyleBackColor = false;
            this.addPatientButton.Click += new System.EventHandler(this.addPatientButton_Click);
            // 
            // pDiseaseBox
            // 
            this.pDiseaseBox.Location = new System.Drawing.Point(20, 298);
            this.pDiseaseBox.Name = "pDiseaseBox";
            this.pDiseaseBox.Size = new System.Drawing.Size(280, 25);
            this.pDiseaseBox.TabIndex = 10;
            this.pDiseaseBox.TextChanged += new System.EventHandler(this.PatientField_TextChanged);
            // 
            // pDiseaseLabel
            // 
            this.pDiseaseLabel.AutoSize = true;
            this.pDiseaseLabel.Location = new System.Drawing.Point(18, 276);
            this.pDiseaseLabel.Name = "pDiseaseLabel";
            this.pDiseaseLabel.Size = new System.Drawing.Size(54, 19);
            this.pDiseaseLabel.TabIndex = 9;
            this.pDiseaseLabel.Text = "Disease";
            // 
            // pPhoneBox
            // 
            this.pPhoneBox.Location = new System.Drawing.Point(20, 244);
            this.pPhoneBox.Name = "pPhoneBox";
            this.pPhoneBox.Size = new System.Drawing.Size(280, 25);
            this.pPhoneBox.TabIndex = 8;
            this.pPhoneBox.TextChanged += new System.EventHandler(this.PatientField_TextChanged);
            // 
            // pPhoneLabel
            // 
            this.pPhoneLabel.AutoSize = true;
            this.pPhoneLabel.Location = new System.Drawing.Point(18, 222);
            this.pPhoneLabel.Name = "pPhoneLabel";
            this.pPhoneLabel.Size = new System.Drawing.Size(99, 19);
            this.pPhoneLabel.TabIndex = 7;
            this.pPhoneLabel.Text = "Phone Number";
            // 
            // pAddressBox
            // 
            this.pAddressBox.Location = new System.Drawing.Point(20, 190);
            this.pAddressBox.Name = "pAddressBox";
            this.pAddressBox.Size = new System.Drawing.Size(280, 25);
            this.pAddressBox.TabIndex = 6;
            this.pAddressBox.TextChanged += new System.EventHandler(this.PatientField_TextChanged);
            // 
            // pAddressLabel
            // 
            this.pAddressLabel.AutoSize = true;
            this.pAddressLabel.Location = new System.Drawing.Point(18, 168);
            this.pAddressLabel.Name = "pAddressLabel";
            this.pAddressLabel.Size = new System.Drawing.Size(58, 19);
            this.pAddressLabel.TabIndex = 5;
            this.pAddressLabel.Text = "Address";
            // 
            // pAgeBox
            // 
            this.pAgeBox.Location = new System.Drawing.Point(20, 136);
            this.pAgeBox.Name = "pAgeBox";
            this.pAgeBox.Size = new System.Drawing.Size(280, 25);
            this.pAgeBox.TabIndex = 4;
            this.pAgeBox.TextChanged += new System.EventHandler(this.pAgeBox_TextChanged);
            // 
            // pAgeLabel
            // 
            this.pAgeLabel.AutoSize = true;
            this.pAgeLabel.Location = new System.Drawing.Point(18, 114);
            this.pAgeLabel.Name = "pAgeLabel";
            this.pAgeLabel.Size = new System.Drawing.Size(33, 19);
            this.pAgeLabel.TabIndex = 3;
            this.pAgeLabel.Text = "Age";
            // 
            // pNameBox
            // 
            this.pNameBox.Location = new System.Drawing.Point(20, 82);
            this.pNameBox.Name = "pNameBox";
            this.pNameBox.Size = new System.Drawing.Size(280, 25);
            this.pNameBox.TabIndex = 2;
            this.pNameBox.TextChanged += new System.EventHandler(this.PatientField_TextChanged);
            // 
            // pNameLabel
            // 
            this.pNameLabel.AutoSize = true;
            this.pNameLabel.Location = new System.Drawing.Point(18, 60);
            this.pNameLabel.Name = "pNameLabel";
            this.pNameLabel.Size = new System.Drawing.Size(91, 19);
            this.pNameLabel.TabIndex = 1;
            this.pNameLabel.Text = "Patient Name";
            // 
            // patientFormTitleLabel
            // 
            this.patientFormTitleLabel.AutoSize = true;
            this.patientFormTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.patientFormTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.patientFormTitleLabel.Location = new System.Drawing.Point(16, 18);
            this.patientFormTitleLabel.Name = "patientFormTitleLabel";
            this.patientFormTitleLabel.Size = new System.Drawing.Size(130, 23);
            this.patientFormTitleLabel.TabIndex = 0;
            this.patientFormTitleLabel.Text = "Patient Details";
            // 
            // doctorsTabPage
            // 
            this.doctorsTabPage.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this.doctorsTabPage.Controls.Add(this.doctorsTable);
            this.doctorsTabPage.Controls.Add(this.doctorToolbarPanel);
            this.doctorsTabPage.Controls.Add(this.doctorEditorPanel);
            this.doctorsTabPage.Location = new System.Drawing.Point(4, 26);
            this.doctorsTabPage.Name = "doctorsTabPage";
            this.doctorsTabPage.Padding = new System.Windows.Forms.Padding(12);
            this.doctorsTabPage.Size = new System.Drawing.Size(1016, 517);
            this.doctorsTabPage.TabIndex = 1;
            this.doctorsTabPage.Text = "Doctors Directory";
            // 
            // doctorsTable
            // 
            this.doctorsTable.AllowUserToAddRows = false;
            this.doctorsTable.AllowUserToDeleteRows = false;
            this.doctorsTable.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.doctorsTable.BackgroundColor = System.Drawing.Color.White;
            this.doctorsTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.doctorsTable.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.doctorColName,
            this.doctorColAge,
            this.doctorColAddress,
            this.doctorColPhone,
            this.doctorColSpec});
            this.doctorsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.doctorsTable.Location = new System.Drawing.Point(12, 68);
            this.doctorsTable.MultiSelect = false;
            this.doctorsTable.Name = "doctorsTable";
            this.doctorsTable.ReadOnly = true;
            this.doctorsTable.RowHeadersVisible = false;
            this.doctorsTable.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.doctorsTable.Size = new System.Drawing.Size(672, 437);
            this.doctorsTable.TabIndex = 1;
            this.doctorsTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.doctorsTable_CellClick);
            this.doctorsTable.KeyDown += new System.Windows.Forms.KeyEventHandler(this.doctorsTable_KeyDown);
            this.doctorsTable.KeyUp += new System.Windows.Forms.KeyEventHandler(this.doctorsTable_KeyUp);
            // 
            // doctorColName
            // 
            this.doctorColName.HeaderText = "Name";
            this.doctorColName.Name = "doctorColName";
            this.doctorColName.ReadOnly = true;
            // 
            // doctorColAge
            // 
            this.doctorColAge.FillWeight = 45F;
            this.doctorColAge.HeaderText = "Age";
            this.doctorColAge.Name = "doctorColAge";
            this.doctorColAge.ReadOnly = true;
            // 
            // doctorColAddress
            // 
            this.doctorColAddress.HeaderText = "Address";
            this.doctorColAddress.Name = "doctorColAddress";
            this.doctorColAddress.ReadOnly = true;
            // 
            // doctorColPhone
            // 
            this.doctorColPhone.HeaderText = "Phone";
            this.doctorColPhone.Name = "doctorColPhone";
            this.doctorColPhone.ReadOnly = true;
            // 
            // doctorColSpec
            // 
            this.doctorColSpec.HeaderText = "Specialization";
            this.doctorColSpec.Name = "doctorColSpec";
            this.doctorColSpec.ReadOnly = true;
            // 
            // doctorToolbarPanel
            // 
            this.doctorToolbarPanel.BackColor = System.Drawing.Color.White;
            this.doctorToolbarPanel.Controls.Add(this.sortDoctorsButton);
            this.doctorToolbarPanel.Controls.Add(this.doctorSearchBox);
            this.doctorToolbarPanel.Controls.Add(this.doctorSearchLabel);
            this.doctorToolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.doctorToolbarPanel.Location = new System.Drawing.Point(12, 12);
            this.doctorToolbarPanel.Name = "doctorToolbarPanel";
            this.doctorToolbarPanel.Size = new System.Drawing.Size(672, 56);
            this.doctorToolbarPanel.TabIndex = 0;
            // 
            // sortDoctorsButton
            // 
            this.sortDoctorsButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sortDoctorsButton.BackColor = System.Drawing.Color.FromArgb(29, 53, 87);
            this.sortDoctorsButton.FlatAppearance.BorderSize = 0;
            this.sortDoctorsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sortDoctorsButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.sortDoctorsButton.ForeColor = System.Drawing.Color.White;
            this.sortDoctorsButton.Location = new System.Drawing.Point(540, 12);
            this.sortDoctorsButton.Name = "sortDoctorsButton";
            this.sortDoctorsButton.Size = new System.Drawing.Size(120, 32);
            this.sortDoctorsButton.TabIndex = 2;
            this.sortDoctorsButton.Text = "Sort A-Z";
            this.sortDoctorsButton.UseVisualStyleBackColor = false;
            this.sortDoctorsButton.Click += new System.EventHandler(this.sortDoctorsButton_Click);
            // 
            // doctorSearchBox
            // 
            this.doctorSearchBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.doctorSearchBox.Location = new System.Drawing.Point(74, 15);
            this.doctorSearchBox.Name = "doctorSearchBox";
            this.doctorSearchBox.Size = new System.Drawing.Size(452, 25);
            this.doctorSearchBox.TabIndex = 1;
            this.doctorSearchBox.TextChanged += new System.EventHandler(this.doctorSearchBox_TextChanged);
            // 
            // doctorSearchLabel
            // 
            this.doctorSearchLabel.AutoSize = true;
            this.doctorSearchLabel.Location = new System.Drawing.Point(14, 18);
            this.doctorSearchLabel.Name = "doctorSearchLabel";
            this.doctorSearchLabel.Size = new System.Drawing.Size(54, 19);
            this.doctorSearchLabel.TabIndex = 0;
            this.doctorSearchLabel.Text = "Search:";
            // 
            // doctorEditorPanel
            // 
            this.doctorEditorPanel.BackColor = System.Drawing.Color.White;
            this.doctorEditorPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.doctorEditorPanel.Controls.Add(this.doctorStatusLabel);
            this.doctorEditorPanel.Controls.Add(this.clearDoctorButton);
            this.doctorEditorPanel.Controls.Add(this.deleteDoctorButton);
            this.doctorEditorPanel.Controls.Add(this.updateDoctorButton);
            this.doctorEditorPanel.Controls.Add(this.addDoctorButton);
            this.doctorEditorPanel.Controls.Add(this.dSpecBox);
            this.doctorEditorPanel.Controls.Add(this.dSpecLabel);
            this.doctorEditorPanel.Controls.Add(this.dPhoneBox);
            this.doctorEditorPanel.Controls.Add(this.dPhoneLabel);
            this.doctorEditorPanel.Controls.Add(this.dAddressBox);
            this.doctorEditorPanel.Controls.Add(this.dAddressLabel);
            this.doctorEditorPanel.Controls.Add(this.dAgeBox);
            this.doctorEditorPanel.Controls.Add(this.dAgeLabel);
            this.doctorEditorPanel.Controls.Add(this.dNameBox);
            this.doctorEditorPanel.Controls.Add(this.dNameLabel);
            this.doctorEditorPanel.Controls.Add(this.doctorFormTitleLabel);
            this.doctorEditorPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.doctorEditorPanel.Location = new System.Drawing.Point(684, 12);
            this.doctorEditorPanel.Name = "doctorEditorPanel";
            this.doctorEditorPanel.Padding = new System.Windows.Forms.Padding(16);
            this.doctorEditorPanel.Size = new System.Drawing.Size(320, 493);
            this.doctorEditorPanel.TabIndex = 2;
            // 
            // doctorStatusLabel
            // 
            this.doctorStatusLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.doctorStatusLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.doctorStatusLabel.Location = new System.Drawing.Point(18, 434);
            this.doctorStatusLabel.Name = "doctorStatusLabel";
            this.doctorStatusLabel.Size = new System.Drawing.Size(282, 42);
            this.doctorStatusLabel.TabIndex = 15;
            // 
            // clearDoctorButton
            // 
            this.clearDoctorButton.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
            this.clearDoctorButton.FlatAppearance.BorderSize = 0;
            this.clearDoctorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearDoctorButton.Location = new System.Drawing.Point(166, 386);
            this.clearDoctorButton.Name = "clearDoctorButton";
            this.clearDoctorButton.Size = new System.Drawing.Size(134, 34);
            this.clearDoctorButton.TabIndex = 14;
            this.clearDoctorButton.Text = "Clear Fields";
            this.clearDoctorButton.UseVisualStyleBackColor = false;
            this.clearDoctorButton.Click += new System.EventHandler(this.clearDoctorButton_Click);
            // 
            // deleteDoctorButton
            // 
            this.deleteDoctorButton.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.deleteDoctorButton.FlatAppearance.BorderSize = 0;
            this.deleteDoctorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.deleteDoctorButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.deleteDoctorButton.ForeColor = System.Drawing.Color.White;
            this.deleteDoctorButton.Location = new System.Drawing.Point(20, 386);
            this.deleteDoctorButton.Name = "deleteDoctorButton";
            this.deleteDoctorButton.Size = new System.Drawing.Size(136, 34);
            this.deleteDoctorButton.TabIndex = 13;
            this.deleteDoctorButton.Text = "Delete Doctor";
            this.deleteDoctorButton.UseVisualStyleBackColor = false;
            this.deleteDoctorButton.Click += new System.EventHandler(this.deleteDoctorButton_Click);
            // 
            // updateDoctorButton
            // 
            this.updateDoctorButton.BackColor = System.Drawing.Color.FromArgb(29, 53, 87);
            this.updateDoctorButton.FlatAppearance.BorderSize = 0;
            this.updateDoctorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.updateDoctorButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.updateDoctorButton.ForeColor = System.Drawing.Color.White;
            this.updateDoctorButton.Location = new System.Drawing.Point(166, 342);
            this.updateDoctorButton.Name = "updateDoctorButton";
            this.updateDoctorButton.Size = new System.Drawing.Size(134, 34);
            this.updateDoctorButton.TabIndex = 12;
            this.updateDoctorButton.Text = "Update Doctor";
            this.updateDoctorButton.UseVisualStyleBackColor = false;
            this.updateDoctorButton.Click += new System.EventHandler(this.updateDoctorButton_Click);
            // 
            // addDoctorButton
            // 
            this.addDoctorButton.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.addDoctorButton.FlatAppearance.BorderSize = 0;
            this.addDoctorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addDoctorButton.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.addDoctorButton.ForeColor = System.Drawing.Color.White;
            this.addDoctorButton.Location = new System.Drawing.Point(20, 342);
            this.addDoctorButton.Name = "addDoctorButton";
            this.addDoctorButton.Size = new System.Drawing.Size(136, 34);
            this.addDoctorButton.TabIndex = 11;
            this.addDoctorButton.Text = "Add Doctor";
            this.addDoctorButton.UseVisualStyleBackColor = false;
            this.addDoctorButton.Click += new System.EventHandler(this.addDoctorButton_Click);
            // 
            // dSpecBox
            // 
            this.dSpecBox.Location = new System.Drawing.Point(20, 298);
            this.dSpecBox.Name = "dSpecBox";
            this.dSpecBox.Size = new System.Drawing.Size(280, 25);
            this.dSpecBox.TabIndex = 10;
            this.dSpecBox.TextChanged += new System.EventHandler(this.DoctorField_TextChanged);
            // 
            // dSpecLabel
            // 
            this.dSpecLabel.AutoSize = true;
            this.dSpecLabel.Location = new System.Drawing.Point(18, 276);
            this.dSpecLabel.Name = "dSpecLabel";
            this.dSpecLabel.Size = new System.Drawing.Size(92, 19);
            this.dSpecLabel.TabIndex = 9;
            this.dSpecLabel.Text = "Specialization";
            // 
            // dPhoneBox
            // 
            this.dPhoneBox.Location = new System.Drawing.Point(20, 244);
            this.dPhoneBox.Name = "dPhoneBox";
            this.dPhoneBox.Size = new System.Drawing.Size(280, 25);
            this.dPhoneBox.TabIndex = 8;
            this.dPhoneBox.TextChanged += new System.EventHandler(this.DoctorField_TextChanged);
            // 
            // dPhoneLabel
            // 
            this.dPhoneLabel.AutoSize = true;
            this.dPhoneLabel.Location = new System.Drawing.Point(18, 222);
            this.dPhoneLabel.Name = "dPhoneLabel";
            this.dPhoneLabel.Size = new System.Drawing.Size(99, 19);
            this.dPhoneLabel.TabIndex = 7;
            this.dPhoneLabel.Text = "Phone Number";
            // 
            // dAddressBox
            // 
            this.dAddressBox.Location = new System.Drawing.Point(20, 190);
            this.dAddressBox.Name = "dAddressBox";
            this.dAddressBox.Size = new System.Drawing.Size(280, 25);
            this.dAddressBox.TabIndex = 6;
            this.dAddressBox.TextChanged += new System.EventHandler(this.DoctorField_TextChanged);
            // 
            // dAddressLabel
            // 
            this.dAddressLabel.AutoSize = true;
            this.dAddressLabel.Location = new System.Drawing.Point(18, 168);
            this.dAddressLabel.Name = "dAddressLabel";
            this.dAddressLabel.Size = new System.Drawing.Size(58, 19);
            this.dAddressLabel.TabIndex = 5;
            this.dAddressLabel.Text = "Address";
            // 
            // dAgeBox
            // 
            this.dAgeBox.Location = new System.Drawing.Point(20, 136);
            this.dAgeBox.Name = "dAgeBox";
            this.dAgeBox.Size = new System.Drawing.Size(280, 25);
            this.dAgeBox.TabIndex = 4;
            this.dAgeBox.TextChanged += new System.EventHandler(this.dAgeBox_TextChanged);
            // 
            // dAgeLabel
            // 
            this.dAgeLabel.AutoSize = true;
            this.dAgeLabel.Location = new System.Drawing.Point(18, 114);
            this.dAgeLabel.Name = "dAgeLabel";
            this.dAgeLabel.Size = new System.Drawing.Size(33, 19);
            this.dAgeLabel.TabIndex = 3;
            this.dAgeLabel.Text = "Age";
            // 
            // dNameBox
            // 
            this.dNameBox.Location = new System.Drawing.Point(20, 82);
            this.dNameBox.Name = "dNameBox";
            this.dNameBox.Size = new System.Drawing.Size(280, 25);
            this.dNameBox.TabIndex = 2;
            this.dNameBox.TextChanged += new System.EventHandler(this.DoctorField_TextChanged);
            // 
            // dNameLabel
            // 
            this.dNameLabel.AutoSize = true;
            this.dNameLabel.Location = new System.Drawing.Point(18, 60);
            this.dNameLabel.Name = "dNameLabel";
            this.dNameLabel.Size = new System.Drawing.Size(90, 19);
            this.dNameLabel.TabIndex = 1;
            this.dNameLabel.Text = "Doctor Name";
            // 
            // doctorFormTitleLabel
            // 
            this.doctorFormTitleLabel.AutoSize = true;
            this.doctorFormTitleLabel.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.doctorFormTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.doctorFormTitleLabel.Location = new System.Drawing.Point(16, 18);
            this.doctorFormTitleLabel.Name = "doctorFormTitleLabel";
            this.doctorFormTitleLabel.Size = new System.Drawing.Size(129, 23);
            this.doctorFormTitleLabel.TabIndex = 0;
            this.doctorFormTitleLabel.Text = "Doctor Details";
            // 
            // AdminDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 641);
            this.Controls.Add(this.managementTabControl);
            this.Controls.Add(this.topHeaderPanel);
            this.Controls.Add(this.adminMenuStrip);
            this.MainMenuStrip = this.adminMenuStrip;
            this.MinimumSize = new System.Drawing.Size(940, 580);
            this.Name = "AdminDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin Dashboard - HMS";
            this.Load += new System.EventHandler(this.AdminDashboardForm_Load);
            this.adminMenuStrip.ResumeLayout(false);
            this.adminMenuStrip.PerformLayout();
            this.topHeaderPanel.ResumeLayout(false);
            this.topHeaderPanel.PerformLayout();
            this.managementTabControl.ResumeLayout(false);
            this.patientsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.patientsTable)).EndInit();
            this.patientToolbarPanel.ResumeLayout(false);
            this.patientToolbarPanel.PerformLayout();
            this.patientEditorPanel.ResumeLayout(false);
            this.patientEditorPanel.PerformLayout();
            this.doctorsTabPage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.doctorsTable)).EndInit();
            this.doctorToolbarPanel.ResumeLayout(false);
            this.doctorToolbarPanel.PerformLayout();
            this.doctorEditorPanel.ResumeLayout(false);
            this.doctorEditorPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip adminMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem navigationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem patientsTabMenuItem;
        private System.Windows.Forms.ToolStripMenuItem doctorsTabMenuItem;
        private System.Windows.Forms.ToolStripMenuItem billingMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sortPatientsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sortDoctorsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refreshMenuItem;
        private System.Windows.Forms.Panel topHeaderPanel;
        private System.Windows.Forms.Label dashboardTitleLabel;
        private System.Windows.Forms.Label totalPatientsLabel;
        private System.Windows.Forms.Label totalDoctorsLabel;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.TabControl managementTabControl;
        private System.Windows.Forms.TabPage patientsTabPage;
        private System.Windows.Forms.TabPage doctorsTabPage;
        private System.Windows.Forms.Panel patientToolbarPanel;
        private System.Windows.Forms.Label patientSearchLabel;
        private System.Windows.Forms.TextBox patientSearchBox;
        private System.Windows.Forms.Button sortPatientsButton;
        private System.Windows.Forms.Button openBillingButton;
        private System.Windows.Forms.DataGridView patientsTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientColAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientColAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientColPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn patientColDisease;
        private System.Windows.Forms.Panel patientEditorPanel;
        private System.Windows.Forms.Label patientFormTitleLabel;
        private System.Windows.Forms.Label pNameLabel;
        private System.Windows.Forms.TextBox pNameBox;
        private System.Windows.Forms.Label pAgeLabel;
        private System.Windows.Forms.TextBox pAgeBox;
        private System.Windows.Forms.Label pAddressLabel;
        private System.Windows.Forms.TextBox pAddressBox;
        private System.Windows.Forms.Label pPhoneLabel;
        private System.Windows.Forms.TextBox pPhoneBox;
        private System.Windows.Forms.Label pDiseaseLabel;
        private System.Windows.Forms.TextBox pDiseaseBox;
        private System.Windows.Forms.Button addPatientButton;
        private System.Windows.Forms.Button updatePatientButton;
        private System.Windows.Forms.Button deletePatientButton;
        private System.Windows.Forms.Button clearPatientButton;
        private System.Windows.Forms.Label patientStatusLabel;
        private System.Windows.Forms.Panel doctorToolbarPanel;
        private System.Windows.Forms.Label doctorSearchLabel;
        private System.Windows.Forms.TextBox doctorSearchBox;
        private System.Windows.Forms.Button sortDoctorsButton;
        private System.Windows.Forms.DataGridView doctorsTable;
        private System.Windows.Forms.DataGridViewTextBoxColumn doctorColName;
        private System.Windows.Forms.DataGridViewTextBoxColumn doctorColAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn doctorColAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn doctorColPhone;
        private System.Windows.Forms.DataGridViewTextBoxColumn doctorColSpec;
        private System.Windows.Forms.Panel doctorEditorPanel;
        private System.Windows.Forms.Label doctorFormTitleLabel;
        private System.Windows.Forms.Label dNameLabel;
        private System.Windows.Forms.TextBox dNameBox;
        private System.Windows.Forms.Label dAgeLabel;
        private System.Windows.Forms.TextBox dAgeBox;
        private System.Windows.Forms.Label dAddressLabel;
        private System.Windows.Forms.TextBox dAddressBox;
        private System.Windows.Forms.Label dPhoneLabel;
        private System.Windows.Forms.TextBox dPhoneBox;
        private System.Windows.Forms.Label dSpecLabel;
        private System.Windows.Forms.TextBox dSpecBox;
        private System.Windows.Forms.Button addDoctorButton;
        private System.Windows.Forms.Button updateDoctorButton;
        private System.Windows.Forms.Button deleteDoctorButton;
        private System.Windows.Forms.Button clearDoctorButton;
        private System.Windows.Forms.Label doctorStatusLabel;
    }
}
