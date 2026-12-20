namespace SpaceShooter
{
    partial class Game
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Game));
            this.myPlayer = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.playerHealth = new System.Windows.Forms.ProgressBar();
            this.Scorelbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).BeginInit();
            this.SuspendLayout();
            // 
            // myPlayer
            // 
            this.myPlayer.BackColor = System.Drawing.Color.Transparent;
            this.myPlayer.Image = ((System.Drawing.Image)(resources.GetObject("myPlayer.Image")));
            this.myPlayer.Location = new System.Drawing.Point(372, 389);
            this.myPlayer.Name = "myPlayer";
            this.myPlayer.Size = new System.Drawing.Size(100, 69);
            this.myPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.myPlayer.TabIndex = 0;
            this.myPlayer.TabStop = false;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // playerHealth
            // 
            this.playerHealth.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.playerHealth.BackColor = System.Drawing.SystemColors.Control;
            this.playerHealth.Location = new System.Drawing.Point(344, 464);
            this.playerHealth.Name = "playerHealth";
            this.playerHealth.Size = new System.Drawing.Size(157, 15);
            this.playerHealth.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.playerHealth.TabIndex = 1;
            this.playerHealth.Value = 100;
            // 
            // Scorelbl
            // 
            this.Scorelbl.AutoSize = true;
            this.Scorelbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Scorelbl.Location = new System.Drawing.Point(12, 21);
            this.Scorelbl.Name = "Scorelbl";
            this.Scorelbl.Size = new System.Drawing.Size(77, 22);
            this.Scorelbl.TabIndex = 2;
            this.Scorelbl.Text = "Score: 0";
            // 
            // Game
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::SpaceShooter.Properties.Resources.Background_2_Stars;
            this.ClientSize = new System.Drawing.Size(877, 503);
            this.Controls.Add(this.Scorelbl);
            this.Controls.Add(this.playerHealth);
            this.Controls.Add(this.myPlayer);
            this.DoubleBuffered = true;
            this.Name = "Game";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.myPlayer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox myPlayer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ProgressBar playerHealth;
        private System.Windows.Forms.Label Scorelbl;
    }
}

