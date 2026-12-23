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

## Grading Scale

| Percentage | Grade |
|---|---|
| 90 and above | A+ |
| 80 to 89 | A |
| 70 to 79 | B |
| Below 70 | C |

## Technologies Used

- C#
- .NET Windows Forms
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio 2026

## Requirements

- Windows
- Visual Studio with the ".NET desktop development" workload
- Microsoft SQL Server (Express or LocalDB is enough)
- SQL Server Management Studio (SSMS)

## Database Setup

1. Clone the repository:

```
git clone https://github.com/tejaswimr07/StudentGradeManagementGUI.git
```

2. Open SQL Server Management Studio.
3. Open `StudentGradeDb.sql`.
4. Execute the script to create the database and tables. If the script does not create the database, create a database named `StudentGradeDb` first and then run it.
5. Update the connection string in `DatabaseConnection.cs` if your SQL Server instance is different.

## How to Run

1. Open `StudentGradeManagementGUI.slnx` in Visual Studio.
2. Press **F5** to run the application.
3. Register a new account, then log in.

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

## Future Improvements

- Search students by name
- Export student records to Excel or PDF
- Role-based access (Admin and Teacher)

## Author

Tejaswi M R
