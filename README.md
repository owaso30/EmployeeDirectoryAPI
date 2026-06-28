# Employee Directory API

A sample REST API for internal employee directory management — built as a portfolio project for overseas freelance clients.

## Purpose

Demonstrates CRUD operations for a common HR/admin use case:

- Employee listing with department filter
- Create, update, and soft-delete (deactivate) employees
- Email uniqueness validation
- Clean REST conventions

## Tech Stack

- C# / .NET 8
- ASP.NET Core Minimal API
- In-memory repository (demo; production would use SQL Server + Entity Framework)

## Getting Started

```bash
cd EmployeeDirectoryAPI
dotnet run
```

API runs at `https://localhost:7xxx` (see console output).

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees` | List employees (`?department=HR&activeOnly=true`) |
| GET | `/api/employees/{id}` | Get employee by ID |
| POST | `/api/employees` | Create new employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Deactivate employee (soft delete) |

## Example Request

```json
POST /api/employees
{
  "fullName": "Tanaka Yuki",
  "email": "yuki.tanaka@example.co.jp",
  "department": "HR",
  "jobTitle": "HR Manager",
  "hireDate": "2019-04-01"
}
```

## Why This Matters for Clients

Internal employee directories are foundational for:

- HR onboarding/offboarding workflows
- Org chart and department management
- Integration with payroll and access control systems

This project shows REST API design skills applied to real HR/admin domain requirements.

## Author

Built by a .NET developer specializing in HR/Finance/Admin systems and Japan market expertise.
