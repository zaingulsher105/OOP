using EZInput;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace SpaceShooter
{
    public partial class Game : Form
    {
        List<PictureBox> fires = new List<PictureBox>();
        List<PictureBox> enemyFires = new List<PictureBox>();
        PictureBox enemyBlack;
        PictureBox enemyBlue;
        Random rand = new Random();
        string enemyBlackDirection = "MovingRight";
        string enemyBlueDirection = "MovingLeft";
        int enemyBlackLastTimeToFire = 0;
        int enemyBlueLastTimeToFire = 0;
        int enemyBlackTimeToFire = 30;
        int enemyBlueTimeToFire = 40;
        bool isBlackLive = true;
        bool isBlueLive = true;
        List<PictureBox> meteors = new List<PictureBox>();
        int lastMeteoroidGenerationTime = 0;
        int meteoroidGenerationTime = 50;
        int score = 0;
        public Game()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                myPlayer.Left -= 15;

                if (myPlayer.Left < 0)
                {
                    myPlayer.Left = 0;
                }

            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                myPlayer.Left += 15;

                if (myPlayer.Right > this.ClientSize.Width)
                {
                    myPlayer.Left = this.ClientSize.Width - myPlayer.Width;
                }
            }
            if (Keyboard.IsKeyPressed(Key.UpArrow))
            {
                myPlayer.Top -= 15;

                if (myPlayer.Top < 0)
                {
                    myPlayer.Top = 0;
                }

            }
            if (Keyboard.IsKeyPressed(Key.DownArrow))
            {
                myPlayer.Top += 15;
                if (myPlayer.Bottom > this.ClientSize.Height)
                {
                    myPlayer.Top = this.ClientSize.Height - myPlayer.Height;
                }
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image img = Properties.Resources.laserRed04;
                PictureBox pbFire = createFire(img, myPlayer);
                fires.Add(pbFire);
                this.Controls.Add(pbFire);
            }

            foreach (PictureBox fire in fires.ToList())
            {
                fire.Top -= 20;
                if (fire.Bottom < 0)
                {
                    fires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }

            // Collision Detection of Player Bullets with Enemy

            foreach (PictureBox bullets in fires.ToList())
            {
                if (isBlackLive && bullets.Bounds.IntersectsWith(enemyBlack.Bounds))
                {
                    enemyBlack.Hide();
                    isBlackLive = false;

                    // Increase Score
                    score += 50;
                    Scorelbl.Text = "Score: " + score;

                    fires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();
                }
                else if (isBlueLive && bullets.Bounds.IntersectsWith(enemyBlue.Bounds))
                {
                    enemyBlue.Hide();
                    isBlueLive = false;

                    // Increase Score
                    score += 50;
                    Scorelbl.Text = "Score: " + score;

                    fires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();
                }
            }

            // Game Win

            if (isBlackLive == false && isBlueLive == false)
            {
                ShowGameEnd(true);
                return;
            }

            //Moving Enemy Ship
            if (isBlackLive)
            {
                moveEnemy(enemyBlack, ref enemyBlackDirection);
            }

            if (isBlueLive)
            {
                moveEnemy(enemyBlue, ref enemyBlueDirection);
            }
           
            // Creating Enemy Fire
            enemyBlackLastTimeToFire++;
            enemyBlueLastTimeToFire++;

            if (isBlueLive && enemyBlueLastTimeToFire >= enemyBlueTimeToFire)
            {
                Image fireImage = Properties.Resources.enemyLaser01;

                PictureBox pbFire = createFire(fireImage, enemyBlue);

                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);

                enemyBlueLastTimeToFire = 0;
            }

            if (isBlackLive && enemyBlackLastTimeToFire >= enemyBlackTimeToFire)
            {
                Image fireImage = Properties.Resources.enemyLaser02;

                PictureBox pbFire = createFire(fireImage, enemyBlack);

                enemyFires.Add(pbFire);
                this.Controls.Add(pbFire);

                enemyBlackLastTimeToFire = 0;
            }

            foreach (PictureBox fire in enemyFires.ToList())
            {
                fire.Top += 10;

                if (fire.Top > this.ClientSize.Height)
                {
                    enemyFires.Remove(fire);
                    this.Controls.Remove(fire);
                    fire.Dispose();
                }
            }

            // Collision Detection between Enemy Bullets and Player

            foreach (PictureBox bullets in enemyFires.ToList())
            {
                if (bullets.Bounds.IntersectsWith(myPlayer.Bounds))
                {
                    enemyFires.Remove(bullets);
                    this.Controls.Remove(bullets);
                    bullets.Dispose();

                    // Decrease Player Health
                    if (playerHealth.Value > 0)
                    {
                        playerHealth.Value -= 10;
                    }

                    if (playerHealth.Value == 0)
                    {
                        ShowGameEnd(false);
                        return;
                    }
                }
            }

            // Meteroid Generation
            lastMeteoroidGenerationTime++;

            if (lastMeteoroidGenerationTime >= meteoroidGenerationTime)
            {
                Image img = Properties.Resources.meteorBrown03;

                PictureBox meteor = createMeteor(img);

                meteors.Add(meteor);
                this.Controls.Add(meteor);

                lastMeteoroidGenerationTime = 0;
            }

            foreach (PictureBox meteor in meteors.ToList())
            {
                meteor.Top += 5;

                if (meteor.Top > this.ClientSize.Height)
                {
                    meteors.Remove(meteor);
                    this.Controls.Remove(meteor);
                    meteor.Dispose();
                }
            }

            // Collision Detection of Player Bullets with Meteors

            foreach (PictureBox bullets in fires.ToList())
            {
                foreach (PictureBox meteor in meteors.ToList())
                {
                    if (bullets.Bounds.IntersectsWith(meteor.Bounds))
                    {
                        // Increase Score
                        score += 5;

                        Scorelbl.Text = "Score: " + score;

                        // Remove Bullet
                        fires.Remove(bullets);
                        this.Controls.Remove(bullets);
                        bullets.Dispose();

                        // Remove Meteor
                        meteors.Remove(meteor);
                        this.Controls.Remove(meteor);
                        meteor.Dispose();

                        break;
                    }
                }
            }

            // Collision Detection between Meteors and Player

            foreach (PictureBox meteor in meteors.ToList())
            {
                if (meteor.Bounds.IntersectsWith(myPlayer.Bounds))
                {
                    // Decrease Player Health

                    if (playerHealth.Value > 0)
                    {
                        playerHealth.Value -= 10;
                    }

                    // Remove Meteor

                    meteors.Remove(meteor);
                    this.Controls.Remove(meteor);
                    meteor.Dispose();

                    // Game Over

                    if (playerHealth.Value == 0)
                    {
                        ShowGameEnd(false);
                        return;
                    }
                }
            }
        }
        private PictureBox createEnemy(Image img)
        {

            PictureBox pbEnemy = new PictureBox();
           
            int left = rand.Next(30, this.ClientSize.Width - img.Width);
            int top = rand.Next(5, img.Height + 20);
           
            pbEnemy.Left = left;
            pbEnemy.Top = top;
            pbEnemy.Height = 50;
            pbEnemy.Width = 60;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.SizeMode = PictureBoxSizeMode.StretchImage;
            pbEnemy.Image = img;
            return pbEnemy;
        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            enemyBlack = createEnemy(Properties.Resources.enemyBlack1);
            enemyBlue = createEnemy(Properties.Resources.enemyBlue1);
            this.Controls.Add(enemyBlack);
            this.Controls.Add(enemyBlue);
            
        }
        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left = enemy.Left + 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left = enemy.Left - 10;
            }
            if ((enemy.Left + enemy.Width) > this.ClientSize.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }
        private PictureBox createFire(Image fireImage, PictureBox source)
        {
            PictureBox pbFire = new PictureBox();
            pbFire.Image = fireImage;
            pbFire.Width = 5;
            pbFire.Height = 16;
            pbFire.BackColor = Color.Transparent;
            System.Drawing.Point fireLocation;
            fireLocation = new System.Drawing.Point();
            fireLocation.X = source.Left + (source.Width / 2) - 5;
            fireLocation.Y = source.Top;
            pbFire.Location = fireLocation;
            return pbFire;
        }
        private PictureBox createMeteor(Image img)
        {
            PictureBox meteor = new PictureBox();

            meteor.Width = 40;
            meteor.Height = 40;
            meteor.Image = img;
            meteor.SizeMode = PictureBoxSizeMode.StretchImage;
            meteor.BackColor = Color.Transparent;
            meteor.Left = rand.Next(0, this.ClientSize.Width - meteor.Width);
            meteor.Top = 0;
            return meteor;
        }
        private void ShowGameEnd(bool playerWon)
        {
            timer1.Stop();

            GameOver gameEnd = new GameOver(playerWon, score);

            DialogResult result = gameEnd.ShowDialog();

            if (result == DialogResult.Retry)
            {
                Application.Restart();
            }
            else
            {
                Application.Exit();
            }
        }

        
    }
}

