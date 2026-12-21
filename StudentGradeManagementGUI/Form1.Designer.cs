namespace StudentGradeManagementGUI
{
    partial class frmStudentManagement
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubTitle = new Label();
            grpStudentDetails = new GroupBox();
            txtMarks3 = new TextBox();
            txtMarks2 = new TextBox();
            txtMarks1 = new TextBox();
            txtAge = new TextBox();
            lblMarks3 = new Label();
            lblMarks2 = new Label();
            lblMarks1 = new Label();
            lblAge = new Label();
            lblName = new Label();
            txtName = new TextBox();
            txtStudentID = new TextBox();
            lblStudentID = new Label();
            grpResults = new GroupBox();
            txtGrade = new TextBox();
            txtPercentage = new TextBox();
            txtAverage = new TextBox();
            txtTotal = new TextBox();
            lblGrade = new Label();
            lblPercentage = new Label();
            lblAverage = new Label();
            lblTotal = new Label();
            lblSearch = new Label();
            txtSearchID = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnViewAll = new Button();
            dgvStudents = new DataGridView();
            colStudentID = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            colMarks1 = new DataGridViewTextBoxColumn();
            colMarks2 = new DataGridViewTextBoxColumn();
            colMarks3 = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colAverage = new DataGridViewTextBoxColumn();
            colPercentage = new DataGridViewTextBoxColumn();
            colGrade = new DataGridViewTextBoxColumn();
            btnSearch = new Button();
            label1 = new Label();
            txtDeleteID = new TextBox();
            btnLogout = new Button();
            lblWelcome = new Label();
            grpStudentDetails.SuspendLayout();
            grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.MidnightBlue;
            lblTitle.Location = new Point(393, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(619, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STUDENT MANAGEMENT SYSTEM";
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTitle.ForeColor = Color.DimGray;
            lblSubTitle.Location = new Point(496, 59);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(338, 25);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Student Records and Grade Management";
            // 
            // grpStudentDetails
            // 
            grpStudentDetails.BackColor = Color.White;
            grpStudentDetails.Controls.Add(txtMarks3);
            grpStudentDetails.Controls.Add(txtMarks2);
            grpStudentDetails.Controls.Add(txtMarks1);
            grpStudentDetails.Controls.Add(txtAge);
            grpStudentDetails.Controls.Add(lblMarks3);
            grpStudentDetails.Controls.Add(lblMarks2);
            grpStudentDetails.Controls.Add(lblMarks1);
            grpStudentDetails.Controls.Add(lblAge);
            grpStudentDetails.Controls.Add(lblName);
            grpStudentDetails.Controls.Add(txtName);
            grpStudentDetails.Controls.Add(txtStudentID);
            grpStudentDetails.Controls.Add(lblStudentID);
            grpStudentDetails.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpStudentDetails.ForeColor = Color.MidnightBlue;
            grpStudentDetails.Location = new Point(12, 112);
            grpStudentDetails.Name = "grpStudentDetails";
            grpStudentDetails.Size = new Size(304, 310);
            grpStudentDetails.TabIndex = 2;
            grpStudentDetails.TabStop = false;
            grpStudentDetails.Text = "Student Details";
            // 
            // txtMarks3
            // 
            txtMarks3.BackColor = Color.White;
            txtMarks3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMarks3.ForeColor = Color.Black;
            txtMarks3.Location = new Point(155, 258);
            txtMarks3.Name = "txtMarks3";
            txtMarks3.Size = new Size(125, 30);
            txtMarks3.TabIndex = 6;
            txtMarks3.KeyPress += txtMarks_KeyPress;
            // 
            // txtMarks2
            // 
            txtMarks2.BackColor = Color.White;
            txtMarks2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMarks2.ForeColor = Color.Black;
            txtMarks2.Location = new Point(155, 212);
            txtMarks2.Name = "txtMarks2";
            txtMarks2.Size = new Size(125, 30);
            txtMarks2.TabIndex = 6;
            txtMarks2.KeyPress += txtMarks_KeyPress;
            // 
            // txtMarks1
            // 
            txtMarks1.BackColor = Color.White;
            txtMarks1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMarks1.ForeColor = Color.Black;
            txtMarks1.Location = new Point(155, 169);
            txtMarks1.Name = "txtMarks1";
            txtMarks1.Size = new Size(125, 30);
            txtMarks1.TabIndex = 6;
            txtMarks1.KeyPress += txtMarks_KeyPress;
            // 
            // txtAge
            // 
            txtAge.BackColor = Color.White;
            txtAge.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAge.ForeColor = Color.Black;
            txtAge.Location = new Point(155, 119);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(125, 30);
            txtAge.TabIndex = 5;
            txtAge.KeyPress += txtAge_KeyPress;
            // 
            // lblMarks3
            // 
            lblMarks3.AutoSize = true;
            lblMarks3.Location = new Point(20, 258);
            lblMarks3.Name = "lblMarks3";
            lblMarks3.Size = new Size(84, 25);
            lblMarks3.TabIndex = 4;
            lblMarks3.Text = "Marks 3:";
            lblMarks3.Click += label5_Click;
            // 
            // lblMarks2
            // 
            lblMarks2.AutoSize = true;
            lblMarks2.Location = new Point(20, 219);
            lblMarks2.Name = "lblMarks2";
            lblMarks2.Size = new Size(84, 25);
            lblMarks2.TabIndex = 4;
            lblMarks2.Text = "Marks 2:";
            lblMarks2.Click += label5_Click;
            // 
            // lblMarks1
            // 
            lblMarks1.AutoSize = true;
            lblMarks1.Location = new Point(20, 172);
            lblMarks1.Name = "lblMarks1";
            lblMarks1.Size = new Size(84, 25);
            lblMarks1.TabIndex = 4;
            lblMarks1.Text = "Marks 1:";
            lblMarks1.Click += label5_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(20, 126);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(51, 25);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age:";
            lblAge.Click += label5_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 80);
            lblName.Name = "lblName";
            lblName.Size = new Size(67, 25);
            lblName.TabIndex = 3;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.BackColor = Color.White;
            txtName.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.ForeColor = Color.Black;
            txtName.Location = new Point(155, 73);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 30);
            txtName.TabIndex = 2;
            // 
            // txtStudentID
            // 
            txtStudentID.BackColor = Color.White;
            txtStudentID.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStudentID.ForeColor = Color.Black;
            txtStudentID.Location = new Point(155, 32);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(125, 30);
            txtStudentID.TabIndex = 1;
            txtStudentID.KeyPress += txtStudentID_KeyPress;
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Location = new Point(20, 32);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(108, 25);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID:";
            // 
            // grpResults
            // 
            grpResults.BackColor = Color.White;
            grpResults.Controls.Add(txtGrade);
            grpResults.Controls.Add(txtPercentage);
            grpResults.Controls.Add(txtAverage);
            grpResults.Controls.Add(txtTotal);
            grpResults.Controls.Add(lblGrade);
            grpResults.Controls.Add(lblPercentage);
            grpResults.Controls.Add(lblAverage);
            grpResults.Controls.Add(lblTotal);
            grpResults.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpResults.ForeColor = Color.MidnightBlue;
            grpResults.Location = new Point(345, 112);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(325, 227);
            grpResults.TabIndex = 3;
            grpResults.TabStop = false;
            grpResults.Text = "Academic Details";
            // 
            // txtGrade
            // 
            txtGrade.BackColor = Color.White;
            txtGrade.Location = new Point(161, 173);
            txtGrade.Name = "txtGrade";
            txtGrade.ReadOnly = true;
            txtGrade.Size = new Size(125, 31);
            txtGrade.TabIndex = 4;
            // 
            // txtPercentage
            // 
            txtPercentage.BackColor = Color.White;
            txtPercentage.Location = new Point(161, 128);
            txtPercentage.Name = "txtPercentage";
            txtPercentage.ReadOnly = true;
            txtPercentage.Size = new Size(125, 31);
            txtPercentage.TabIndex = 0;
            // 
            // txtAverage
            // 
            txtAverage.BackColor = Color.White;
            txtAverage.Location = new Point(161, 88);
            txtAverage.Name = "txtAverage";
            txtAverage.ReadOnly = true;
            txtAverage.Size = new Size(125, 31);
            txtAverage.TabIndex = 0;
            // 
            // txtTotal
            // 
            txtTotal.BackColor = Color.White;
            txtTotal.Location = new Point(161, 37);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(125, 31);
            txtTotal.TabIndex = 0;
            // 
            // lblGrade
            // 
            lblGrade.AutoSize = true;
            lblGrade.Location = new Point(31, 176);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(68, 25);
            lblGrade.TabIndex = 3;
            lblGrade.Text = "Grade:";
            // 
            // lblPercentage
            // 
            lblPercentage.AutoSize = true;
            lblPercentage.Location = new Point(31, 131);
            lblPercentage.Name = "lblPercentage";
            lblPercentage.Size = new Size(112, 25);
            lblPercentage.TabIndex = 2;
            lblPercentage.Text = "Percentage:";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Location = new Point(31, 91);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(88, 25);
            lblAverage.TabIndex = 1;
            lblAverage.Text = "Average:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(31, 44);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(116, 25);
            lblTotal.TabIndex = 0;
            lblTotal.Text = "Total Marks:";
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(721, 130);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(185, 23);
            lblSearch.TabIndex = 4;
            lblSearch.Text = "Search By Student ID:";
            // 
            // txtSearchID
            // 
            txtSearchID.Location = new Point(935, 123);
            txtSearchID.Name = "txtSearchID";
            txtSearchID.Size = new Size(125, 30);
            txtSearchID.TabIndex = 5;
            txtSearchID.KeyPress += txtSearchID_KeyPress;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.SeaGreen;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(760, 231);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(146, 29);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.RoyalBlue;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(923, 231);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(146, 29);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update Student";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(1088, 179);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(71, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.DimGray;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(923, 273);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(146, 29);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnViewAll
            // 
            btnViewAll.BackColor = Color.SteelBlue;
            btnViewAll.FlatAppearance.BorderSize = 0;
            btnViewAll.FlatStyle = FlatStyle.Flat;
            btnViewAll.ForeColor = Color.White;
            btnViewAll.Location = new Point(885, 308);
            btnViewAll.Name = "btnViewAll";
            btnViewAll.Size = new Size(94, 31);
            btnViewAll.TabIndex = 10;
            btnViewAll.Text = "View All";
            btnViewAll.UseVisualStyleBackColor = false;
            btnViewAll.Click += btnViewAll_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = Color.White;
            dgvStudents.BorderStyle = BorderStyle.Fixed3D;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colStudentID, colName, colAge, colMarks1, colMarks2, colMarks3, colTotal, colAverage, colPercentage, colGrade });
            dgvStudents.GridColor = Color.LightGray;
            dgvStudents.Location = new Point(12, 455);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(1460, 295);
            dgvStudents.TabIndex = 11;
            // 
            // colStudentID
            // 
            colStudentID.FillWeight = 96.25671F;
            colStudentID.HeaderText = "Student ID";
            colStudentID.MinimumWidth = 6;
            colStudentID.Name = "colStudentID";
            colStudentID.ReadOnly = true;
            // 
            // colName
            // 
            colName.FillWeight = 100.415878F;
            colName.HeaderText = "Student Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colAge
            // 
            colAge.FillWeight = 100.415878F;
            colAge.HeaderText = "Age";
            colAge.MinimumWidth = 6;
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            // 
            // colMarks1
            // 
            colMarks1.FillWeight = 100.415878F;
            colMarks1.HeaderText = "Subject 1";
            colMarks1.MinimumWidth = 6;
            colMarks1.Name = "colMarks1";
            colMarks1.ReadOnly = true;
            // 
            // colMarks2
            // 
            colMarks2.FillWeight = 100.415878F;
            colMarks2.HeaderText = "Subject 2";
            colMarks2.MinimumWidth = 6;
            colMarks2.Name = "colMarks2";
            colMarks2.ReadOnly = true;
            // 
            // colMarks3
            // 
            colMarks3.FillWeight = 100.415878F;
            colMarks3.HeaderText = "Subject 3";
            colMarks3.MinimumWidth = 6;
            colMarks3.Name = "colMarks3";
            colMarks3.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 100.415878F;
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colAverage
            // 
            colAverage.FillWeight = 100.415878F;
            colAverage.HeaderText = "Average";
            colAverage.MinimumWidth = 6;
            colAverage.Name = "colAverage";
            colAverage.ReadOnly = true;
            // 
            // colPercentage
            // 
            colPercentage.FillWeight = 100.415878F;
            colPercentage.HeaderText = "Percentage";
            colPercentage.MinimumWidth = 6;
            colPercentage.Name = "colPercentage";
            colPercentage.ReadOnly = true;
            // 
            // colGrade
            // 
            colGrade.FillWeight = 100.415878F;
            colGrade.HeaderText = "Grade";
            colGrade.MinimumWidth = 6;
            colGrade.Name = "colGrade";
            colGrade.ReadOnly = true;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.MidnightBlue;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(1088, 124);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(71, 29);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(721, 185);
            label1.Name = "label1";
            label1.Size = new Size(181, 23);
            label1.TabIndex = 13;
            label1.Text = "Student ID to Delete:";
            // 
            // txtDeleteID
            // 
            txtDeleteID.Location = new Point(935, 182);
            txtDeleteID.Name = "txtDeleteID";
            txtDeleteID.Size = new Size(125, 30);
            txtDeleteID.TabIndex = 14;
            txtDeleteID.KeyPress += txtDeleteID_KeyPress;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(1044, 59);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(115, 29);
            btnLogout.TabIndex = 15;
            btnLogout.Text = "↪ Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.ForeColor = Color.DarkBlue;
            lblWelcome.Location = new Point(1241, 31);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(84, 23);
            lblWelcome.TabIndex = 16;
            lblWelcome.Text = "Welcome";
            // 
            // frmStudentManagement
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1505, 751);
            Controls.Add(lblWelcome);
            Controls.Add(btnLogout);
            Controls.Add(txtDeleteID);
            Controls.Add(label1);
            Controls.Add(btnSearch);
            Controls.Add(dgvStudents);
            Controls.Add(btnViewAll);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtSearchID);
            Controls.Add(lblSearch);
            Controls.Add(grpResults);
            Controls.Add(grpStudentDetails);
            Controls.Add(lblSubTitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmStudentManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Grade Management System";
            grpStudentDetails.ResumeLayout(false);
            grpStudentDetails.PerformLayout();
            grpResults.ResumeLayout(false);
            grpResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubTitle;
        private GroupBox grpStudentDetails;
        private TextBox txtMarks3;
        private TextBox txtMarks2;
        private TextBox txtMarks1;
        private TextBox txtAge;
        private Label lblAge;
        private Label lblName;
        private TextBox txtName;
        private TextBox txtStudentID;
        private Label lblStudentID;
        private Label lblMarks3;
        private Label lblMarks2;
        private Label lblMarks1;
        private GroupBox grpResults;
        private TextBox txtGrade;
        private TextBox txtPercentage;
        private TextBox txtAverage;
        private TextBox txtTotal;
        private Label lblGrade;
        private Label lblPercentage;
        private Label lblAverage;
        private Label lblTotal;
        private Label lblSearch;
        private TextBox txtSearchID;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnViewAll;
        private DataGridView dgvStudents;
        private Button btnSearch;
        private Label label1;
        private TextBox txtDeleteID;
        private Button btnLogout;
        private DataGridViewTextBoxColumn colStudentID;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colAge;
        private DataGridViewTextBoxColumn colMarks1;
        private DataGridViewTextBoxColumn colMarks2;
        private DataGridViewTextBoxColumn colMarks3;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colAverage;
        private DataGridViewTextBoxColumn colPercentage;
        private DataGridViewTextBoxColumn colGrade;
        private Label lblWelcome;
    }
}
