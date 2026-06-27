# Project Task Manager API

A scalable backend system for Project & Task Management built with **.NET 9**, **Clean Architecture**, **CQRS**, **MediatR**, **Entity Framework Core**, **JWT Authentication**, **SQL Server**, **Redis**, and **Docker**.

## Features


### Core Features
- **Authentication**: JWT-based Register/Login with role-based authorization
- **Projects Module**: Create, Read, Update, Delete projects
- **Tasks Module**: Create, Update Status, Get by Project, Delete tasks
- **Clean Architecture**: Domain -> Application -> Infrastructure -> API layers
- **CQRS with MediatR**: Separate commands and queries for better scalability
- **Global Exception Handling**: Centralized error handling middleware
- **FluentValidation**: Input validation with detailed error messages
- **Generic Response Wrapper**: Consistent API response format
- **API Versioning**: Version 1.0 implemented with URL segment versioning

### Bonus Features Implemented
- **CQRS** with MediatR
- **FluentValidation** for all commands
- **Unit Tests** with xUnit, Moq, and FluentAssertions
- **Docker** support with multi-stage Dockerfile and docker-compose
- **Redis** caching support (optional, configured in docker-compose)
- **Role-based Authorization** (User/Admin roles)
- **API Versioning** via URL segments

## Postman Collection
Import `ProjectTaskManager.postman_collection.json` into Postman, or use the Swagger UI at `/swagger`.
## Architecture Overview

```
ProjectTaskManager/
├── src/
│   ├── ProjectTaskManager.Domain/          # Entities, Interfaces (no dependencies)
│   ├── ProjectTaskManager.Application/      # CQRS Handlers, DTOs, Validators, Behaviors
│   ├── ProjectTaskManager.Infrastructure/   # EF Core, Repositories, JWT, Password Services
│   └── ProjectTaskManager.API/              # Controllers, Middleware, DI Configuration
├── tests/
│   └── ProjectTaskManager.UnitTests/        # xUnit tests for all handlers
├── Dockerfile
├── docker-compose.yml
└── README.md
```

## Tech Stack

| Technology | Version |
|------------|---------|
| .NET | 9.0 |
| ASP.NET Core Web API | 9.0 |
| Entity Framework Core | 9.0 |
| SQL Server | 2022 |
| MediatR | 12.4.1 |
| FluentValidation | 11.11.0 |
| JWT Bearer | 9.0.0 |
| xUnit | 2.9.2 |
| Moq | 4.20.72 |
| FluentAssertions | 7.0.0 |
| Swashbuckle.AspNetCore | 7.2.0 |
| API Versioning | 8.1.0 |
| Redis | 7-alpine |
| Docker | 27.x |

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB, Express, or full instance)
- [Docker](https://www.docker.com/) (optional, for containerized deployment)
- [Redis](https://redis.io/) (optional, for caching)

## Getting Started

### Option 1: Local Development

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd ProjectTaskManager
   ```

2. **Update the connection string** in `src/ProjectTaskManager.API/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost\SQLEXPRESS;Database=ProjectTaskManagerDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
     },
     "JwtSettings": {
       "SecretKey": "YourSuperSecretKeyForJWTTokenGenerationThatMustBeAtLeast32CharactersLong!",
       "Issuer": "ProjectTaskManager",
       "Audience": "ProjectTaskManagerClient",
       "ExpireHours": 24
     }
   }
   ```

3. **Run database migrations:**
   ```bash
   cd src/ProjectTaskManager.API
   dotnet ef database update --project ..\ProjectTaskManager.Infrastructure --startup-project .
   ```

4. **Run the application:**
   ```bash
   dotnet run
   ```

5. **Open Swagger UI:**
   Navigate to `https://localhost:7000` or `http://localhost:5000`

### Option 2: Docker (Recommended)

1. **Build and run with Docker Compose:**
   ```bash
   docker-compose up --build
   ```

2. **Access the API:**
   - API: `http://localhost:5000`
   - Swagger UI: `http://localhost:5000/swagger`
   - SQL Server: `localhost:1433`
   - Redis: `localhost:6379`

3. **Run migrations inside the container:**
   ```bash
   docker exec -it projecttaskmanager-api dotnet ef database update --project src/ProjectTaskManager.Infrastructure --startup-project src/ProjectTaskManager.API
   ```

### Option 3: Visual Studio

1. Open `ProjectTaskManager.sln` in Visual Studio 2022+
2. Set `ProjectTaskManager.API` as the startup project
3. Press `F5` to run with debugging or `Ctrl+F5` without debugging

## API Endpoints

### Authentication (No Auth Required)
> These endpoints are public. No JWT token needed.

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/v1/Auth/register` | Register a new user |
| POST | `/api/v1/Auth/login` | Login and get JWT token |

### Projects (Requires JWT)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/Projects` | Get all projects (Admin sees all, User sees own) |
| GET | `/api/v1/Projects/{id}` | Get project by ID with tasks |
| POST | `/api/v1/Projects` | Create a new project |
| PUT | `/api/v1/Projects/{id}` | Update a project |
| DELETE | `/api/v1/Projects/{id}` | Delete a project |

### Tasks (Requires JWT)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/Tasks/project/{projectId}` | Get all tasks for a project |
| GET | `/api/v1/Tasks/{id}` | Get task by ID |
| POST | `/api/v1/Tasks` | Create a new task |
| PUT | `/api/v1/Tasks/{id}` | Update a task |
| PUT | `/api/v1/Tasks/{id}/status` | Update task status only |
| DELETE | `/api/v1/Tasks/{id}` | Delete a task |

## Authentication

All protected endpoints require a Bearer token in the Authorization header:

```
Authorization: Bearer <your-jwt-token>
```

### Sample Register Request:
```json
POST /api/v1/Auth/register
{
  "email": "user@example.com",
  "password": "Password123",
  "firstName": "John",
  "lastName": "Doe"
}
```

### Sample Login Request:
```json
POST /api/v1/Auth/login
{
  "email": "user@example.com",
  "password": "Password123"
}
```

### Sample Create Project Request:
```json
POST /api/v1/Projects
{
  "name": "My First Project",
  "description": "This is a sample project"
}
```

### Sample Create Task Request:
```json
POST /api/v1/Tasks
{
  "title": "Complete API Documentation",
  "description": "Write comprehensive API docs",
  "dueDate": "2025-12-31T23:59:59Z",
  "priority": "High",
  "projectId": "project-guid-here"
}
```

### Sample Update Task Status Request:
```json
PUT /api/v1/Tasks/{id}/status
{
  "status": "Completed"
}
```

### Sample Update Project Request:
```json
PUT /api/v1/Projects/{id}
{
  "name": "Updated Project Name",
  "description": "Updated description"
}
```

**TaskStatus Enum:**
- `Pending` = 0
- `InProgress` = 1
- `Completed` = 2
- `Cancelled` = 3

**TaskPriority Enum:**
- `Low` = 0
- `Medium` = 1
- `High` = 2
- `Critical` = 3

## Running Tests

```bash
cd tests/ProjectTaskManager.UnitTests
dotnet test
```

## Database Migrations

### Create a new migration:
```bash
cd src/ProjectTaskManager.API
dotnet ef migrations add MigrationName --project ..\ProjectTaskManager.Infrastructure
```

### Update database:
```bash
cd src/ProjectTaskManager.API
dotnet ef database update --project ..\ProjectTaskManager.Infrastructure
```

### Remove last migration:
```bash
cd src/ProjectTaskManager.API
dotnet ef migrations remove --project ..\ProjectTaskManager.Infrastructure
```

## Project Structure

```
src/
├── ProjectTaskManager.Domain/
│   ├── Common/
│   │   └── BaseEntity.cs
│   ├── Entities/
│   │   ├── User.cs
│   │   ├── Project.cs
│   │   └── ProjectTask.cs
│   └── Interfaces/
│       ├── IRepository.cs
│       └── IUnitOfWork.cs
│
├── ProjectTaskManager.Application/
│   ├── Common/
│   │   ├── ApiResponse.cs
│   │   └── Exceptions.cs
│   ├── DTOs/
│   │   ├── AuthDtos.cs
│   │   ├── ProjectDtos.cs
│   │   └── TaskDtos.cs
│   ├── Features/
│   │   ├── Auth/
│   │   │   ├── Commands/
│   │   │   └── Handlers/
│   │   ├── Projects/
│   │   │   ├── Commands/
│   │   │   ├── Queries/
│   │   │   └── Handlers/
│   │   └── Tasks/
│   │       ├── Commands/
│   │       ├── Queries/
│   │       └── Handlers/
│   ├── Validators/
│   ├── Behaviors/
│   └── DependencyInjection.cs
│
├── ProjectTaskManager.Infrastructure/
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── Migrations/
│   ├── Repositories/
│   │   ├── Repository.cs
│   │   ├── ProjectRepository.cs
│   │   ├── TaskRepository.cs
│   │   ├── UserRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Services/
│   │   ├── JwtService.cs
│   │   └── PasswordService.cs
│   └── DependencyInjection.cs
│
└── ProjectTaskManager.API/
    ├── Controllers/
    │   ├── AuthController.cs
    │   ├── ProjectsController.cs
    │   └── TasksController.cs
    ├── Middleware/
    │   └── GlobalExceptionHandlerMiddleware.cs
    ├── Services/
    │   └── CurrentUserService.cs
    ├── Program.cs
    └── appsettings.json
```

## Design Decisions

1. **Clean Architecture**: Domain layer has zero dependencies, ensuring business logic is framework-agnostic.
2. **CQRS with MediatR**: Commands and queries are separated for better scalability and maintainability.
3. **Repository Pattern with Unit of Work**: Abstracts data access and ensures transaction integrity.
4. **Generic Response Wrapper**: Provides consistent API responses with success flags, messages, and error lists.
5. **FluentValidation Pipeline Behavior**: Validates all incoming commands before they reach handlers.
6. **Role-based Authorization**: Users can only access their own resources; Admins can access everything.
7. **Global Exception Handling**: Centralized middleware catches all exceptions and returns consistent error responses.
8. **Docker Multi-Stage Build**: Optimized Dockerfile with separate build, publish, and runtime stages for smaller images.
9. **Health Checks**: Container health check ensures the API is running before traffic is routed.

## Docker Configuration

### docker-compose.yml
```yaml
version: '3.8'

services:
  api:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: projecttaskmanager-api
    ports:
      - "5000:8080"
      - "7000:8081"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=Server=sqlserver;Database=ProjectTaskManagerDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
      - ConnectionStrings__Redis=redis:6379
      - JwtSettings__SecretKey=YourSuperSecretKeyForJWTTokenGenerationThatMustBeAtLeast32CharactersLong!
    depends_on:
      sqlserver:
        condition: service_healthy
      redis:
        condition: service_started
    networks:
      - projecttaskmanager-network

  sqlserver:
    image: mcr.microsoft.com/mssql/server:2022-latest
    container_name: projecttaskmanager-sql
    ports:
      - "1433:1433"
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Passw0rd
      - MSSQL_PID=Express
    volumes:
      - sqlserver-data:/var/opt/mssql
    healthcheck:
      test: ["CMD", "/opt/mssql-tools/bin/sqlcmd", "-S", "localhost", "-U", "sa", "-P", "YourStrong@Passw0rd", "-Q", "SELECT 1"]
      interval: 10s
      timeout: 5s
      retries: 5
      start_period: 30s
    networks:
      - projecttaskmanager-network

  redis:
    image: redis:7-alpine
    container_name: projecttaskmanager-redis
    ports:
      - "6379:6379"
    volumes:
      - redis-data:/data
    networks:
      - projecttaskmanager-network

volumes:
  sqlserver-data:
  redis-data:

networks:
  projecttaskmanager-network:
    driver: bridge
```

### Dockerfile
```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy solution and project files first for better layer caching
COPY ["src/ProjectTaskManager.API/ProjectTaskManager.API.csproj", "src/ProjectTaskManager.API/"]
COPY ["src/ProjectTaskManager.Application/ProjectTaskManager.Application.csproj", "src/ProjectTaskManager.Application/"]
COPY ["src/ProjectTaskManager.Infrastructure/ProjectTaskManager.Infrastructure.csproj", "src/ProjectTaskManager.Infrastructure/"]
COPY ["src/ProjectTaskManager.Domain/ProjectTaskManager.Domain.csproj", "src/ProjectTaskManager.Domain/"]
COPY ["ProjectTaskManager.sln", "./"]

RUN dotnet restore "src/ProjectTaskManager.API/ProjectTaskManager.API.csproj"

# Copy everything and build
COPY . .
WORKDIR "/src/src/ProjectTaskManager.API"
RUN dotnet build "ProjectTaskManager.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ProjectTaskManager.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

COPY --from=publish /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3     CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "ProjectTaskManager.API.dll"]
```

## License

This project is for technical assessment purposes.
