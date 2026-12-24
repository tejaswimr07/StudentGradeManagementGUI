# Student Grade Management System

A C# Windows Forms application for managing student records, calculating grades, and storing information in a SQL Server database. It includes a secure login and registration system.

## Features

- User login and registration
- Password rules: at least 8 characters with an uppercase letter, a lowercase letter and a number
- Passwords are never stored as plain text (salted PBKDF2 hashing)
- Duplicate usernames are blocked
- Add new student records
- View all student records
- Search students by ID
- Update student details
- Delete student records
- Automatic calculation of total marks, average, percentage, and grade
- Input validation (keypress filters and range checks)
- Confirmation dialogs for clear, delete and logout
- Friendly error messages if the database is not available
- Logout functionality

## Grading Scale

| Percentage | Grade |
|---|---|
| 90 and above | A+ |
| 80 to 89 | A |
| 70 to 79 | B |
| 60 to 69 | C |
| 50 to 59 | D |
| Below 50 | F |

Percentage = (Marks1 + Marks2 + Marks3) / 3, where each subject is out of 100.

## Technologies Used

- C#
- .NET Windows Forms
- Microsoft SQL Server Express
- SQL Server Management Studio (SSMS)
- Visual Studio 2026

## Requirements

- Windows
- Visual Studio with the ".NET desktop development" workload
- Microsoft SQL Server Express (instance name: SQLEXPRESS)
- SQL Server Management Studio (SSMS)

## Database Setup

1. Clone the repository:

```
git clone https://github.com/tejaswimr07/StudentGradeManagementGUI.git
```

2. Open SQL Server Management Studio.
3. Open `StudentGradeDb.sql`.
4. Execute the script to create the database and tables. If the script does not create the database, create a database named `StudentGradeDB` first and then run it.
5. The default connection string in `DatabaseConnection.cs` uses `.\SQLEXPRESS` and Windows Authentication. Update it if your SQL Server instance is different.

## How to Run

1. Open `StudentGradeManagementGUI.slnx` in Visual Studio.
2. Press **F5** to run the application.
3. Register a new account, then log in.

## Security

- **Password hashing:** PBKDF2 with SHA-256, 100,000 iterations, a random 16-byte salt for every user and a 32-byte hash.
- **Safe login check:** the entered password is hashed with the stored salt and compared in constant time.
- **SQL injection protection:** every database query uses parameters.
- **Generic login error:** the app never tells the user whether the username or the password was wrong.

## Project Structure

- `Data/` – Database repository classes.
  - `StudentRepository.cs` – Student database operations.
  - `UserRepository.cs` – User authentication and registration.
- `Student.cs` – Student model and grade calculation.
- `DatabaseConnection.cs` – SQL Server connection.
- `PasswordHelper.cs` – Password hashing.
- `frmLogin.cs` – Login form.
- `frmRegister.cs` – Registration form.
- `frmStudentManagement.cs` – Main student management form.
- `StudentGradeDb.sql` – Database script.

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
