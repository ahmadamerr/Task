# Task Management API & System

A modern, robust, 3-tier RESTful Web API built with **C# (.NET 9)**, **ASP.NET Core Web API**, and **Microsoft SQL Server**. The application provides comprehensive project and task management capabilities including advanced pagination, filtering, searching, dynamic sorting, automated domain validations, stored procedure-based data access, and an end-to-end integration & unit testing suite using xUnit.

---

## Table of Contents
- [Architecture Overview](#architecture-overview)
- [1. Setup Instructions](#1-setup-instructions)
  - [Prerequisites](#prerequisites)
  - [Database Configuration](#database-configuration)
  - [Application Configuration & Connection String](#application-configuration--connection-string)
  - [Running the Application](#running-the-application)
- [2. API Documentation](#2-api-documentation)
  - [Project Endpoints](#project-endpoints)
  - [Task Endpoints](#task-endpoints)
  - [Error & Validation Handling](#error--validation-handling)
- [3. Schema Explanation & Design Rationale](#3-schema-explanation--design-rationale)
  - [Database Structure](#database-structure)
  - [Design Rationale](#design-rationale)
- [4. Test Instructions](#4-test-instructions)
  - [Test Suite Breakdown](#test-suite-breakdown)
  - [Running Tests via CLI](#running-tests-via-cli)

---

## Architecture Overview

The solution follows a clean 3-tier architecture:
- **`AssesmentSolution`** (Presentation Layer): ASP.NET Core REST API controllers, Swagger UI / OpenAPI configuration, request routing, and HTTP response mapping.
- **`BusinessLogic`** (Business Layer): Domain models (`clsProject`, `clsTask`), business rules, status/priority enums, and data validation rules.
- **`DataAccessLayer`** (Data Access Layer): Data Transfer Objects (`ProjectDTO`, `TaskDTO`), SQL Server connection management, and ADO.NET execution via Stored Procedures.
- **`AssesmentTest`** (Test Project): xUnit test suite including unit validation tests and full integration API flow tests using `WebApplicationFactory`.

---

## 1. Setup Instructions

### Prerequisites
Before running the application, ensure you have the following installed on your environment:
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Microsoft SQL Server](https://www.microsoft.com/sql-server/) (LocalDB, Express, or Developer Edition)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) or [Azure Data Studio](https://docs.microsoft.com/azure-data-studio/download)

### Database Configuration

1. **Locate SQL Scripts**:
   SQL setup scripts are located in the `Database/` directory (or database scripts folder):
   - `CreateDatabase.sql`: Creates the target database `TaskManagementDB`.
   - `CreateTables.sql`: Creates the `Projects` and `Tasks` tables along with primary keys, foreign keys, constraints, and indexes.
   - `CreateStoredProcedures.sql`: Defines all stored procedures required for project and task CRUD, filtering, searching, and pagination.
   - `SeedData.sql`: Inserts default sample projects and tasks for initial testing.
   - *(Alternatively, execute `AllCreationscript.sql` to apply all database setup steps in one script).*

2. **Execute SQL Scripts**:
   Open SSMS or Azure Data Studio, connect to your SQL Server instance, and run `AllCreationscript.sql` (or run `CreateDatabase.sql` followed by `CreateTables.sql`, `CreateStoredProcedures.sql`, and `SeedData.sql`).

### Application Configuration & Connection String

Add Project Refrence from API Layer to Business Layer.
Add Project Reference from Business Layer to Data Access Layer.
Add Project Reference from Assesment Test To all projects Layer.

Update the SQL Server connection string in [clsConnection.cs](file:///d:/Programming/ProgrammingC%23/DataAccessLayer/clsConnection.cs) (or `appsettings.json`):

```csharp
namespace DataAccessLayer
{
    public class clsConnection
    {
        public static string connectionString = "Server=localhost;Database=TaskManagementDB;Integrated Security=True;User Id=sa;Password=sa123456;Encrypt=False;TrustServerCertificate=True;";
    }
}
```

*Adjust the `Server`, `User Id`, and `Password` values according to your local SQL Server instance credentials.*

### Running the Application

1. **Restore Dependencies & Build**:
   ```bash
   dotnet restore
   dotnet build
   ```

2. **Launch the Web API Server**:
   ```bash
   dotnet run --project AssesmentSolution/AssesmentSolution.csproj
   ```

3. **Access Interactive API Documentation**:
   Once running, open your web browser and navigate to:
   - **Swagger UI**: `https://localhost:<port>/swagger`
   - **OpenAPI Endpoint**: `https://localhost:<port>/openapi/v1.json`

---

## 2. API Documentation

### Project Endpoints

#### 1. Get All Projects (Paginated)
- **Method & Path**: `GET /api/Project/Projects`
- **Query Parameters**:
  - `page` (optional, default: `1`): Page number (must be $\ge 1$).
  - `limit` (optional, default: `10`): Items per page (between `1` and `100`).
- **Response `200 OK`**:
```json
{
  "data": [
    {
      "id": 1,
      "name": "Website Redesign",
      "description": "Revamping corporate landing page",
      "createdAt": "2026-07-24T10:00:00",
      "updatedAt": "2026-07-24T10:00:00"
    }
  ],
  "pagination": {
    "page": 1,
    "limit": 10,
    "total": 1,
    "totalPages": 1
  }
}
```

#### 2. Get Project by ID
- **Method & Path**: `GET /api/Project/Find?id={id}`
- **Query Parameters**: `id` (integer, required)
- **Response `200 OK`**:
```json
{
  "id": 1,
  "name": "Website Redesign",
  "description": "Revamping corporate landing page",
  "createdAt": "2026-07-24T10:00:00",
  "updatedAt": "2026-07-24T10:00:00"
}
```

#### 3. Create Project
- **Method & Path**: `POST /api/Project/CreateProject`
- **Request Body**:
```json
{
  "name": "Mobile Application",
  "description": "iOS and Android client development"
}
```
- **Response `201 Created`**:
```json
{
  "id": 2,
  "name": "Mobile Application",
  "description": "iOS and Android client development",
  "createdAt": "2026-07-24T12:30:00",
  "updatedAt": "2026-07-24T12:30:00"
}
```

#### 4. Update Project
- **Method & Path**: `PUT /api/Project/UpdateProject?Id={Id}`
- **Query Parameters**: `Id` (integer, required)
- **Request Body**:
```json
{
  "name": "Mobile Application v2",
  "description": "Updated mobile development roadmap"
}
```
- **Response `200 OK`**:
```json
{
  "id": 2,
  "name": "Mobile Application v2",
  "description": "Updated mobile development roadmap",
  "createdAt": "2026-07-24T12:30:00",
  "updatedAt": "2026-07-24T12:45:00"
}
```

#### 5. Delete Project
- **Method & Path**: `DELETE /api/Project/DeleteProject?id={id}`
- **Query Parameters**: `id` (integer, required)
- **Response `200 OK`**:
```json
"Project with ID 2 has been deleted successfully."
```

#### 6. Get Tasks in Project (Filtered & Paginated)
- **Method & Path**: `GET /api/Project/TasksInProject`
- **Query Parameters**:
  - `projectId` (integer, required)
  - `page` (byte, default `1`), `limit` (byte, default `10`)
  - `status` (`todo`, `in_progress`, `done`)
  - `priority` (`low`, `medium`, `high`)
  - `search` (string)
  - `sortBy` (`DueDate`, `Priority`, `CreatedAt`, default `CreatedAt`)
  - `sortOrder` (`ASC`, `DESC`, default `DESC`)
- **Response `200 OK`**:
```json
{
  "data": [
    {
      "id": 10,
      "projectId": 1,
      "projectName": "Website Redesign",
      "title": "Design Figma Mockups",
      "description": "Create desktop and mobile prototypes",
      "status": "in_progress",
      "priority": "high",
      "dueDate": "2026-08-01T00:00:00",
      "createdAt": "2026-07-24T11:00:00",
      "updatedAt": "2026-07-24T11:00:00"
    }
  ],
  "pagination": {
    "page": 1,
    "limit": 10,
    "total": 1,
    "totalPages": 1
  }
}
```

#### 7. Create Task under Project
- **Method & Path**: `POST /api/Project/CreateTask`
- **Request Body**:
```json
{
  "projectId": 1,
  "title": "Setup CI/CD Pipeline",
  "description": "GitHub Actions deployment workflow",
  "status": "todo",
  "priority": "high",
  "dueDate": "2026-08-10T00:00:00"
}
```
- **Response `201 Created`**:
```json
{
  "id": 11,
  "projectId": 1,
  "projectName": "Website Redesign",
  "title": "Setup CI/CD Pipeline",
  "description": "GitHub Actions deployment workflow",
  "status": "todo",
  "priority": "high",
  "dueDate": "2026-08-10T00:00:00",
  "createdAt": "2026-07-24T13:00:00",
  "updatedAt": "2026-07-24T13:00:00"
}
```

---

### Task Endpoints

#### 1. Get All Tasks (Global Search, Filter & Pagination)
- **Method & Path**: `GET /api/Task/Tasks`
- **Query Parameters**:
  - `page` (default `1`), `limit` (default `10`)
  - `status` (`todo`, `in_progress`, `done`)
  - `priority` (`low`, `medium`, `high`)
  - `dueDateFrom` (ISO DateTime), `dueDateTo` (ISO DateTime)
  - `search` (filters title & description)
  - `sortBy` (`DueDate`, `Priority`, `CreatedAt`, default `CreatedAt`)
  - `sortOrder` (`ASC`, `DESC`, default `DESC`)
- **Response `200 OK`**:
```json
{
  "data": [
    {
      "id": 11,
      "projectId": 1,
      "projectName": "Website Redesign",
      "title": "Setup CI/CD Pipeline",
      "description": "GitHub Actions deployment workflow",
      "status": "todo",
      "priority": "high",
      "dueDate": "2026-08-10T00:00:00",
      "createdAt": "2026-07-24T13:00:00",
      "updatedAt": "2026-07-24T13:00:00"
    }
  ],
  "pagination": {
    "page": 1,
    "limit": 10,
    "total": 1,
    "totalPages": 1
  }
}
```

#### 2. Get Task by ID
- **Method & Path**: `GET /api/Task/Find?taskId={taskId}`
- **Query Parameters**: `taskId` (integer, required)
- **Response `200 OK`**:
```json
{
  "id": 11,
  "projectId": 1,
  "projectName": "Website Redesign",
  "title": "Setup CI/CD Pipeline",
  "description": "GitHub Actions deployment workflow",
  "status": "todo",
  "priority": "high",
  "dueDate": "2026-08-10T00:00:00",
  "createdAt": "2026-07-24T13:00:00",
  "updatedAt": "2026-07-24T13:00:00"
}
```

#### 3. Update Task
- **Method & Path**: `PUT /api/Task/UpdateTask?taskId={taskId}`
- **Query Parameters**: `taskId` (integer, required)
- **Request Body**:
```json
{
  "projectId": 1,
  "title": "Setup CI/CD Pipeline",
  "description": "GitHub Actions deployment workflow completed",
  "status": "done",
  "priority": "high",
  "dueDate": "2026-08-10T00:00:00"
}
```
- **Response `200 OK`**:
```json
{
  "id": 11,
  "projectId": 1,
  "projectName": "Website Redesign",
  "title": "Setup CI/CD Pipeline",
  "description": "GitHub Actions deployment workflow completed",
  "status": "done",
  "priority": "high",
  "dueDate": "2026-08-10T00:00:00",
  "createdAt": "2026-07-24T13:00:00",
  "updatedAt": "2026-07-24T13:15:00"
}
```

#### 4. Delete Task
- **Method & Path**: `DELETE /api/Task/DeleteTask?taskId={taskId}`
- **Query Parameters**: `taskId` (integer, required)
- **Response `200 OK`**:
```json
"Task with ID 11 has been deleted successfully."
```

---

### Error & Validation Handling

The API returns explicit standard HTTP status codes and detailed response bodies for failure scenarios:

- **`400 Bad Request`**: Validation errors such as past due date, invalid status/priority enum string, missing project title/ID, or invalid page/limit range.
  ```json
  "Due date cannot be in the past."
  ```
  ```json
  "Invalid status. Must be: todo, in_progress, done."
  ```
- **`404 Not Found`**: Resource does not exist for the provided key or query filter returned no items.
  ```json
  "Project with ID 99 not found."
  ```
- **`409 Conflict`**: Duplicate unique constraint violation (e.g. project name conflict).
  ```json
  "Project name already exists."
  ```

---

## 3. Schema Explanation & Design Rationale

### Database Structure

The schema consists of two core relational entities: `Projects` and `Tasks`.

```sql
CREATE TABLE Projects (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Description NVARCHAR(MAX) NULL,
    CreatedAt DATETIME DEFAULT GETDATE() NOT NULL,
    UpdatedAt DATETIME DEFAULT GETDATE() NOT NULL
);

CREATE TABLE Tasks (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Status NVARCHAR(20) CHECK (Status IN ('todo', 'in_progress', 'done')) NOT NULL DEFAULT 'todo',
    Priority NVARCHAR(20) CHECK (Priority IN ('low', 'medium', 'high')) NOT NULL DEFAULT 'medium',
    DueDate DATETIME NULL,
    CreatedAt DATETIME DEFAULT GETDATE() NOT NULL,
    UpdatedAt DATETIME DEFAULT GETDATE() NOT NULL,
    CONSTRAINT FK_Tasks_Projects FOREIGN KEY (ProjectId) REFERENCES Projects(Id) ON DELETE CASCADE
);
```

### Design Rationale

1. **Relational Integrity & Cascading Deletes**:
   - The foreign key relationship `FK_Tasks_Projects` links each task to its owning project with `ON DELETE CASCADE`. This ensures database-level referential integrity and prevents orphaned task records when a parent project is removed.

2. **Stored Procedures Pattern**:
   - All data operations are executed strictly through parameterized stored procedures (`SP_GetProjects`, `SP_GetAllTasks`, `SP_CreateProject`, `SP_UpdateTask`, etc.).
   - **Security**: Prevents SQL injection risks by avoiding inline string concatenation.
   - **Performance**: Leverages SQL Server execution plan caching for pre-compiled queries.
   - **Encapsulation**: Keeps database query execution centralized and abstracted behind `DataAccessLayer`.

3. **Data Access Layer & DTO Separation**:
   - Data transfer objects (`ProjectDTO`, `TaskDTO`, `TaskDTOCreateUpdate`) decouple raw database structures from HTTP controllers, avoiding exposure of internal schema implementation details.

4. **Efficient Pagination, Filtering & Sorting**:
   - Pagination parameters (`@Page`, `@Limit`) process records directly inside SQL procedures using `OFFSET` / `FETCH NEXT`, mitigating memory overhead by retrieving only requested subsets.
   - Dynamic sorting parameters (`@SortBy`, `@SortOrder`) and multi-criteria filters (`@Status`, `@Priority`, `@DueDateFrom`, `@DueDateTo`, `@Search`) operate natively in SQL queries.

5. **Indexing Strategy**:
   - Indexes on foreign keys (`ProjectId`) optimize JOIN queries between `Tasks` and `Projects`.
   - Indexing on search and filter columns (`Status`, `Priority`, `DueDate`) minimizes table scans during high-throughput queries.

---

## 4. Test Instructions

### Test Suite Breakdown

The solution includes an extensive automated test project (**`AssesmentTest`**) combining Unit Validation Tests and Integration API Flow Tests:

1. **Unit Validation Tests (`TaskValidationTests`)**:
   - Past due date restriction validation (`TaskValidation_PastDueDate_ShouldReturnBadRequest`).
   - Invalid status/priority string handling (`TaskValidation_InvalidStatus_ShouldReturnBadRequest`, `TaskValidation_InvalidPriority_ShouldReturnBadRequest`).
   - Title required validation (`TaskValidation_EmptyTitle_ShouldReturnBadRequest`).
   - Enum parsing correctness test (`TaskStatusTransition_EnumParsing_ShouldConvertToCorrectEnum`).

2. **Integration Tests (`IntegrationTests_ApiFlows`)**:
   - **Flow 1**: Complete lifecycle execution: `Create Project` $\rightarrow$ `Add Task` $\rightarrow$ `Update Task Status to Done` $\rightarrow$ `Delete Project` $\rightarrow$ `Verify Project & Cascade Removal` (`404 Not Found`).
   - **Flow 2**: Filter tasks by status and priority end-to-end (`Flow2_FilterTasksByStatusAndPriority`).
   - **Flow 3**: Search query execution and pagination metadata assertion (`Flow3_SearchTasksAndVerifyPagination`).

### Running Tests via CLI

Run the test suite using the .NET CLI:

1. **Run All Tests**:
   ```bash
   dotnet test
   ```

2. **Run Tests with Detailed Logs**:
   ```bash
   dotnet test --logger "console;verbosity=detailed"
   ```

3. **Run Specific Test Class**:
   ```bash
   dotnet test --filter "FullyQualifiedName~AssesmentTest.TaskValidationTests"
   ```

4. **Run Integration API Flow Tests**:
   ```bash
   dotnet test --filter "FullyQualifiedName~IntegrationTests_ApiFlows"
   ```

---
*Created as part of the Task Management Web API Assessment Solution.*
