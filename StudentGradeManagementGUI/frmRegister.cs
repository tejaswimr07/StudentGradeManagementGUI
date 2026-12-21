using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.");
                txtUsername.Focus();
                return;
            }
            if (txtUsername.Text.Contains(" "))
            {
                MessageBox.Show("Username cannot contain spaces.");
                txtUsername.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.");
                txtPassword.Focus();
                return;
            }

            if(txtPassword.Text.Length < 8 ||
    !txtPassword.Text.Any(char.IsUpper) ||
    !txtPassword.Text.Any(char.IsLower) ||
    !txtPassword.Text.Any(char.IsDigit))
{
                MessageBox.Show("Password must contain at least 8 characters, including uppercase, lowercase and a number.");
                txtPassword.Focus();
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.");
                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                userRepository.AddUser(txtUsername.Text.Trim(), txtPassword.Text);
                MessageBox.Show("Registration successful!");
                txtUsername.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                MessageBox.Show("Registration failed. Username may already exist.");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            loginForm.Show();
            this.Close();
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
