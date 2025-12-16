# Task Management API

## Overview
A RESTful API for managing tasks with business rule validations. Built with ASP.NET Core 6 following Test-Driven Development (TDD), Dependency Injection (DI), and Domain-Driven Design (DDD) principles.

## Features
- Create new tasks with validation
- Update existing tasks
- Retrieve tasks by ID or get all tasks
- Business rule validations:
  - Due dates cannot be in the past
  - Due dates cannot fall on weekends
  - Maximum 100 high-priority tasks with the same due date (when not finished)

## Technology Stack
- ASP.NET Core 6 Web API
- C#
- xUnit for unit testing
- Swagger/OpenAPI for API documentation

## Prerequisites
- .NET 6.0 SDK or later
- Visual Studio 2019/2022 or Visual Studio Code
- macOS, Windows, or Linux

## Project Structure
```
TaskManagementApi/
├── TaskManagementApi/          # Main API project
│   ├── Controllers/            # API endpoints
│   ├── Models/                 # Domain models
│   ├── Services/               # Business logic
│   ├── Repositories/           # Data access layer
│   ├── Validators/             # Validation logic
│   └── Program.cs              # Application entry point
└── TaskManagementApi.Tests/    # Unit tests project
    └── TaskServiceTests.cs     # Service layer tests
```

## How to Compile and Run

### 1. Restore Dependencies
```bash
cd TaskManagementApi
dotnet restore
```

### 2. Build the Project
```bash
dotnet build
```

### 3. Run Unit Tests
```bash
cd ..
dotnet test
```

Expected output: All 16 tests should pass.

### 4. Run the Application
```bash
cd TaskManagementApi
dotnet run
```

The API will start at: `http://localhost:5000`

### 5. Access Swagger UI
Open your browser and navigate to:
```
http://localhost:5000/swagger
```

## API Endpoints

### Create Task
- **POST** `/api/Tasks`
- **Request Body:**
```json
{
  "name": "Complete Project Report",
  "description": "Finish the Q4 project report",
  "dueDate": "2025-12-18T10:00:00",
  "priority": 2,
  "status": 0
}
```

### Get All Tasks
- **GET** `/api/Tasks`

### Get Task by ID
- **GET** `/api/Tasks/{id}`

### Update Task
- **PUT** `/api/Tasks/{id}`
- **Request Body:**
```json
{
  "id": 1,
  "name": "Updated Task Name",
  "description": "Updated description",
  "dueDate": "2025-12-18T10:00:00",
  "priority": 1,
  "status": 1
}
```

## Domain Model

### Task Properties
| Property | Type | Description |
|----------|------|-------------|
| Id | int | Auto-generated unique identifier |
| Name | string | Task name (required) |
| Description | string | Task description (required) |
| DueDate | DateTime | When task is due (required) |
| StartDate | DateTime? | When task started (optional) |
| EndDate | DateTime? | When task finished (optional) |
| Priority | enum | 0=Low, 1=Medium, 2=High (required) |
| Status | enum | 0=New, 1=InProgress, 2=Finished (required) |

## Validation Rules

1. **Due Date Validation:**
   - Cannot be in the past
   - Cannot fall on weekends (Saturday or Sunday)
   - Cannot be on holidays (configurable)

2. **High Priority Task Limit:**
   - System enforces a maximum of 100 high-priority tasks with the same due date that are not finished

3. **Required Fields:**
   - Name, Description, DueDate, Priority, and Status are required

## Design Principles Applied

### Test-Driven Development (TDD)
- Comprehensive unit test coverage (16 tests)
- Tests validate all business rules
- Tests cover success and failure scenarios

### Dependency Injection (DI)
- Services, repositories, and validators registered in `Program.cs`
- Loose coupling between layers
- Easy to test and maintain

### Domain-Driven Design (DDD)
- Clear separation of concerns
- Repository pattern for data access
- Service layer for business logic
- Validator pattern for validation rules

## Configuration Notes

### Running on HTTP
The application is configured to run on HTTP (port 5000) for development simplicity on macOS. In a production environment, HTTPS would be properly configured with valid certificates.

### Database
Currently uses in-memory storage for demonstration purposes. For production, implement a database provider (SQL Server, PostgreSQL, etc.) in the repository layer.

## Testing Examples

### Valid Task Creation
```bash
curl -X POST http://localhost:5000/api/Tasks \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Team Meeting",
    "description": "Weekly sync",
    "dueDate": "2025-12-16T14:00:00",
    "priority": 1,
    "status": 0
  }'
```

### Expected Validation Errors

**Weekend Date:**
```json
{
  "errors": ["Due date cannot be on a weekend."]
}
```

**Past Date:**
```json
{
  "errors": ["Due date cannot be in the past."]
}
```

## Troubleshooting

### HTTPS Certificate Error
If you encounter HTTPS certificate errors, the application is already configured to run on HTTP. Simply use `http://localhost:5000` instead of `https://`.

### Port Already in Use
If port 5000 is already in use, modify the `applicationUrl` in `Properties/launchSettings.json` to use a different port.


