# Student Course Tracker

A REST API for managing student courses, built with ASP.NET Core 8 and Entity Framework Core.

## Tech Stack

- **ASP.NET Core 8** — Web API
- **Entity Framework Core 8** — ORM
- **SQLite** — local database (`courses.db`)
- **Swagger / OpenAPI** — interactive API docs

## Getting Started

**Prerequisites:** .NET 8 SDK

```bash
git clone https://github.com/YOUR_USERNAME/StudentCourseTracker.git
cd StudentCourseTracker
dotnet run --project StudentCourseTracker
```

Open `https://localhost:{port}/swagger` to explore the API.

The SQLite database (`courses.db`) is created automatically on first run.

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/api/courses` | Get all courses |
| GET | `/api/courses/{id}` | Get course by ID |
| POST | `/api/courses` | Create a course |
| PUT | `/api/courses/{id}` | Update a course |
| DELETE | `/api/courses/{id}` | Delete a course |

**Course model:**

```json
{
  "name": "Mathematics",
  "teacher": "Dr. Smith",
  "credits": 4,
  "grade": 3.8
}
```

`id` is assigned automatically — do not include it in POST requests. `grade` is optional (nullable).

## Project Structure

```
StudentCourseTracker/
├── Controllers/
│   └── CoursesController.cs   # CRUD endpoints
├── Data/
│   └── AppDbContext.cs         # EF Core DbContext
├── Models/
│   └── Course.cs               # Course entity
├── Migrations/                 # EF Core migrations
├── appsettings.json            # Connection string config
└── Program.cs                  # App setup and DI
StudentCourseTracker.Tests/
└── CourseTests.cs              # Unit tests (xUnit)
```

## Running Tests

```bash
dotnet test
```
