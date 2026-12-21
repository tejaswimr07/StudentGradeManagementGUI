using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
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
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter your username.");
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
                MessageBox.Show("Please enter your password.");
                txtPassword.Focus();
                return;
            }
            try
            {
                if (userRepository.ValidateUser(txtUsername.Text.Trim(), txtPassword.Text))
                {
                    MessageBox.Show("Login successful!");

                    frmStudentManagement studentForm = new frmStudentManagement(this, txtUsername.Text.Trim());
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
