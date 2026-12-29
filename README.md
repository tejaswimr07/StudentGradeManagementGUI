# Student Grade Management System

A C# Windows Forms application built using **.NET 10** for managing student records, calculating grades, and storing information in a Microsoft SQL Server database. It includes a secure user login and registration system.

## Features

- User login and registration
- Password validation (minimum 8 characters, including uppercase, lowercase, and a number)
- Secure password storage using salted PBKDF2 hashing
- Duplicate usernames are prevented
- Add new student records
- View all student records
- Search students by ID
- Update student details
- Delete student records
- Automatic calculation of total marks, average, percentage, and grade
- Input validation (keypress filters and range checks)
- Confirmation dialogs for clear, delete, and logout operations
- Friendly error messages when the database is unavailable
- Logout functionality

## Grading Scale

| Percentage | Grade |
|---|---|
| 90–100 | A+ |
| 80–89 | A |
| 70–79 | B |
| 60–69 | C |
| 50–59 | D |
| Below 50 | F |

**Percentage Calculation:**

Percentage = (Marks1 + Marks2 + Marks3) / 3

Each subject is out of 100 marks.

## Technologies Used

- C#
- .NET 10
- Windows Forms
- Microsoft SQL Server Express
- SQL Server Management Studio (SSMS)
- Visual Studio 2026

## Requirements

- Windows operating system
- Visual Studio with the **.NET desktop development** workload
- Microsoft SQL Server Express (instance name: `SQLEXPRESS`)
- SQL Server Management Studio (SSMS)

## Database Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/tejaswimr07/StudentGradeManagementGUI.git
   ```

2. Open SQL Server Management Studio.
3. Connect to your SQL Server instance (default: `.\SQLEXPRESS`).
4. Open the `StudentGradeDb.sql` file from the cloned project.
5. Execute the script to create the `StudentGradeDB` database and its tables.
6. Refresh the Databases folder in Object Explorer and verify that `StudentGradeDB` has been created.
7. If your SQL Server instance is different, update the connection string in `DatabaseConnection.cs`.

**Default connection string:**

```csharp
Data Source=.\\SQLEXPRESS;Initial Catalog=StudentGradeDB;Integrated Security=True;TrustServerCertificate=True;
```

The application uses Windows Authentication to connect to SQL Server.

## How to Run

1. Open `StudentGradeManagementGUI.slnx` in Visual Studio.
2. Wait for the project to load and restore its NuGet packages.
3. Press **F5** to build and run the application.
4. Register a new account.
5. Log in using your registered username and password.
6. Start managing student records.

## Security

- **Password Hashing:** Passwords are hashed using PBKDF2 with SHA-256 and 100,000 iterations.
- **Random Salt:** Each user receives a unique random 16-byte salt.
- **Hash Length:** A 32-byte password hash is stored instead of the original password.
- **Safe Login Verification:** Passwords are verified using constant-time comparison.
- **SQL Injection Protection:** Parameterized SQL queries are used for database operations.
- **Generic Login Errors:** The application does not reveal whether the username or password was incorrect.

## Concepts Used

- Object-Oriented Programming (OOP)
- Classes and Objects
- Encapsulation
- Windows Forms event handling
- Conditional statements and loops
- Methods and code reusability
- Exception handling
- Input validation
- CRUD operations
- SQL queries and constraints
- Database connectivity using Microsoft.Data.SqlClient
- Repository Pattern
- Password hashing and authentication
- DataGridView for displaying records

## Project Structure

```text
StudentGradeManagementGUI/
│
├── Data/
│   ├── StudentRepository.cs
│   └── UserRepository.cs
│
├── Student.cs
├── DatabaseConnection.cs
├── PasswordHelper.cs
│
├── frmLogin.cs
├── frmLogin.Designer.cs
├── frmLogin.resx
│
├── frmRegister.cs
├── frmRegister.Designer.cs
├── frmRegister.resx
│
├── frmStudentManagement.cs
├── frmStudentManagement.Designer.cs
├── frmStudentManagement.resx
│
├── StudentGradeDb.sql
├── StudentGradeManagementGUI.slnx
└── README.md
```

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

**Tejaswi M R**

BCA Student

GitHub: [tejaswimr07](https://github.com/tejaswimr07)