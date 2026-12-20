using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SpaceShooter
{
    public partial class GameOver : Form
    {
        public GameOver(bool playerWon, int finalScore)
        {
            InitializeComponent();

            if (playerWon)
            {
                this.BackgroundImage = Properties.Resources.GameWin;
                scorelbl.Text = "Final Score: " + finalScore;
                scorelbl.Visible = true;
            }
            else
            {
                this.BackgroundImage = Properties.Resources.GameOver;
                scorelbl.Text = "Final Score: " + finalScore;
                scorelbl.Visible = true;
            }

            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void exitBtn_Click(object sender, EventArgs e)
        { 
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void resBtn_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
