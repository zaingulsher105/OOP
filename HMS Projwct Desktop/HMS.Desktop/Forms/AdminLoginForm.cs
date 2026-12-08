using HMS.Desktop.Utils;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace HMS.Desktop.Forms
{
    public partial class AdminLoginForm : Form
    {
        private const int MaxAttempts = 3;
        private int attempts = 0;

        public AdminLoginForm()
        {
            InitializeComponent();
        }

        private void PerformLogin()
        {
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                if (string.IsNullOrEmpty(username))
                {
                    usernameBox.ForeColor = Color.Red;
                }
                if (string.IsNullOrEmpty(password))
                {
                    passwordBox.ForeColor = Color.Red;
                }
                statusLabel.Text = "Please enter both username and password.";
                return;
            }

            if (username == "admin" && password == "1234")
            {
                Logger.Log("Admin logged in successfully.");
                DialogResult = DialogResult.OK;
                Close();
                return;
            }

            attempts++;
            Logger.Log($"Failed admin login attempt {attempts} for username '{username}'.");

            if (attempts >= MaxAttempts)
            {
                MessageBox.Show(
                    "Maximum login attempts reached.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            statusLabel.Text = $"Wrong username or password. Attempts left: {MaxAttempts - attempts}";
            passwordBox.Clear();
            passwordBox.Focus();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void showPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            passwordBox.UseSystemPasswordChar = !showPasswordCheckBox.Checked;
        }

        private void InputBox_TextChanged(object sender, EventArgs e)
        {
            if (sender is TextBox box)
            {
                box.ForeColor = Color.Black;
            }
            statusLabel.Text = string.Empty;
        }

        private void usernameBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                passwordBox.Focus();
            }
        }

        private void passwordBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PerformLogin();
            }
        }
    }
}
