using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Collections.Generic;

namespace StudentGradeManagementGUI.Data
{
    public class StudentRepository
    {
        private DatabaseConnection db = new DatabaseConnection();
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection connection = db.GetConnection()) 
            {
                connection.Open();
                string query = "SELECT * FROM Students";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student();
                            student.StudentID = Convert.ToInt32(reader["StudentID"]);
                            student.Name = reader["Name"].ToString() ?? "";
                            student.Age = Convert.ToInt32(reader["Age"]);
                            student.Marks1 = Convert.ToDecimal(reader["Marks1"]);
                            student.Marks2 = Convert.ToDecimal(reader["Marks2"]);
                            student.Marks3 = Convert.ToDecimal(reader["Marks3"]);
                            CalculateResults(student);
                            students.Add(student);
                        }
                    }
                }
            }
            return students;
        }
        public Student? GetStudentById(int studentID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Students WHERE StudentID = @StudentID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Student student = new Student();
                            student.StudentID = Convert.ToInt32(reader["StudentID"]);
                            student.Name = reader["Name"].ToString() ?? "";
                            student.Age = Convert.ToInt32(reader["Age"]);
                            student.Marks1 = Convert.ToDecimal(reader["Marks1"]);
                            student.Marks2 = Convert.ToDecimal(reader["Marks2"]);
                            student.Marks3 = Convert.ToDecimal(reader["Marks3"]);
                            CalculateResults(student);
                            return student;
                        }
                    }
                }
            }
            return null;
        }
        public void AddStudent(Student student)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = @"INSERT INTO Students (StudentID, Name, Age, Marks1, Marks2, Marks3) VALUES (@StudentID, @Name, @Age, @Marks1, @Marks2, @Marks3)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = student.StudentID;
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = student.Name;
                    command.Parameters.Add("@Age", SqlDbType.Int).Value = student.Age;
                    command.Parameters.Add("@Marks1", SqlDbType.Decimal).Value = student.Marks1;
                    command.Parameters["@Marks1"].Precision = 5;
                    command.Parameters["@Marks1"].Scale = 2;
                    command.Parameters.Add("@Marks2", SqlDbType.Decimal).Value = student.Marks2;
                    command.Parameters["@Marks2"].Precision = 5;
                    command.Parameters["@Marks2"].Scale = 2;
                    command.Parameters.Add("@Marks3", SqlDbType.Decimal).Value = student.Marks3;
                    command.Parameters["@Marks3"].Precision = 5;
                    command.Parameters["@Marks3"].Scale = 2;
                    command.ExecuteNonQuery();
                }
            }
        }
        public bool UpdateStudent(Student student)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = @"UPDATE Students SET Name = @Name,Age = @Age,Marks1 = @Marks1,Marks2 = @Marks2,Marks3 = @Marks3 WHERE StudentID = @StudentID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = student.StudentID;
                    command.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = student.Name;
                    command.Parameters.Add("@Age", SqlDbType.Int).Value = student.Age;
                    command.Parameters.Add("@Marks1", SqlDbType.Decimal).Value = student.Marks1;
                    command.Parameters["@Marks1"].Precision = 5;
                    command.Parameters["@Marks1"].Scale = 2;
                    command.Parameters.Add("@Marks2", SqlDbType.Decimal).Value = student.Marks2;
                    command.Parameters["@Marks2"].Precision = 5;
                    command.Parameters["@Marks2"].Scale = 2;
                    command.Parameters.Add("@Marks3", SqlDbType.Decimal).Value = student.Marks3;
                    command.Parameters["@Marks3"].Precision = 5;
                    command.Parameters["@Marks3"].Scale = 2;
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        public bool DeleteStudent(int studentID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Students WHERE StudentID = @StudentID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        private void CalculateResults(Student student)
        {
            student.Total = student.Marks1 + student.Marks2 + student.Marks3;

            student.Average = student.Total / 3;

            student.Percentage = student.Total / 3;

            if (student.Percentage >= 90)
                student.Grade = "A+";
            else if (student.Percentage >= 80)
                student.Grade = "A";
            else if (student.Percentage >= 70)
                student.Grade = "B";
            else if (student.Percentage >= 60)
                student.Grade = "C";
            else if (student.Percentage >= 50)
                student.Grade = "D";
            else
                student.Grade = "F";
        }
        public bool StudentExists(int studentID)
        {
            using (SqlConnection connection = db.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Students WHERE StudentID = @StudentID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentID", SqlDbType.Int).Value = studentID;
                    int count = Convert.ToInt32(command.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}