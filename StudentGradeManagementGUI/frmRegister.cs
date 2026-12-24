using System;
using System.Linq;
using System.Windows.Forms;
using StudentGradeManagementGUI.Data;

namespace StudentGradeManagementGUI
{
    public partial class frmRegister : Form
    {
        private frmLogin loginForm;
        private UserRepository userRepository = new UserRepository();

        public frmRegister(frmLogin login)
        {
            InitializeComponent();
            loginForm = login;
            txtUsername.MaxLength = 50;          // same size as the Username column in the database
            this.AcceptButton = btnRegister;     // pressing Enter clicks the Register button

            // Whenever this form closes (Back button OR the X button), show the login form again.
            // Without this, closing with X would leave the app running with no visible window.
            this.FormClosed += frmRegister_FormClosed;
        }

        private void frmRegister_FormClosed(object? sender, FormClosedEventArgs e)
        {
            loginForm.Show();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter a username.");
                txtUsername.Focus();
                return;
            }
            if (username.Contains(" "))
            {
                MessageBox.Show("Username cannot contain spaces.");
                txtUsername.Focus();
                return;
            }
            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter a password.");
                txtPassword.Focus();
                return;
            }
            if (password.Length < 8 ||
                !password.Any(char.IsUpper) ||
                !password.Any(char.IsLower) ||
                !password.Any(char.IsDigit))
            {
                MessageBox.Show("Password must contain at least 8 characters, including uppercase, lowercase and a number.");
                txtPassword.Focus();
                return;
            }
            if (password != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                if (userRepository.UserExists(username))
                {
                    MessageBox.Show("This username is already taken. Please choose another one.");
                    txtUsername.Focus();
                    txtUsername.SelectAll();
                    return;
                }

                userRepository.AddUser(username, password);
                MessageBox.Show("Registration successful! You can now log in.");
                this.Close();   // FormClosed shows the login form
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                MessageBox.Show("Registration failed. Please check your database connection and try again.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();   // FormClosed shows the login form
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void chkShowConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtConfirmPassword.UseSystemPasswordChar = !chkShowConfirmPassword.Checked;
        }
    }
}
