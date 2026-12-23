# Student Grade Management System

A C# Windows Forms application for managing student records, calculating grades, and storing information in a SQL Server database.

## Features

- User registration and login with salted PBKDF2 password hashing
- Add, view, search (by ID), update and delete student records
- Automatic calculation of total, average, percentage and grade
- Input validation

## Grading Scale

Each student has marks in three subjects, each out of 100. The percentage is the total marks out of 300.

| Percentage | Grade |
|---|---|
| 90 and above | A+ |
| 80 to below 90 | A |
| 70 to below 80 | B |
| 60 to below 70 | C |
| 50 to below 60 | D |
| Below 50 | F |

## Requirements

- Windows
- Visual Studio 2026 with the ".NET desktop development" workload
- .NET 10 SDK
- Microsoft SQL Server (the default setup uses SQL Server Express)
- SQL Server Management Studio (SSMS)

## Database Setup

1. Clone the repository:

```
git clone https://github.com/tejaswimr07/StudentGradeManagementGUI.git
```

2. Open SSMS and connect to your SQL Server instance.
3. Open `StudentGradeDb.sql` and execute it. It creates the `StudentGradeDB` database and its tables.
4. If your instance is not `.\SQLEXPRESS`, update the connection string in `DatabaseConnection.cs`. For LocalDB, use `(localdb)\MSSQLLocalDB` as the Data Source.

## How to Run

1. Open `StudentGradeManagementGUI.slnx` in Visual Studio.
2. Press **F5** to run the application.
3. Register a new account, then log in.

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
