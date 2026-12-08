namespace HMS.Desktop.Forms
{
    partial class MainForm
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
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.portalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.adminLoginMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerPatientMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.statsPanel = new System.Windows.Forms.Panel();
            this.doctorsCountCard = new System.Windows.Forms.Panel();
            this.doctorsCountValueLabel = new System.Windows.Forms.Label();
            this.doctorsCountTitleLabel = new System.Windows.Forms.Label();
            this.patientsCountCard = new System.Windows.Forms.Panel();
            this.patientsCountValueLabel = new System.Windows.Forms.Label();
            this.patientsCountTitleLabel = new System.Windows.Forms.Label();
            this.actionsPanel = new System.Windows.Forms.Panel();
            this.exitButton = new System.Windows.Forms.Button();
            this.registerPatientButton = new System.Windows.Forms.Button();
            this.adminPortalButton = new System.Windows.Forms.Button();
            this.actionsHeaderLabel = new System.Windows.Forms.Label();
            this.mainMenuStrip.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.statsPanel.SuspendLayout();
            this.doctorsCountCard.SuspendLayout();
            this.patientsCountCard.SuspendLayout();
            this.actionsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenuStrip
            // 
            this.mainMenuStrip.BackColor = System.Drawing.Color.White;
            this.mainMenuStrip.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.portalToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.mainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Size = new System.Drawing.Size(784, 26);
            this.mainMenuStrip.TabIndex = 0;
            // 
            // portalToolStripMenuItem
            // 
            this.portalToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.adminLoginMenuItem,
            this.registerPatientMenuItem,
            this.exitMenuItem});
            this.portalToolStripMenuItem.Name = "portalToolStripMenuItem";
            this.portalToolStripMenuItem.Size = new System.Drawing.Size(55, 22);
            this.portalToolStripMenuItem.Text = "Portal";
            // 
            // adminLoginMenuItem
            // 
            this.adminLoginMenuItem.Name = "adminLoginMenuItem";
            this.adminLoginMenuItem.Size = new System.Drawing.Size(180, 22);
            this.adminLoginMenuItem.Text = "Admin Login";
            this.adminLoginMenuItem.Click += new System.EventHandler(this.adminLoginMenuItem_Click);
            // 
            // registerPatientMenuItem
            // 
            this.registerPatientMenuItem.Name = "registerPatientMenuItem";
            this.registerPatientMenuItem.Size = new System.Drawing.Size(180, 22);
            this.registerPatientMenuItem.Text = "Patient Registration";
            this.registerPatientMenuItem.Click += new System.EventHandler(this.registerPatientMenuItem_Click);
            // 
            // exitMenuItem
            // 
            this.exitMenuItem.Name = "exitMenuItem";
            this.exitMenuItem.Size = new System.Drawing.Size(180, 22);
            this.exitMenuItem.Text = "Exit";
            this.exitMenuItem.Click += new System.EventHandler(this.exitMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.aboutMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 22);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutMenuItem
            // 
            this.aboutMenuItem.Name = "aboutMenuItem";
            this.aboutMenuItem.Size = new System.Drawing.Size(134, 22);
            this.aboutMenuItem.Text = "About HMS";
            this.aboutMenuItem.Click += new System.EventHandler(this.aboutMenuItem_Click);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 26);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Padding = new System.Windows.Forms.Padding(28, 18, 28, 18);
            this.headerPanel.Size = new System.Drawing.Size(784, 108);
            this.headerPanel.TabIndex = 1;
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(212, 234, 240);
            this.subtitleLabel.Location = new System.Drawing.Point(31, 62);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(392, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Patient Registration, Doctor Directory, Administration & Billing";
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(28, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(446, 40);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Hospital Management System";
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(244, 247, 250);
            this.contentPanel.Controls.Add(this.actionsPanel);
            this.contentPanel.Controls.Add(this.statsPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 134);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Padding = new System.Windows.Forms.Padding(28);
            this.contentPanel.Size = new System.Drawing.Size(784, 387);
            this.contentPanel.TabIndex = 2;
            // 
            // statsPanel
            // 
            this.statsPanel.Controls.Add(this.doctorsCountCard);
            this.statsPanel.Controls.Add(this.patientsCountCard);
            this.statsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statsPanel.Location = new System.Drawing.Point(28, 28);
            this.statsPanel.Name = "statsPanel";
            this.statsPanel.Size = new System.Drawing.Size(728, 108);
            this.statsPanel.TabIndex = 0;
            // 
            // doctorsCountCard
            // 
            this.doctorsCountCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.doctorsCountCard.BackColor = System.Drawing.Color.White;
            this.doctorsCountCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.doctorsCountCard.Controls.Add(this.doctorsCountValueLabel);
            this.doctorsCountCard.Controls.Add(this.doctorsCountTitleLabel);
            this.doctorsCountCard.Location = new System.Drawing.Point(374, 0);
            this.doctorsCountCard.Name = "doctorsCountCard";
            this.doctorsCountCard.Size = new System.Drawing.Size(354, 96);
            this.doctorsCountCard.TabIndex = 1;
            // 
            // doctorsCountValueLabel
            // 
            this.doctorsCountValueLabel.AutoSize = true;
            this.doctorsCountValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.doctorsCountValueLabel.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.doctorsCountValueLabel.Location = new System.Drawing.Point(20, 38);
            this.doctorsCountValueLabel.Name = "doctorsCountValueLabel";
            this.doctorsCountValueLabel.Size = new System.Drawing.Size(36, 45);
            this.doctorsCountValueLabel.TabIndex = 1;
            this.doctorsCountValueLabel.Text = "0";
            // 
            // doctorsCountTitleLabel
            // 
            this.doctorsCountTitleLabel.AutoSize = true;
            this.doctorsCountTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.doctorsCountTitleLabel.ForeColor = System.Drawing.Color.FromArgb(95, 108, 123);
            this.doctorsCountTitleLabel.Location = new System.Drawing.Point(22, 14);
            this.doctorsCountTitleLabel.Name = "doctorsCountTitleLabel";
            this.doctorsCountTitleLabel.Size = new System.Drawing.Size(140, 19);
            this.doctorsCountTitleLabel.TabIndex = 0;
            this.doctorsCountTitleLabel.Text = "REGISTERED DOCTORS";
            // 
            // patientsCountCard
            // 
            this.patientsCountCard.BackColor = System.Drawing.Color.White;
            this.patientsCountCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.patientsCountCard.Controls.Add(this.patientsCountValueLabel);
            this.patientsCountCard.Controls.Add(this.patientsCountTitleLabel);
            this.patientsCountCard.Location = new System.Drawing.Point(0, 0);
            this.patientsCountCard.Name = "patientsCountCard";
            this.patientsCountCard.Size = new System.Drawing.Size(354, 96);
            this.patientsCountCard.TabIndex = 0;
            // 
            // patientsCountValueLabel
            // 
            this.patientsCountValueLabel.AutoSize = true;
            this.patientsCountValueLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.patientsCountValueLabel.ForeColor = System.Drawing.Color.FromArgb(29, 53, 87);
            this.patientsCountValueLabel.Location = new System.Drawing.Point(20, 38);
            this.patientsCountValueLabel.Name = "patientsCountValueLabel";
            this.patientsCountValueLabel.Size = new System.Drawing.Size(36, 45);
            this.patientsCountValueLabel.TabIndex = 1;
            this.patientsCountValueLabel.Text = "0";
            // 
            // patientsCountTitleLabel
            // 
            this.patientsCountTitleLabel.AutoSize = true;
            this.patientsCountTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.patientsCountTitleLabel.ForeColor = System.Drawing.Color.FromArgb(95, 108, 123);
            this.patientsCountTitleLabel.Location = new System.Drawing.Point(22, 14);
            this.patientsCountTitleLabel.Name = "patientsCountTitleLabel";
            this.patientsCountTitleLabel.Size = new System.Drawing.Size(143, 19);
            this.patientsCountTitleLabel.TabIndex = 0;
            this.patientsCountTitleLabel.Text = "REGISTERED PATIENTS";
            // 
            // actionsPanel
            // 
            this.actionsPanel.BackColor = System.Drawing.Color.White;
            this.actionsPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.actionsPanel.Controls.Add(this.exitButton);
            this.actionsPanel.Controls.Add(this.registerPatientButton);
            this.actionsPanel.Controls.Add(this.adminPortalButton);
            this.actionsPanel.Controls.Add(this.actionsHeaderLabel);
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionsPanel.Location = new System.Drawing.Point(28, 136);
            this.actionsPanel.Name = "actionsPanel";
            this.actionsPanel.Padding = new System.Windows.Forms.Padding(24);
            this.actionsPanel.Size = new System.Drawing.Size(728, 223);
            this.actionsPanel.TabIndex = 1;
            // 
            // exitButton
            // 
            this.exitButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.exitButton.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
            this.exitButton.FlatAppearance.BorderSize = 0;
            this.exitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.exitButton.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.exitButton.Location = new System.Drawing.Point(546, 74);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(150, 88);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "Exit Application";
            this.exitButton.UseVisualStyleBackColor = false;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // registerPatientButton
            // 
            this.registerPatientButton.BackColor = System.Drawing.Color.FromArgb(42, 157, 143);
            this.registerPatientButton.FlatAppearance.BorderSize = 0;
            this.registerPatientButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registerPatientButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.registerPatientButton.ForeColor = System.Drawing.Color.White;
            this.registerPatientButton.Location = new System.Drawing.Point(290, 74);
            this.registerPatientButton.Name = "registerPatientButton";
            this.registerPatientButton.Size = new System.Drawing.Size(236, 88);
            this.registerPatientButton.TabIndex = 2;
            this.registerPatientButton.Text = "Patient Registration\r\n(New Walk-In Patient)";
            this.registerPatientButton.UseVisualStyleBackColor = false;
            this.registerPatientButton.Click += new System.EventHandler(this.registerPatientButton_Click);
            // 
            // adminPortalButton
            // 
            this.adminPortalButton.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
            this.adminPortalButton.FlatAppearance.BorderSize = 0;
            this.adminPortalButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.adminPortalButton.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.adminPortalButton.ForeColor = System.Drawing.Color.White;
            this.adminPortalButton.Location = new System.Drawing.Point(28, 74);
            this.adminPortalButton.Name = "adminPortalButton";
            this.adminPortalButton.Size = new System.Drawing.Size(242, 88);
            this.adminPortalButton.TabIndex = 1;
            this.adminPortalButton.Text = "Admin Portal\r\n(Patients, Doctors && Billing)";
            this.adminPortalButton.UseVisualStyleBackColor = false;
            this.adminPortalButton.Click += new System.EventHandler(this.adminPortalButton_Click);
            // 
            // actionsHeaderLabel
            // 
            this.actionsHeaderLabel.AutoSize = true;
            this.actionsHeaderLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.actionsHeaderLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.actionsHeaderLabel.Location = new System.Drawing.Point(24, 24);
            this.actionsHeaderLabel.Name = "actionsHeaderLabel";
            this.actionsHeaderLabel.Size = new System.Drawing.Size(173, 25);
            this.actionsHeaderLabel.TabIndex = 0;
            this.actionsHeaderLabel.Text = "Select an Operation";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 521);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.Controls.Add(this.mainMenuStrip);
            this.MainMenuStrip = this.mainMenuStrip;
            this.MinimumSize = new System.Drawing.Size(720, 480);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "HMS - Hospital Management System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.statsPanel.ResumeLayout(false);
            this.doctorsCountCard.ResumeLayout(false);
            this.doctorsCountCard.PerformLayout();
            this.patientsCountCard.ResumeLayout(false);
            this.patientsCountCard.PerformLayout();
            this.actionsPanel.ResumeLayout(false);
            this.actionsPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem portalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adminLoginMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registerPatientMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem aboutMenuItem;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel statsPanel;
        private System.Windows.Forms.Panel patientsCountCard;
        private System.Windows.Forms.Label patientsCountValueLabel;
        private System.Windows.Forms.Label patientsCountTitleLabel;
        private System.Windows.Forms.Panel doctorsCountCard;
        private System.Windows.Forms.Label doctorsCountValueLabel;
        private System.Windows.Forms.Label doctorsCountTitleLabel;
        private System.Windows.Forms.Panel actionsPanel;
        private System.Windows.Forms.Label actionsHeaderLabel;
        private System.Windows.Forms.Button adminPortalButton;
        private System.Windows.Forms.Button registerPatientButton;
        private System.Windows.Forms.Button exitButton;
    }
}
