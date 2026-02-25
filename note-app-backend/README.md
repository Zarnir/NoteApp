# Note App Backend

ASP.NET Core 8.0 Web API with Dapper ORM and JWT authentication for the Note App.

## 🛠️ Tech Stack

- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12
- **ORM**: Dapper (micro-ORM)
- **Database**: SQL Server 2022
- **Authentication**: JWT Bearer Tokens
- **Password Hashing**: BCrypt.Net
- **API Documentation**: Swagger/OpenAPI

## 📁 Project Structure

```
note-app-backend/
├── Controllers/         # API endpoints
│   ├── AuthController.cs    # Authentication endpoints
│   └── NotesController.cs   # Notes CRUD endpoints
├── DTOs/               # Data Transfer Objects
│   ├── LoginRequest.cs      # Login request model
│   ├── RegisterRequest.cs   # Register request model
│   └── NoteRequest.cs       # Note create/update model
├── Models/             # Domain models
│   ├── User.cs             # User entity
│   └── Note.cs             # Note entity
├── Repositories/       # Data access layer
│   ├── IUserRepository.cs   # User repository interface
│   ├── UserRepository.cs    # User repository implementation
│   ├── INoteRepository.cs   # Note repository interface
│   └── NoteRepository.cs    # Note repository implementation
├── Services/           # Business logic layer
│   ├── IAuthService.cs      # Auth service interface
│   └── AuthService.cs       # Auth service implementation
├── appsettings.json    # Configuration
├── Program.cs          # Application entry point
└── Dockerfile          # Docker configuration
```

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK
- SQL Server 2022 (or Docker)
- Visual Studio 2022 / VS Code / Rider (optional)

### Installation

```bash
# Restore NuGet packages
dotnet restore

# Build the project
dotnet build
```

### Database Setup

**Option 1: Docker (Recommended)**
```bash
# Start SQL Server container
docker-compose up db

# Wait for SQL Server to be ready, then run initialization script
sqlcmd -S localhost -U sa -P Password#2026! -i ../init-db.sql
```

**Option 2: Local SQL Server**
```bash
# Run initialization script on local SQL Server
sqlcmd -S localhost -U sa -P YourPassword -i ../init-db.sql
```

### Running the Application

```bash
# Run in development mode
dotnet run

# Run with hot reload
dotnet watch run

# The API will be available at:
# - HTTP: http://localhost:5000
# - HTTPS: https://localhost:5001 (requires dev certificate)
# - Swagger: http://localhost:5000/swagger
```

## 🔧 Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=NoteDb;User Id=sa;Password=Password#2026!;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "super-secret-key-change-in-production-min-32-chars",
    "Issuer": "note-app",
    "Audience": "note-app",
    "ExpiryInMinutes": 60
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Environment Variables (Docker)

When running in Docker, configuration can be overridden via environment variables:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Server=db;Database=NoteDb;...
  - Jwt__Key=your-secret-key
  - ASPNETCORE_ENVIRONMENT=Development
```

### CORS Configuration

The API is configured with different CORS policies for development and production:

**Development:**
- Allows: `http://localhost:5173`, `http://localhost:3000`, `http://localhost:8080`
- Methods: All
- Headers: All
- Credentials: Enabled

**Production:**
- Allows: All origins (configure this for your specific domains)
- Methods: All
- Headers: All

## 📚 API Endpoints

### Authentication

#### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "john",
  "password": "SecurePass123!"
}

Response: 200 OK
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "john",
  "password": "SecurePass123!"
}

Response: 200 OK
{
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Notes (Requires Authentication)

All notes endpoints require JWT token in Authorization header:
```
Authorization: Bearer {token}
```

#### Get All User Notes
```http
GET /api/notes?search=optional
Authorization: Bearer {token}

Response: 200 OK
[
  {
    "id": 1,
    "userId": 1,
    "title": "My Note",
    "content": "Note content",
    "createdAt": "2026-02-25T10:00:00Z",
    "updatedAt": "2026-02-25T10:00:00Z"
  }
]
```

#### Get Single Note
```http
GET /api/notes/{id}
Authorization: Bearer {token}

Response: 200 OK
{
  "id": 1,
  "userId": 1,
  "title": "My Note",
  "content": "Note content",
  "createdAt": "2026-02-25T10:00:00Z",
  "updatedAt": "2026-02-25T10:00:00Z"
}
```

#### Create Note
```http
POST /api/notes
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "New Note",
  "content": "Note content"
}

Response: 201 Created
{
  "id": 2,
  "userId": 1,
  "title": "New Note",
  "content": "Note content",
  "createdAt": "2026-02-25T10:30:00Z",
  "updatedAt": "2026-02-25T10:30:00Z"
}
```

#### Update Note
```http
PUT /api/notes/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Updated Title",
  "content": "Updated content"
}

Response: 200 OK
{
  "id": 1,
  "userId": 1,
  "title": "Updated Title",
  "content": "Updated content",
  "createdAt": "2026-02-25T10:00:00Z",
  "updatedAt": "2026-02-25T11:00:00Z"
}
```

#### Delete Note
```http
DELETE /api/notes/{id}
Authorization: Bearer {token}

Response: 204 No Content
```

## 🗄️ Database Schema

### Users Table
```sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
```

### Notes Table
```sql
CREATE TABLE Notes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Content NVARCHAR(MAX),
    CreatedAt DATETIME DEFAULT GETDATE(),
    UpdatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
```

## 🔐 Security

### Password Hashing

Passwords are hashed using BCrypt with work factor 11:
```csharp
var passwordHash = BCrypt.Net.BCrypt.HashPassword(password, 11);
var isValid = BCrypt.Net.BCrypt.Verify(password, passwordHash);
```

### JWT Authentication

JWT tokens are generated with:
- **Algorithm**: HS256 (HMAC SHA-256)
- **Claims**: User ID, Username
- **Expiry**: 60 minutes (configurable)
- **Issuer/Audience**: Validated on each request

Token generation:
```csharp
var claims = new[]
{
    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
    new Claim(ClaimTypes.Name, user.Username)
};

var token = new JwtSecurityToken(
    issuer: _jwtIssuer,
    audience: _jwtAudience,
    claims: claims,
    expires: DateTime.UtcNow.AddMinutes(_jwtExpiryMinutes),
    signingCredentials: credentials
);
```

### SQL Injection Protection

All database queries use parameterized queries via Dapper:
```csharp
var user = await _connection.QueryFirstOrDefaultAsync<User>(
    "SELECT * FROM Users WHERE Username = @Username",
    new { Username = username }
);
```

### Authorization

Notes endpoints verify user ownership:
```csharp
if (note.UserId != userId)
{
    return Forbid();
}
```

## 🧪 Testing

### Unit Tests (Future)
```bash
dotnet test
```

### Manual Testing with Swagger

1. Start the application: `dotnet run`
2. Navigate to: `http://localhost:5000/swagger`
3. Test endpoints directly from Swagger UI

### Testing with curl

**Register:**
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test","password":"Test123!"}'
```

**Login:**
```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"test","password":"Test123!"}'
```

**Get Notes:**
```bash
curl -X GET http://localhost:5000/api/notes \
  -H "Authorization: Bearer {your-token}"
```

## 📦 Dependencies

### Main Packages
```xml
<PackageReference Include="Dapper" Version="2.1.35" />
<PackageReference Include="Microsoft.Data.SqlClient" Version="5.1.5" />
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.0" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.5.0" />
```

### Why Dapper?

**Advantages:**
- 3x faster than Entity Framework Core
- Direct SQL control and optimization
- Minimal overhead and memory usage
- Simple and easy to understand
- No migrations or change tracking

**Trade-offs:**
- Manual SQL writing (more control, more work)
- No automatic migrations
- No LINQ support (raw SQL only)

## 🐳 Docker

### Dockerfile

Multi-stage build for optimization:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# Build application

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
# Run application
```

### Build and Run

```bash
# Build Docker image
docker build -t note-app-backend .

# Run container
docker run -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal;..." \
  note-app-backend
```

## 🔧 Development

### Hot Reload

```bash
# Watch for changes and auto-reload
dotnet watch run
```

### Code Style

Follow C# standard conventions:
- PascalCase for classes, methods, properties
- camelCase for private fields (with underscore prefix)
- Async methods end with "Async" suffix
- Interfaces start with "I" prefix

### Project Architecture

The project follows a layered architecture:

```
Controllers → Services → Repositories → Database
     ↓            ↓            ↓
   DTOs       Business      Dapper
             Logic         Queries
```

**Layers:**
1. **Controllers**: Handle HTTP requests/responses
2. **Services**: Business logic and orchestration
3. **Repositories**: Data access and queries
4. **Models**: Domain entities

## 🚀 Deployment

### Production Considerations

1. **Change JWT Secret**:
   - Use a strong, random secret key
   - Store in environment variables or Azure Key Vault

2. **Configure CORS**:
   - Restrict to specific domains
   - Remove wildcard origins

3. **Use HTTPS**:
   - Configure SSL certificates
   - Redirect HTTP to HTTPS

4. **Connection String Security**:
   - Use managed identity (Azure)
   - Store in Key Vault
   - Never commit credentials

5. **Logging**:
   - Use structured logging (Serilog)
   - Log to Application Insights or ELK

6. **Rate Limiting**:
   - Add rate limiting middleware
   - Protect against abuse

## 🔍 Troubleshooting

### Common Issues

**Database Connection Failed:**
- Check SQL Server is running
- Verify connection string is correct
- Check TrustServerCertificate is set to True
- Ensure firewall allows connection

**401 Unauthorized:**
- Check JWT token is valid and not expired
- Verify token is in Authorization header
- Check JWT configuration (Key, Issuer, Audience)

**CORS Errors:**
- Add frontend origin to CORS policy
- Check CORS middleware is before Authorization
- Verify AllowCredentials matches request

**Build Errors:**
- Clean solution: `dotnet clean`
- Restore packages: `dotnet restore`
- Check .NET SDK version: `dotnet --version`

## 📖 Learn More

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)
- [Dapper Documentation](https://github.com/DapperLib/Dapper)
- [JWT Authentication](https://jwt.io/)
- [SQL Server Documentation](https://docs.microsoft.com/sql/sql-server)

---

**For frontend documentation, see [Frontend README](../note-app-frontend/README.md)**
