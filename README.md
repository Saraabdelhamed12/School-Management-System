# School Management System

A web-based **School Management System** built with **ASP.NET Core MVC** to simplify and organize school administration and academic operations.

## Features

- **Admin Dashboard:** Overview of school activities and statistics.
- **Student Management:** Add, edit, view, and manage student records.
- **Instructor Management:** Manage instructor information and profiles.
- **Course Management:** Create and manage courses and course sections.
- **Department Management:** Organize academic departments.
- **Classroom Management:** Manage classrooms and their details.
- **Semester Management:** Organize academic semesters.
- **Enrollment Management:** Handle student course enrollments.
- **Admin Profile:** View and update administrator information.
- **Data Validation:** Custom validation rules to maintain data accuracy.

## Technologies Used

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- HTML5
- CSS3
- JavaScript
- Bootstrap
- jQuery

## Project Structure

```text
SchoolProject1/
├── Controllers/
├── Data/
├── Mappings/
├── Migrations/
├── Models/
├── Services/
├── Validations/
├── ViewModels/
├── Views/
├── wwwroot/
└── Program.cs
```

## Getting Started

### Prerequisites

- Visual Studio
- .NET SDK
- SQL Server
- SQL Server Management Studio (SSMS)

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/USERNAME/School-Management-System.git
   ```

2. Open the solution file:

   `SchoolProject1.sln`

3. Update the connection string in `appsettings.json` to match your SQL Server configuration.

4. Open Package Manager Console and run:

   ```powershell
   Update-Database
   ```

5. Run the application using Visual Studio or:

   ```bash
   dotnet run
   ```

## Database

The project uses **SQL Server** with **Entity Framework Core** for database management and migrations.

## Purpose

This project was developed as part of a Software Engineering academic course to practice ASP.NET Core MVC, database design, CRUD operations, layered application structure, and web application development.
