using System;
using System.Windows.Forms;
using StudentGradeManagementGUI.Data;

namespace StudentGradeManagementGUI
{
    public partial class frmLogin : Form
    {
        private UserRepository userRepository = new UserRepository();

        public frmLogin()
        {
            InitializeComponent();
            txtUsername.MaxLength = 50;     // same size as the Username column in the database
            this.AcceptButton = btnLogin;   // pressing Enter clicks the Login button
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.");
                txtUsername.Focus();
                return;
            }
            if (username.Contains(" "))
            {
                MessageBox.Show("Username cannot contain spaces.");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            try
            {
                if (userRepository.ValidateUser(username, password))
                {
                    frmStudentManagement studentForm = new frmStudentManagement(this, username);

                    // Clear the password so it is not still in the box after logout
                    txtPassword.Clear();
                    chkShowPassword.Checked = false;

                    studentForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                MessageBox.Show("Unable to connect to the database. Please try again.");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister registerForm = new frmRegister(this);
            registerForm.Show();
            this.Hide();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
    }
}
