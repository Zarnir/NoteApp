# Note App

A modern, full-stack note-taking application built with Vue 3 + TypeScript frontend and ASP.NET Core backend.

## 🏗️ Software Architecture

```
┌─────────────────────────────────────────────────────────┐
│                      Client Layer                        │
│  Vue 3 SPA (Browser) - http://localhost:3000/5173      │
└────────────────────┬────────────────────────────────────┘
                     │ HTTP/REST API
                     │ JWT Bearer Token
┌────────────────────▼────────────────────────────────────┐
│                   Backend API Layer                      │
│     ASP.NET Core 8.0 - http://localhost:8080/5000      │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐  │
│  │ Controllers  │  │ Auth Service │  │ Note Service │  │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘  │
│         └──────────────────┴──────────────────┘          │
│                   Dapper ORM Layer                       │
└────────────────────┬────────────────────────────────────┘
                     │ ADO.NET / TCP
┌────────────────────▼────────────────────────────────────┐
│                  Data Layer (SQL Server)                 │
│            SQL Server 2022 - localhost:1433             │
│  ┌──────────────┐            ┌──────────────┐          │
│  │ Users Table  │────────────│ Notes Table  │          │
│  │  - Id        │            │  - Id        │          │
│  │  - Username  │            │  - UserId FK │          │
│  │  - Password  │            │  - Title     │          │
│  └──────────────┘            │  - Content   │          │
│                               └──────────────┘          │
└─────────────────────────────────────────────────────────┘
```

## 🛠️ Tech Stack

### Frontend
| Technology | Version | Purpose |
|-----------|---------|---------|
| **Vue.js** | 3.5.13 | Progressive JavaScript framework |
| **TypeScript** | 5.6.3 | Type-safe JavaScript |
| **Vite** | 6.0.5 | Build tool and dev server |
| **Pinia** | 2.3.0 | State management |
| **Vue Router** | 4.5.0 | Client-side routing |
| **Tailwind CSS** | 4.0.0 | Utility-first CSS framework |
| **Axios** | 1.7.9 | HTTP client |
| **ESLint** | 9.17.0 | Linting (Airbnb style) |
| **Prettier** | 3.4.2 | Code formatting |

### Backend
| Technology | Version | Purpose |
|-----------|---------|---------|
| **ASP.NET Core** | 8.0 | Web API framework |
| **C#** | 12 | Programming language |
| **Dapper** | 2.1.35 | Micro ORM for database access |
| **BCrypt.Net** | 0.1.0 | Password hashing |
| **JWT Bearer** | 8.0.0 | Authentication tokens |
| **SQL Server** | 2022 | Relational database |

### DevOps
| Technology | Purpose |
|-----------|---------|
| **Docker** | Containerization |
| **Docker Compose** | Multi-container orchestration |

### Architecture Pattern
- **Client-Server Architecture**: SPA frontend communicates with REST API backend
- **Repository Pattern**: Data access abstraction via Dapper
- **JWT Authentication**: Stateless token-based auth
- **RESTful API**: Standard HTTP methods (GET, POST, PUT, DELETE)

## 📁 Project Structure

```
note-app/
├── note-app-frontend/       # Vue 3 + TypeScript frontend
├── note-app-backend/        # ASP.NET Core backend API
├── docker-compose.yml       # Docker orchestration
└── init-db.sql             # Database initialization script
```

## ✨ Features

- 🔐 **User Authentication** - JWT-based secure authentication
- 📝 **Note Management** - Create, read, update, delete notes
- 🔍 **Search** - Search notes by title
- 🗂️ **Sorting** - Sort notes by created date or updated date
- 🎨 **Modern UI** - Clean, aesthetic interface with Tailwind CSS
- 📱 **Responsive** - Works on desktop and mobile devices

## 🚀 Quick Start

### Option 1: Docker (Recommended)

**Prerequisites:**
- Docker Desktop installed
- Docker Compose installed

**Run:**
```bash
# Clone the repository
git clone <repository-url>
cd note-app

# Start all services
docker-compose up --build

# Access the application
# Frontend: http://localhost:3000
# Backend: http://localhost:8080
# Database: localhost:1433
```

### Option 2: Local Development

**Prerequisites:**
- Node.js 20+ and npm
- .NET 8.0 SDK
- SQL Server 2022 (or Docker for SQL Server only)

**Setup:**

1. **Start SQL Server:**
   ```bash
   # Option A: Use Docker for SQL Server only
   docker-compose up db
   
   # Option B: Use local SQL Server instance
   # Make sure SQL Server is running on localhost:1433
   ```

2. **Initialize Database:**
   ```bash
   # Connect to SQL Server and run init-db.sql
   sqlcmd -S localhost -U sa -P Password#2026! -i init-db.sql
   ```

3. **Run Backend:**
   ```bash
   cd note-app-backend
   dotnet restore
   dotnet run
   # Backend runs on http://localhost:5000
   ```

4. **Run Frontend:**
   ```bash
   cd note-app-frontend
   npm install
   npm run dev
   # Frontend runs on http://localhost:5173
   ```

## 🔧 Configuration

### Docker vs Local Development

| Configuration | Docker | Local Development |
|--------------|--------|-------------------|
| Frontend API URL | `http://localhost:8080/api` | `http://localhost:5000/api` |
| Backend DB Server | `db` (container name) | `localhost` |
| Frontend Port | 3000 | 5173 |
| Backend Port | 8080 | 5000 |

### Environment Variables

**Frontend** (`note-app-frontend/.env`):
```env
# For local development
VITE_API_URL=http://localhost:5000/api

# For Docker (set via docker-compose)
VITE_API_URL=http://localhost:8080/api
```

**Backend** (`note-app-backend/appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=NoteDb;User Id=sa;Password=Password#2026!;TrustServerCertificate=True;"
  }
}
```

For Docker, the connection string is overridden via environment variable in `docker-compose.yml`:
```yaml
ConnectionStrings__DefaultConnection: "Server=db;Database=NoteDb;User Id=sa;Password=Password#2026!;TrustServerCertificate=True;"
```

## 📚 API Documentation

### Authentication Endpoints

**Register:**
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "john",
  "password": "SecurePass123!"
}
```

**Login:**
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "john",
  "password": "SecurePass123!"
}

Response: { "token": "jwt-token-here" }
```

### Notes Endpoints (Requires Authentication)

**Get All Notes:**
```http
GET /api/notes?search=optional-search-term
Authorization: Bearer {token}
```

**Create Note:**
```http
POST /api/notes
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "My Note",
  "content": "Note content here"
}
```

**Update Note:**
```http
PUT /api/notes/{id}
Authorization: Bearer {token}
Content-Type: application/json

{
  "title": "Updated Title",
  "content": "Updated content"
}
```

**Delete Note:**
```http
DELETE /api/notes/{id}
Authorization: Bearer {token}
```

## 🗄️ Database Schema

```sql
-- Users table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(50) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Notes table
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

## 🧪 Testing

**Backend:**
```bash
cd note-app-backend
dotnet test
```

**Frontend:**
```bash
cd note-app-frontend
npm run test
```

**Linting:**
```bash
# Frontend
cd note-app-frontend
npm run lint        # Check for issues
npm run lint:fix    # Auto-fix issues
npm run format      # Format with Prettier
```

## 🛠️ Development

### Code Style

- **Frontend**: Airbnb TypeScript style guide with ESLint
- **Backend**: C# standard conventions
- **Formatting**: Prettier (frontend), built-in formatter (backend)

### Project Structure Details

See individual README files:
- [Frontend README](./note-app-frontend/README.md)
- [Backend README](./note-app-backend/README.md)

## 🐳 Docker Services

The `docker-compose.yml` orchestrates 4 services:

1. **db** - SQL Server 2022 database
2. **db-init** - Runs initialization script (exits after completion)
3. **backend** - ASP.NET Core API
4. **frontend** - Vite preview server serving Vue app

Services start in order with health checks to ensure dependencies are ready.

## 🔒 Security

- Passwords are hashed using BCrypt
- JWT tokens for authentication
- HTTPS/SSL ready (configure certificates in production)
- CORS properly configured
- SQL injection protection via Dapper parameterized queries

## 📝 License

This project is licensed under the MIT License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a Pull Request

## 📞 Support

For issues and questions, please create an issue in the repository.

---

**Built with ❤️ using Vue 3, ASP.NET Core, and SQL Server**
