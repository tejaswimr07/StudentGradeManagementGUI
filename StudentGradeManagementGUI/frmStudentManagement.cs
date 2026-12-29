using StudentGradeManagementGUI.Data;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace StudentGradeManagementGUI
{
    public partial class frmStudentManagement : Form
    {
        private StudentRepository repository = new StudentRepository();
        private frmLogin loginForm;
        public frmStudentManagement(frmLogin login, string username)
        {
            InitializeComponent();
            loginForm = login;
            lblWelcome.Text = "Welcome, " + username + "!";
            LoadStudentsFromDatabase();
            dgvStudents.Visible = false;
            this.FormClosed += frmStudentManagement_FormClosed;
        }
        private void frmStudentManagement_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        // VALIDATE STUDENT DETAILS

        private bool ValidateStudentDetails(out string name, out int age, out decimal marks1, out decimal marks2, out decimal marks3)
        {
            name = txtName.Text.Trim();
            age = 0;
            marks1 = 0;
            marks2 = 0;
            marks3 = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter Student Name.");
                txtName.Focus();
                return false;
            }

            if (!int.TryParse(txtAge.Text, out age) || age <= 0 || age > 100)
            {
                MessageBox.Show("Enter a valid age between 1 and 100.");
                txtAge.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMarks1.Text, out marks1) || marks1 < 0 || marks1 > 100)
            {
                MessageBox.Show("Subject 1 marks must be between 0 and 100.");
                txtMarks1.Focus();
                return false;
            }

            if (decimal.Round(marks1, 2) != marks1)
            {
                MessageBox.Show("Subject 1 marks cannot have more than 2 decimal places.");
                txtMarks1.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMarks2.Text, out marks2) || marks2 < 0 || marks2 > 100)
            {
                MessageBox.Show("Subject 2 marks must be between 0 and 100.");
                txtMarks2.Focus();
                return false;
            }

            if (decimal.Round(marks2, 2) != marks2)
            {
                MessageBox.Show("Subject 2 marks cannot have more than 2 decimal places.");
                txtMarks2.Focus();
                return false;
            }

            if (!decimal.TryParse(txtMarks3.Text, out marks3) || marks3 < 0 || marks3 > 100)
            {
                MessageBox.Show("Subject 3 marks must be between 0 and 100.");
                txtMarks3.Focus();
                return false;
            }

            if (decimal.Round(marks3, 2) != marks3)
            {
                MessageBox.Show("Subject 3 marks cannot have more than 2 decimal places.");
                txtMarks3.Focus();
                return false;
            }

            return true;
        }

        // DISPLAY STUDENT RESULTS IN TEXTBOXES
        private void DisplayResults(Student student)
        {
            txtTotal.Text = student.Total.ToString();
            txtAverage.Text = student.Average.ToString("0.00");
            txtPercentage.Text = student.Percentage.ToString("0.00") + "%";
            txtGrade.Text = student.Grade;
        }
        // CLEAR ALL FIELDS
        private void ClearFields()
        {
            txtStudentID.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtMarks1.Clear();
            txtMarks2.Clear();
            txtMarks3.Clear();
            txtTotal.Clear();
            txtAverage.Clear();
            txtPercentage.Clear();
            txtGrade.Clear();
            txtSearchID.Clear();
            txtDeleteID.Clear();
            dgvStudents.Rows.Clear();
            dgvStudents.Visible = false;
            dgvStudents.ClearSelection();
            txtStudentID.Focus();
        }
        // LOAD STUDENTS FROM DATABASE
        private void LoadStudentsFromDatabase()
        {
            try
            {
                var students = repository.GetAllStudents();
                dgvStudents.Rows.Clear();
                foreach (Student student in students)
                {
                    dgvStudents.Rows.Add(student.StudentID, student.Name, student.Age, student.Marks1, student.Marks2, student.Marks3, student.Total, student.Average.ToString("0.00"), student.Percentage.ToString("0.00") + "%", student.Grade);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load student records. Please check your database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }
        // ADD STUDENT
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int studentID;
            if (!int.TryParse(txtStudentID.Text, out studentID) || studentID <= 0)
            {
                MessageBox.Show("Enter a valid positive Student ID.");
                txtStudentID.Focus();
                return;
            }
            try
            {
                if (repository.StudentExists(studentID))
                {
                    MessageBox.Show("Student ID already exists! Try a different ID.");
                    txtStudentID.Focus();
                    txtStudentID.SelectAll();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to verify Student ID. Please check your database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return;
            }
            // VALIDATE STUDENT DETAILS
            string name;
            int age;
            decimal marks1, marks2, marks3;
            if (!ValidateStudentDetails(out name, out age, out marks1, out marks2, out marks3))
            {
                return;
            }
            // CREATE STUDENT OBJECT
            Student student = new Student();
            student.StudentID = studentID;
            student.Name = name;
            student.Age = age;
            student.Marks1 = marks1;
            student.Marks2 = marks2;
            student.Marks3 = marks3;
            student.CalculateResults();
            // SAVE STUDENT TO DATABASE
            try
            {
                repository.AddStudent(student);
                LoadStudentsFromDatabase();
                DisplayResults(student);
                MessageBox.Show("Student Added Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add student. Please check your database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }
        // CLEAR FIELDS
        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to clear all fields?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ClearFields();
            }
        }
        // VIEW ALL STUDENTS
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            LoadStudentsFromDatabase();
            dgvStudents.Visible = true;
        }
        // SEARCH STUDENT
        private void btnSearch_Click(object sender, EventArgs e)
        {
            int searchID;
            if (!int.TryParse(txtSearchID.Text, out searchID) || searchID <= 0)
            {
                MessageBox.Show("Enter a valid Student ID.");
                txtSearchID.Focus();
                txtSearchID.SelectAll();
                return;
            }
            try
            {
                Student? student = repository.GetStudentById(searchID);
                if (student == null)
                {
                    MessageBox.Show("Student not found!");
                    txtSearchID.Focus();
                    txtSearchID.SelectAll();
                    return;
                }
                txtStudentID.Text = student.StudentID.ToString();
                txtName.Text = student.Name;
                txtAge.Text = student.Age.ToString();
                txtMarks1.Text = student.Marks1.ToString();
                txtMarks2.Text = student.Marks2.ToString();
                txtMarks3.Text = student.Marks3.ToString();
                DisplayResults(student);
                dgvStudents.Rows.Clear();
                dgvStudents.Rows.Add(student.StudentID, student.Name, student.Age, student.Marks1, student.Marks2, student.Marks3, student.Total, student.Average.ToString("0.00"), student.Percentage.ToString("0.00") + "%", student.Grade);
                dgvStudents.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to search for the student. Please check the database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                txtSearchID.Focus();
                txtSearchID.SelectAll();
            }
        }
        // UPDATE STUDENT
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int studentID;
            if (!int.TryParse(txtStudentID.Text, out studentID) || studentID <= 0)
            {
                MessageBox.Show("Enter a valid Student ID.");
                txtStudentID.Focus();
                return;
            }
            // CHECK WHETHER STUDENT EXISTS
            try
            {
                if (!repository.StudentExists(studentID))
                {
                    MessageBox.Show("Student not found!");
                    txtStudentID.Focus();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to verify student details. Please check your database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return;
            }
            // VALIDATE STUDENT DETAILS
            string name;
            int age;
            decimal marks1, marks2, marks3;
            if (!ValidateStudentDetails(out name, out age, out marks1, out marks2, out marks3))
            {
                return;
            }
            // CREATE STUDENT OBJECT
            Student student = new Student();
            student.StudentID = studentID;
            student.Name = name;
            student.Age = age;
            student.Marks1 = marks1;
            student.Marks2 = marks2;
            student.Marks3 = marks3;
            student.CalculateResults();
            // UPDATE STUDENT IN DATABASE
            try
            {
                bool updated = repository.UpdateStudent(student);
                if (!updated)
                {
                    MessageBox.Show("Student not found!");
                    return;
                }
                LoadStudentsFromDatabase();
                DisplayResults(student);
                MessageBox.Show("Student Updated Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update student. Please check your database connection.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                System.Diagnostics.Debug.WriteLine(ex.ToString());
            }
        }
        // DELETE STUDENT

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtDeleteID.Text, out int studentID) || studentID <= 0)
            {
                MessageBox.Show("Enter a valid Student ID.");
                txtDeleteID.Focus();
                return;
            }

            try
            {
                if (!repository.StudentExists(studentID))
                {
                    MessageBox.Show("Student ID not found.");
                    txtDeleteID.Focus();
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this student?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (repository.DeleteStudent(studentID))
                    {
                        LoadStudentsFromDatabase();
                        txtDeleteID.Clear();
                        txtDeleteID.Focus();
                        MessageBox.Show("Student deleted successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                MessageBox.Show("Unable to delete student. Please try again.");
            }
        }

        private void txtStudentID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtAge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void txtMarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox txt = (TextBox)sender;

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && txt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }
        private void txtSearchID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void txtDeleteID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                loginForm.Show();
                this.FormClosed -= frmStudentManagement_FormClosed;
                this.Close();
            }
        }
        private void frmStudentManagement_Load(object sender, EventArgs e)
        {

        }

    }
}
