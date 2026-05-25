# PRN232 Lab 1 - REST API Requirements for IDE/AI Assistant

## 1. Goal
Build an ASP.NET Core RESTful API for a Learning Management System (LMS) using a strict 3-layer architecture.

The API must support CRUD-style REST endpoints, consistent response formatting, searching, sorting, paging, field selection, expansion of related data, Swagger/OpenAPI documentation, and Docker deployment for both API and database.

---

## 2. Required Technology

- .NET 8+
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server or another relational database running in Docker
- Docker Desktop
- Docker Compose
- Swagger / OpenAPI

---

## 3. Required Project Structure

Use 3 separate projects:

```text
PRN232.[ProjectName].API
PRN232.[ProjectName].Services
PRN232.[ProjectName].Repositories
```

Recommended solution layout:

```text
PRN232.[ProjectName]/
│
├── PRN232.[ProjectName].API/
│   ├── Controllers/
│   ├── Program.cs
│   ├── appsettings.json
│   └── Dockerfile
│
├── PRN232.[ProjectName].Services/
│   ├── Interfaces/
│   ├── Implementations/
│   ├── BusinessModels/
│   ├── RequestModels/
│   └── ResponseModels/
│
├── PRN232.[ProjectName].Repositories/
│   ├── Entities/
│   ├── Data/
│   ├── Interfaces/
│   ├── Implementations/
│   └── Migrations/
│
├── docker-compose.yml
└── PRN232.[ProjectName].sln
```

---

## 4. Layer Responsibility Rules

### API Layer

The API project contains only:

- Controllers
- Request validation at basic level
- HTTP status code mapping
- Swagger configuration
- Dependency injection registration
- Middleware setup

Controllers must NOT contain business logic.

Controllers should call Service interfaces only.

### Service Layer

The Service project contains:

- Business logic
- Business rules
- Mapping between Request Models, Business Models, Response Models, and Entity Models
- Pagination logic
- Search/filter/sort orchestration
- Response shaping logic

Services should call Repository interfaces only.

### Repository Layer

The Repository project contains:

- Entity Models
- DbContext
- EF Core queries
- Data access logic
- Repository interfaces and implementations

Repositories must NOT contain business logic.

Repositories must NOT use Request Models or Response Models.

---

## 5. Required Database Tables

The LMS database must contain at least these tables.

### Semester

| Column | Type |
|---|---|
| SemesterId | int |
| SemesterName | nvarchar(100) |
| StartDate | datetime |
| EndDate | datetime |

### Course

| Column | Type |
|---|---|
| CourseId | int |
| CourseName | nvarchar(100) |
| SemesterId | int |

### Subject

| Column | Type |
|---|---|
| SubjectId | int |
| SubjectCode | varchar(20) |
| SubjectName | nvarchar(100) |
| Credit | int |

### Student

| Column | Type |
|---|---|
| StudentId | int |
| FullName | nvarchar(100) |
| Email | varchar(100) |
| DateOfBirth | datetime |

### Enrollment

| Column | Type |
|---|---|
| EnrollmentId | int |
| StudentId | int |
| CourseId | int |
| EnrollDate | datetime |
| Status | varchar(20) |

Additional tables are allowed if needed.

---

## 6. Required Seed Data

Generate at least:

| Entity | Minimum Count |
|---|---:|
| Semester | 5 |
| Student | 50 |
| Subject | 10 |
| Course | 20 |
| Enrollment | 500 |

Seed data can be created through EF Core seeding, SQL script, or automatic initialization logic.

---

## 7. Required Model Types

The system must use 4 model types.

### 7.1 Entity Model

Purpose: database mapping.

Location:

```text
PRN232.[ProjectName].Repositories/Entities
```

Example:

```csharp
public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}
```

### 7.2 Business Model

Purpose: internal business processing.

Location:

```text
PRN232.[ProjectName].Services/BusinessModels
```

### 7.3 Request Model

Purpose: client input.

Location:

```text
PRN232.[ProjectName].Services/RequestModels
```

Example:

```csharp
public class CreateStudentRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
}
```

### 7.4 Response Model

Purpose: API output.

Location:

```text
PRN232.[ProjectName].Services/ResponseModels
```

Example:

```csharp
public class StudentResponse
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
}
```

### Important Model Rules

- Do NOT return Entity Models directly in API responses.
- Do NOT use Request Models in the Repository layer.
- Do NOT use Response Models in the Repository layer.
- Keep Entity Models isolated in the Repository project.

---

## 8. RESTful API Design Rules

Use resource-based endpoints.

Use plural nouns in URLs.

Correct examples:

```http
GET    /api/students
GET    /api/students/{id}
POST   /api/students
PUT    /api/students/{id}
DELETE /api/students/{id}

GET    /api/enrollments
GET    /api/enrollments/{id}
```

Incorrect examples:

```http
GET  /api/getStudents
POST /api/createEnrollment
```

---

## 9. GET Resource by ID Requirements

For endpoints such as:

```http
GET /api/students/1
GET /api/enrollments/10
```

Requirements:

- Return complete related data for the resource.
- Avoid circular references.
- Avoid infinite recursion.
- Return HTTP 404 when the resource does not exist.

Example response for not found:

```json
{
  "success": false,
  "message": "Student not found",
  "data": null,
  "errors": ["No student exists with the provided id."]
}
```

---

## 10. GET Collection API Requirements

All list APIs must support:

- Searching
- Sorting
- Paging
- Field selection
- Expansion of related resources

### 10.1 Searching

Example:

```http
GET /api/students?search=nguyen
```

Search should filter by meaningful fields such as name, email, subject name, course name, or status.

### 10.2 Sorting

Example:

```http
GET /api/students?sort=fullName,-dateOfBirth
```

Rules:

- `fieldName` means ascending.
- `-fieldName` means descending.
- Multiple fields are allowed.

### 10.3 Paging

Example:

```http
GET /api/students?page=2&size=10
```

Response must include pagination metadata.

```json
{
  "pagination": {
    "page": 1,
    "pageSize": 10,
    "totalItems": 100,
    "totalPages": 10
  }
}
```

### 10.4 Field Selection

Example:

```http
GET /api/students?fields=studentId,fullName,email
```

Only selected fields should be returned when `fields` is provided.

### 10.5 Expansion

Example:

```http
GET /api/enrollments?expand=student,course
```

Expansion allows clients to include related resources.

### 10.6 Combined Query Example

```http
GET /api/enrollments?search=active&sort=-enrollDate&page=1&size=20&fields=enrollmentId,status&expand=student,course
```

---

## 11. Consistent Response Format

All APIs must return a consistent response object.

### Success Response

```json
{
  "success": true,
  "message": "Request processed successfully",
  "data": {},
  "errors": null
}
```

### Error Response

```json
{
  "success": false,
  "message": "Request failed",
  "data": null,
  "errors": [
    "Detailed error message"
  ]
}
```

### Recommended Generic Wrapper

```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public object? Errors { get; set; }
}
```

### Recommended Paged Response

```csharp
public class PagedResponse<T>
{
    public IEnumerable<T> Items { get; set; } = [];
    public PaginationMetadata Pagination { get; set; } = new();
}

public class PaginationMetadata
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
}
```

---

## 12. HTTP Status Codes

Use the following status codes:

| Status Code | Meaning | Usage |
|---:|---|---|
| 200 | Success | Successful GET, PUT, DELETE |
| 201 | Created | Successful POST |
| 400 | Bad Request | Invalid request data |
| 404 | Not Found | Resource does not exist |
| 500 | Internal Server Error | Unexpected server error |

---

## 13. Docker Requirements

The project must include:

```text
Dockerfile
docker-compose.yml
```

Requirements:

- Database must run using Docker Desktop.
- API must run inside Docker container.
- API and database must be started successfully using Docker Compose.

Recommended compose services:

```yaml
services:
  api:
    build:
      context: .
      dockerfile: PRN232.[ProjectName].API/Dockerfile
    ports:
      - "8080:8080"
    depends_on:
      - db

  db:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      ACCEPT_EULA: "Y"
      SA_PASSWORD: "Your_password123"
    ports:
      - "1433:1433"
```

---

## 14. Swagger / OpenAPI Requirements

Swagger/OpenAPI integration is required.

Swagger must support:

- Endpoint listing
- API testing
- Request documentation
- Response documentation
- HTTP status code documentation

Controllers should use attributes such as:

```csharp
[ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
```

---

## 15. Out of Scope

Do NOT implement these unless explicitly requested:

- Authentication
- Authorization
- JWT security
- Advanced validation
- Global exception handling
- Unit testing
- Integration testing

These features are not required for this lab.

---

## 16. Evaluation Checklist

Before submission, verify:

- [ ] Uses correct 3-layer architecture.
- [ ] API, Services, and Repositories are separate projects.
- [ ] Controllers contain no business logic.
- [ ] Repositories contain no business logic.
- [ ] Uses Entity Models, Business Models, Request Models, and Response Models.
- [ ] API does not return Entity Models directly.
- [ ] Repository layer does not use Request/Response Models.
- [ ] RESTful endpoint naming uses plural resource nouns.
- [ ] GET by ID returns related data and avoids circular references.
- [ ] GET by ID returns 404 when not found.
- [ ] List APIs support search.
- [ ] List APIs support sorting.
- [ ] List APIs support paging.
- [ ] List APIs include pagination metadata.
- [ ] List APIs support field selection.
- [ ] List APIs support expansion.
- [ ] All APIs use consistent response format.
- [ ] Correct HTTP status codes are used.
- [ ] Dockerfile exists.
- [ ] docker-compose.yml exists.
- [ ] API runs in Docker.
- [ ] Database runs in Docker.
- [ ] Swagger/OpenAPI is configured.
- [ ] Swagger documents request and response models.

---

## 17. Implementation Priority

Recommended implementation order:

1. Create solution and 3 projects.
2. Add project references.
3. Create Entity Models and DbContext.
4. Configure database connection.
5. Add migrations and seed data.
6. Create Repository interfaces and implementations.
7. Create Request/Response/Business Models.
8. Create Service interfaces and implementations.
9. Create Controllers.
10. Add consistent response wrapper.
11. Add search/sort/paging/fields/expand support.
12. Add Swagger documentation.
13. Add Dockerfile and docker-compose.yml.
14. Test all endpoints through Swagger.

---

## 18. Important Anti-Patterns to Avoid

Do NOT:

- Put EF Core queries directly in Controllers.
- Put business validation in Repositories.
- Return Entity Models from Controllers.
- Use endpoint names like `/getStudents` or `/createStudent`.
- Ignore pagination metadata.
- Skip Docker Compose.
- Skip Swagger documentation.
- Create only one project and call it 3-layer architecture.
- Mix Request Models, Response Models, and Entity Models carelessly.

---

## 19. Expected Final Deliverables

The final submission should include:

- Full ASP.NET Core Web API source code
- 3 separate projects
- Database schema and seed data
- RESTful endpoints
- Swagger UI working
- Dockerfile
- docker-compose.yml
- API and database running through Docker Compose
