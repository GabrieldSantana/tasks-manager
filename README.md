# Tasks Manager API

![.NET](https://img.shields.io/static/v1?label=.NET&message=9&color=blue&style=for-the-badge&logo=dotnet)
![SQL
Server](https://img.shields.io/static/v1?label=Database&message=SQL%20Server&color=blue&style=for-the-badge&logo=microsoftsqlserver)
![Dapper](https://img.shields.io/static/v1?label=ORM&message=Dapper&color=green&style=for-the-badge)
![License](https://img.shields.io/static/v1?label=LICENSE&message=MIT&color=yellow&style=for-the-badge)

------------------------------------------------------------------------

# Table of Contents

-   Project Description
-   Features
-   Architecture
-   Folder Structure
-   Technologies Used
-   How to Run
-   API Endpoints
-   Query PArameters
-   Example Response
-   Database
-   Future Improvements
-   License

------------------------------------------------------------------------

# Project Description

Tasks Manager API is a RESTful API developed with C# and .NET 9 for task
management.

The project follows a layered architecture, separating responsibilities
into **Application**, **Domain**, **Infrastructure**, and **API**
layers. It applies modern development practices such as Dependency
Injection, Request/Response DTOs, FluentValidation, Dapper, centralized
exception handling, built-in logging with ILogger, pagination, filtering and UUID Version 7 identifiers.

The main goal of this project is to serve as a study and portfolio
application demonstrating clean architecture principles and good
practices commonly adopted in .NET applications.

------------------------------------------------------------------------

# Features

-   CRUD operations for tasks
-   Layered architecture
-   SQL Server database
-   Dapper for data access
-   UUID Version 7 identifiers
-   Request and Response DTOs
-   Object mapping with Mapster
-   Validation with FluentValidation
-   Global Exception Middleware
-   Built-in logging with ILogger
-   Pagination
-   Dynamic filtering
-   Dynamic sorting
-   Dependency Injection
-   Swagger documentation

------------------------------------------------------------------------

# Architecture

``` text
Client
    │
    ▼
Controller
    │
    ▼
Service
    │
    ├── FluentValidation
    ├── Logging
    │
    ▼
Repository
    │
    ▼
SQL Server
```

All exceptions are handled by a Global Exception Middleware, providing
standardized HTTP responses.

------------------------------------------------------------------------

# Folder Structure

``` text
Application
├── Dtos
│   ├── Requests
│   └── Responses
├── Interfaces
├── Services
│   └── Global
└── Validators

Domain
├── Common
├── Enums
└── Models

Infrastructure
├── Interfaces
└── Repositories

TasksManager.API
├── Config
├── Contracts
├── Controllers
├── Middleware
└── Program.cs

Database
└── SCRIPT CREATE TASKS_MANAGER.sql
```

------------------------------------------------------------------------

# Technologies Used

-   .NET 9
-   ASP.NET Core Web API
-   SQL Server
-   Dapper
-   Mapster
-   FluentValidation
-   Swagger (Swashbuckle)

------------------------------------------------------------------------

# How to Run

``` bash
git clone https://github.com/your-user/tasks-manager-api.git

cd tasks-manager-api

dotnet restore

dotnet run
```

Access Swagger:

``` text
https://localhost:{PORT}/swagger
```

------------------------------------------------------------------------

# API Endpoints

| Method | Path             | Description                 |
| ------ | ---------------- | --------------------------- |
| GET    | `/api/task`      | Retrieve paginated tasks    |
| GET    | `/api/task/{id}` | Retrieve a task by ID       |
| POST   | `/api/task`      | Create a new task           |
| PUT    | `/api/task`      | Update a task               |
| DELETE | `/api/task/{id}` | Delete a task               |

------------------------------------------------------------------------

# Query Parameters

The `GET /api/task` endpoint supports pagination, filtering and sorting.

| Parameter | Description |
| ---------- | ----------- |
| pageNumber | Current page number |
| pageSize | Number of items per page |
| name | Filter by task name |
| priority | Filter by priority |
| status | Filter by status |
| limitDate | Filter by limit date |
| sortBy | Field used for sorting |
| descending | Sort in descending order |

Example:

```text
GET /api/task?pageNumber=1&pageSize=10&status=Waiting&priority=High&sortBy=LimitDate&descending=true
```

------------------------------------------------------------------------

# Example Response

```json
{
  "pageNumber": 1,
  "pageSize": 10,
  "totalItems": 52,
  "totalPages": 6,
  "items": [
    {
      "id": "019f8624-26b4-777d-b6d8-8404e1e09dcc",
      "name": "Study .NET",
      "description": "Complete FluentValidation module",
      "priority": "High",
      "limitDate": "2026-08-21T19:25:19Z",
      "status": "Waiting"
    }
  ]
}
```

------------------------------------------------------------------------

# Database

**Database engine**

-   SQL Server

**Data access**

-   Dapper

**Identifier strategy**

-   UUID Version 7

**Database creation script**

``` text
DataBase/SCRIPT CREATE TASKS_MANAGER.sql
```

------------------------------------------------------------------------

# Future Improvements

Planned improvements:

-   JWT Authentication
-   Docker support
-   Unit Tests
-   Integration Tests
-   CI/CD Pipeline

------------------------------------------------------------------------

# License

This project is licensed under the MIT License.
