# Student Grade Management System

A C# Windows Forms application for managing student records, calculating grades, and storing information in a SQL Server database.

## Features

- User Login and Registration
- Secure password hashing using PBKDF2
- Add new student records
- View all student records
- Search students by ID
- Update student details
- Delete student records
- Automatic calculation of total marks, average, percentage, and grade
- Input validation
- SQL Server database integration
- Logout functionality

## Technologies Used

- C#
- .NET Windows Forms
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio 2026

## Database Setup

1. Open SQL Server Management Studio.
2. Open `StudentGradeDb.sql`.
3. Execute the script to create the database tables.
4. Update the connection string in `DatabaseConnection.cs` if your SQL Server instance is different.

## Login and Registration

- New users can create an account using the registration form.
- Registered users can log in to access the application.
- Passwords are stored as salted PBKDF2 hashes.

## Project Structure

- `Data/` – Database repository classes.
  - `StudentRepository.cs` – Student database operations.
  - `UserRepository.cs` – User authentication and registration.
- `Student.cs` – Student model.
- `DatabaseConnection.cs` – SQL Server connection.
- `PasswordHelper.cs` – Password hashing.
- `frmLogin.cs` – Login form.
- `frmRegister.cs` – Registration form.
- `Form1.cs` – Main student management form.

## Screenshots

### Login Form
![Login Form](Screenshots/Login.png)

### Registration Form
![Registration Form](Screenshots/Register.png)

### Student Management Form
![Student Management Form](Screenshots/StudentManagement.png)

### Student Records
![Student Records](Screenshots/StudentRecords.png)

## Author

Tejaswi M R
