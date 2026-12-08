namespace HMS.Desktop.Forms
{
    partial class PatientRegistrationForm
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
            this.headerLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.ageLabel = new System.Windows.Forms.Label();
            this.ageBox = new System.Windows.Forms.TextBox();
            this.addressLabel = new System.Windows.Forms.Label();
            this.addressBox = new System.Windows.Forms.TextBox();
            this.phoneLabel = new System.Windows.Forms.Label();
            this.phoneBox = new System.Windows.Forms.TextBox();
            this.diseaseLabel = new System.Windows.Forms.Label();
            this.diseaseBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.registerButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // headerLabel
            // 
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.FromArgb(42, 157, 143);
            this.headerLabel.Location = new System.Drawing.Point(28, 20);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(214, 30);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Patient Registration";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nameLabel.Location = new System.Drawing.Point(30, 68);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(91, 19);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "Patient Name";
            // 
            // nameBox
            // 
            this.nameBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.nameBox.Location = new System.Drawing.Point(32, 91);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(348, 26);
            this.nameBox.TabIndex = 2;
            this.nameBox.TextChanged += new System.EventHandler(this.Field_TextChanged);
            this.nameBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.nameBox_KeyUp);
            // 
            // ageLabel
            // 
            this.ageLabel.AutoSize = true;
            this.ageLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ageLabel.Location = new System.Drawing.Point(30, 127);
            this.ageLabel.Name = "ageLabel";
            this.ageLabel.Size = new System.Drawing.Size(33, 19);
            this.ageLabel.TabIndex = 3;
            this.ageLabel.Text = "Age";
            // 
            // ageBox
            // 
            this.ageBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.ageBox.Location = new System.Drawing.Point(32, 150);
            this.ageBox.Name = "ageBox";
            this.ageBox.Size = new System.Drawing.Size(348, 26);
            this.ageBox.TabIndex = 4;
            this.ageBox.TextChanged += new System.EventHandler(this.ageBox_TextChanged);
            this.ageBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.ageBox_KeyUp);
            // 
            // addressLabel
            // 
            this.addressLabel.AutoSize = true;
            this.addressLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.addressLabel.Location = new System.Drawing.Point(30, 186);
            this.addressLabel.Name = "addressLabel";
            this.addressLabel.Size = new System.Drawing.Size(58, 19);
            this.addressLabel.TabIndex = 5;
            this.addressLabel.Text = "Address";
            // 
            // addressBox
            // 
            this.addressBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.addressBox.Location = new System.Drawing.Point(32, 209);
            this.addressBox.Name = "addressBox";
            this.addressBox.Size = new System.Drawing.Size(348, 26);
            this.addressBox.TabIndex = 6;
            this.addressBox.TextChanged += new System.EventHandler(this.Field_TextChanged);
            this.addressBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.addressBox_KeyUp);
            // 
            // phoneLabel
            // 
            this.phoneLabel.AutoSize = true;
            this.phoneLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.phoneLabel.Location = new System.Drawing.Point(30, 245);
            this.phoneLabel.Name = "phoneLabel";
            this.phoneLabel.Size = new System.Drawing.Size(99, 19);
            this.phoneLabel.TabIndex = 7;
            this.phoneLabel.Text = "Phone Number";
            // 
            // phoneBox
            // 
            this.phoneBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.phoneBox.Location = new System.Drawing.Point(32, 268);
            this.phoneBox.Name = "phoneBox";
            this.phoneBox.Size = new System.Drawing.Size(348, 26);
            this.phoneBox.TabIndex = 8;
            this.phoneBox.TextChanged += new System.EventHandler(this.Field_TextChanged);
            this.phoneBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.phoneBox_KeyUp);
            // 
            // diseaseLabel
            // 
            this.diseaseLabel.AutoSize = true;
            this.diseaseLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.diseaseLabel.Location = new System.Drawing.Point(30, 304);
            this.diseaseLabel.Name = "diseaseLabel";
            this.diseaseLabel.Size = new System.Drawing.Size(54, 19);
            this.diseaseLabel.TabIndex = 9;
            this.diseaseLabel.Text = "Disease";
            // 
            // diseaseBox
            // 
            this.diseaseBox.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.diseaseBox.Location = new System.Drawing.Point(32, 327);
            this.diseaseBox.Name = "diseaseBox";
            this.diseaseBox.Size = new System.Drawing.Size(348, 26);
            this.diseaseBox.TabIndex = 10;
            this.diseaseBox.TextChanged += new System.EventHandler(this.Field_TextChanged);
            this.diseaseBox.KeyUp += new System.Windows.Forms.KeyEventHandler(this.diseaseBox_KeyUp);
            // 
            // statusLabel
            // 
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.statusLabel.ForeColor = System.Drawing.Color.Firebrick;
            this.statusLabel.Location = new System.Drawing.Point(30, 366);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(350, 22);
            this.statusLabel.TabIndex = 11;
            // 
            // registerButton
            // 
            this.registerButton.BackColor = System.Drawing.Color.FromArgb(42, 157, 143);
            this.registerButton.FlatAppearance.BorderSize = 0;
            this.registerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.registerButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.registerButton.ForeColor = System.Drawing.Color.White;
            this.registerButton.Location = new System.Drawing.Point(32, 398);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(134, 36);
            this.registerButton.TabIndex = 12;
            this.registerButton.Text = "Register";
            this.registerButton.UseVisualStyleBackColor = false;
            this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
            this.clearButton.FlatAppearance.BorderSize = 0;
            this.clearButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.clearButton.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.clearButton.Location = new System.Drawing.Point(176, 398);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(96, 36);
            this.clearButton.TabIndex = 13;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
            this.closeButton.FlatAppearance.BorderSize = 0;
            this.closeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeButton.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.closeButton.ForeColor = System.Drawing.Color.FromArgb(45, 55, 72);
            this.closeButton.Location = new System.Drawing.Point(282, 398);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(98, 36);
            this.closeButton.TabIndex = 14;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = false;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // PatientRegistrationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(414, 460);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.registerButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.diseaseBox);
            this.Controls.Add(this.diseaseLabel);
            this.Controls.Add(this.phoneBox);
            this.Controls.Add(this.phoneLabel);
            this.Controls.Add(this.addressBox);
            this.Controls.Add(this.addressLabel);
            this.Controls.Add(this.ageBox);
            this.Controls.Add(this.ageLabel);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.headerLabel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PatientRegistrationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Patient Registration - HMS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label ageLabel;
        private System.Windows.Forms.TextBox ageBox;
        private System.Windows.Forms.Label addressLabel;
        private System.Windows.Forms.TextBox addressBox;
        private System.Windows.Forms.Label phoneLabel;
        private System.Windows.Forms.TextBox phoneBox;
        private System.Windows.Forms.Label diseaseLabel;
        private System.Windows.Forms.TextBox diseaseBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.Button closeButton;
    }
}
