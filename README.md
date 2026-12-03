# Student Management System

A full-stack Student Management System developed using ASP.NET Core Web API, ADO.NET, SQL Server, and AngularJS 1.x.

## Technologies Used

- C# and .NET 9
- ASP.NET Core Web API
- ADO.NET
- SQL Server
- AngularJS 1.8.2
- HTML, CSS, JavaScript
- JWT Authentication
- xUnit and Moq
- Jasmine and Karma
- Git and GitHub

## Project Structure

- `StudentManagementAPI` – Backend Web API and ADO.NET data access.
- `StudentManagementUI` – AngularJS frontend.
- `StudentManagementAPI.Tests` – Backend unit tests using xUnit and Moq.

## Features

- User registration and login.
- Student and Teacher roles.
- JWT-based authentication and authorization.
- Password hashing.
- View student records.
- Teacher-only Add, Edit, and Delete operations.
- Student read-only access.
- SQL Server database integration.
- Backend and frontend unit testing.

## Database Setup

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Create a database named `StudentManagementDB`.
4. Create the `Students` and `Accounts` tables using the SQL scripts provided with the project or recreate them according to the application models.

## Configuration

Before running the API, configure the following settings in `StudentManagementAPI/appsettings.json`:

- SQL Server connection string.
- JWT issuer.
- JWT audience.
- JWT expiry time.

Configure the JWT signing key using .NET User Secrets:

```powershell
cd StudentManagementAPI
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR-UNIQUE-SECRET-KEY-AT-LEAST-32-CHARACTERS"
```

Do not commit your actual JWT signing key to GitHub.

## Run the Application

1. Open `StudentManagementAPI.sln` in Visual Studio 2022.
2. Restore NuGet packages.
3. Configure the database connection string and JWT settings.
4. Set `StudentManagementAPI` and `StudentManagementUI` as startup projects.
5. Run the solution using F5.

## Run Backend Tests

From the solution root folder:

```powershell
dotnet test
```

## Run Frontend Tests

From the UI project folder:

```powershell
npm install
npm test
```

## Authentication and Authorization

- Students can view student records.
- Teachers can view, add, update, and delete student records.
- Passwords are stored as hashes.
- JWT tokens are used to authorize API requests.

## Developer

Developed as a full-stack application assignment using .NET, SQL Server, ADO.NET, and AngularJS.