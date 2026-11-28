# Library Management System

A RESTful Web API built with **ASP.NET Core, C#, Entity Framework Core, and SQL Server**. This project manages books, authors, categories, and borrowing operations using a layered architecture.

## 1. Project Overview

The Library Management System provides APIs to:

- Manage books, authors, and categories.
- Search books by title.
- Filter books by author or category.
- Retrieve authors and categories with their associated books.
- Borrow and return books.
- Retrieve all borrowing records.
- Identify overdue books.

The project was developed as part of Assignment 02, focusing on Object-Oriented Programming, SOLID principles, Clean Code, and Entity Framework Core.

## 2. Technologies Used

- C#
- .NET 10 / ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- LINQ
- AutoMapper
- Swagger / OpenAPI
- xUnit
- EF Core InMemory Provider

## 3. Project Architecture

The solution is organized into four projects:

```text
LibraryManagement.APS.Solution
│
├── LibraryManagement.APS
│   ├── Controllers
│   ├── DTOs
│   ├── Extensions
│   ├── Mapping
│   ├── Middlewares
│   ├── appsettings.json
│   └── Program.cs
│
├── LibraryManagement.Business
│   ├── Interfaces
│   └── Services
│
├── LibraryManagement.Data
│   ├── Contexts
│   ├── Entities
│   └── Migrations
│
└── LibraryManagement.Tests
    ├── AuthorServiceTests
    ├── BookServiceTests
    ├── BorrowingServiceTests
    └── CategoryServiceTests
```

### Layer Responsibilities

**Presentation Layer – LibraryManagement.APS**

- Contains API controllers and DTOs.
- Handles incoming HTTP requests and API responses.
- Uses AutoMapper for object mapping.
- Uses middleware for centralized exception handling.
- Registers application dependencies.

**Business Layer – LibraryManagement.Business**

- Contains service interfaces and implementations.
- Handles application business logic.
- Applies borrowing and returning rules.
- Communicates with the Data Layer through dependency injection.

**Data Layer – LibraryManagement.Data**

- Contains database entities.
- Defines the LibraryContext.
- Configures entity relationships using Fluent API.
- Contains Entity Framework Core migrations.
- Handles database persistence.

**Testing Layer – LibraryManagement.Tests**

- Contains unit tests for the business services.
- Uses xUnit and EF Core InMemory.
- Tests successful operations and expected exceptions.

## 4. Database Design

The database contains four main entities:

| Entity | Description |
|---|---|
| Author | Stores author information |
| Category | Stores book categories |
| Book | Stores book information and available quantity |
| Borrowing | Stores book borrowing records |

### Entity Relationships

- One Author can have multiple Books.
- One Category can have multiple Books.
- One Book can have multiple Borrowing records.

Entity relationships are configured using Entity Framework Core Fluent API.

The ISBN field has a unique database index to prevent duplicate ISBN values.

## 5. Main Features

### Book Management

- Add a new book.
- Update book information.
- Delete a book.
- Get a book by ID.
- Get all books.
- Search books by title.
- Filter books by author.
- Filter books by category.

### Author Management

- Add an author.
- Update an author.
- Delete an author.
- Get all authors.
- Get an author with associated books.

### Category Management

- Add a category.
- Update a category.
- Delete a category.
- Get all categories.
- Get a category with associated books.

### Borrowing Management

- Borrow a book.
- Return a book.
- Get all borrowed books.
- Get overdue books.

## 6. Business Rules

The application enforces the following rules:

1. A book cannot be borrowed when its available quantity is zero.
2. Borrowing a book decreases its available quantity.
3. Returning a book increases its available quantity.
4. A borrowing record cannot be returned more than once.
5. A user cannot borrow a non-existing book.
6. ISBN values must be unique.

## 7. Prerequisites

Before running the project, make sure you have:

- Visual Studio with ASP.NET and web development workload.
- .NET 10 SDK.
- SQL Server or SQL Server Express.
- SQL Server Management Studio (optional).
- Entity Framework Core tools.


## 8. Database Setup

The project follows the **Code First** approach.

To apply the existing migrations, open Package Manager Console in Visual Studio and select `LibraryManagement.APS` as the startup project.

Set `LibraryManagement.Data` as the default project, then run:

```powershell
Update-Database -Project LibraryManagement.Data -StartupProject LibraryManagement.APS -Context LibraryContext
```

To create a new migration after changing the entities:

```powershell
Add-Migration MigrationName -Project LibraryManagement.Data -StartupProject LibraryManagement.APS -Context LibraryContext -OutputDir Migrations
```

Then apply it:

```powershell
Update-Database -Project LibraryManagement.Data -StartupProject LibraryManagement.APS -Context LibraryContext
```

## 9. Running the Application

1. Clone or download the repository.
2. Open `LibraryManagement.APS.Solution` in Visual Studio.
3. Configure the SQL Server connection string.
4. Set `LibraryManagement.APS` as the startup project.
5. Restore NuGet packages.
6. Build the solution.
7. Run the application using IIS Express or the project profile.

The application applies database migrations during startup.

Open Swagger in the development environment to explore and test the available API endpoints.

## 10. Unit Testing

The project uses **xUnit** for testing core business operations.

The test project contains:

| Test Class | Number of Tests |
|---|---:|
| BookServiceTests | 16 |
| AuthorServiceTests | 11 |
| CategoryServiceTests | 11 |
| BorrowingServiceTests | 9 |
| **Total** | **47** |

The tests cover:

- Adding, updating, deleting, and retrieving records.
- Preventing duplicate ISBN values.
- Handling non-existing records.
- Borrowing and returning books.
- Available quantity changes.
- Preventing invalid borrowing and returning operations.
- Retrieving overdue borrowing records.

### Running Tests

In Visual Studio:

1. Open Test Explorer.
2. Select Run All.
3. Review the test results.

**Latest test result: 47 passed, 0 failed.**

The tests use EF Core InMemory to isolate service tests from the SQL Server database. They are not a replacement for SQL Server integration tests.

## 11. OOP and SOLID Principles

The project demonstrates the following concepts:

- **Encapsulation:** Entity properties use private setters, and entity methods control modifications.
- **Abstraction:** Interfaces define contracts for business services.
- **Composition:** Classes receive their required dependencies through constructor injection.
- **Single Responsibility Principle (SRP):** Controllers, services, entities, and database context have separate responsibilities.
- **Dependency Inversion Principle (DIP):** Dependencies are registered and injected rather than manually created throughout the application.
- **Interface Segregation Principle (ISP):** Interfaces are organized around specific service responsibilities.

The implementation avoids unnecessary architectural complexity and focuses on maintainable, readable code.

## 12. Error Handling

The application uses centralized exception-handling middleware.

Expected errors are translated into appropriate HTTP responses, including:

- `400 Bad Request`
- `404 Not Found`
- `409 Conflict`
- `500 Internal Server Error`

This keeps exception-handling responsibilities outside the controllers and business services.

## 13. Future Improvements

Possible future enhancements include:

- SQL Server integration tests.
- More comprehensive input validation.
- Authentication and authorization.
- Pagination and sorting.
- Logging and monitoring.

## 14. Author

**Boula William Reyad**

Full-Stack Developer | C# | ASP.NET Core | React

---

**Project:** Library Management System  
**Technology:** ASP.NET Core Web API, C#, Entity Framework Core, SQL Server  
**Purpose:** Practice OOP, SOLID Principles, Clean Code, and RESTful API development.