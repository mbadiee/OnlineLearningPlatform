# Online Learning Platform API

A RESTful API for an online learning platform built with ASP.NET Core 8, Clean Architecture, and DDD principles.

## Technologies

| Technology | Usage |
|-----------|-------|
| ASP.NET Core 8 | Web API Framework |
| Entity Framework Core 8 | ORM (Code-First) |
| SQL Server | Database |
| JWT Bearer | Authentication |
| MediatR | CQRS Pattern |
| FluentValidation | Input Validation |
| Serilog | Structured Logging |
| Docker | Containerization |
| xUnit | Unit Testing |

## Architecture

Clean Architecture with 4 layers:

```
OnlineLearning.Domain          → Entities (User, Course, Enrollment, ...)
OnlineLearning.Application     → Interfaces, DTOs, CQRS Commands/Queries
OnlineLearning.Infrastructure  → EF Core, JWT, CQRS Handlers
OnlineLearning.API             → Controllers, Program.cs
OnlineLearning.Tests           → Unit Tests (xUnit)
```

## Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full)
- Docker (optional)

### Run Locally

```bash
# Clone
git clone https://github.com/YOUR_USERNAME/OnlineLearning.git
cd OnlineLearning

# Update connection string in appsettings.json, then:
cd OnlineLearning.API
dotnet run
```

Swagger UI: `https://localhost:7120/swagger`

### Run with Docker

```bash
docker-compose up --build
```

| Service | URL |
|---------|-----|
| API + Swagger | http://localhost:8080/swagger |
| Seq (Logs) | http://localhost:8081 |

## API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/register` | ❌ | Register new user |
| POST | `/api/auth/login` | ❌ | Login and get JWT token |

### Courses
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/api/courses` | ❌ | Get all published courses |
| GET | `/api/courses/{id}` | ❌ | Get course by ID |
| POST | `/api/courses` | Instructor | Create new course |
| PUT | `/api/courses/{id}` | Instructor | Update course |
| DELETE | `/api/courses/{id}` | Instructor | Delete course |

### Enrollments
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/enrollments?courseId={id}` | Student | Enroll in a course |
| GET | `/api/enrollments/my-courses` | Student | Get my enrollments |
| GET | `/api/enrollments/check/{courseId}` | Student | Check enrollment status |

## Run Tests

```bash
dotnet test OnlineLearning.Tests/OnlineLearning.Tests.csproj
```

**19 unit tests** covering Auth, Courses, and Enrollments handlers.

## Developer

Maryam Badiee — Backend Developer Training Project — Kasra Company 2026
