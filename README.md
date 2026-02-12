# ClinicPOS

ระบบ Point of Sale สำหรับคลินิก - Multi-tenant Application

## 🏗️ Architecture

```
ClinicPOS/
├── backend/                    # .NET 10 Web API
│   ├── Clinic.Domain/          # Entities, Value Objects
│   ├── Clinic.Application/     # Business Logic, Services, DTOs
│   ├── Clinic.Infrastructure/  # Database, External Services
│   ├── Clinic.WebApi/          # Controllers, Middleware, Filters
│   └── Clinic.Tests/           # Unit Tests (xUnit)
├── frontend/                   # Next.js 16 (React 19)
└── docker-compose.yml          # PostgreSQL Container
```

## 🚀 Tech Stack

### Backend
- **.NET 10** - Web API Framework
- **Entity Framework Core 10** - ORM with PostgreSQL
- **FluentValidation** - Request Validation
- **JWT Authentication** - Token-based Auth

### Frontend
- **Next.js 16** - React Framework
- **React 19** - UI Library
- **TailwindCSS 4** - Styling
- **TypeScript** - Type Safety

### Database
- **PostgreSQL 16** - Primary Database

### Testing
- **xUnit** - Test Framework
- **Moq** - Mocking Library
- **FluentAssertions** - Assertion Library

## 📋 Features

### Multi-Tenancy
- Tenant isolation ผ่าน Global Query Filters
- Header-based tenant identification (`X-Tenant-Id`)

### Authorization
| Role   | Permissions                          |
|--------|--------------------------------------|
| Admin  | Full access - CRUD ทุก resource      |
| User   | Create/Read/Update (ไม่สามารถ Delete) |
| Viewer | Read only                            |

### API Endpoints

| Module   | Endpoints                                      |
|----------|------------------------------------------------|
| Auth     | `POST /api/auth/login`                         |
| Tenants  | `GET /api/tenants`, `POST /api/tenants`        |
| Branches | `GET /api/branches`, `GET /api/roles`          |
| Patients | `GET/POST/PUT/DELETE /api/patients`            |
| Users    | `GET/POST /api/users`, `PUT /api/users/{id}/role`, `PUT /api/users/{id}/branches` |

## 🛠️ Getting Started

### Prerequisites
- .NET 10 SDK
- Node.js 20+
- Docker & Docker Compose

### 1. Start Database
```bash
docker-compose up -d
```

### 2. Run Backend
```bash
cd backend
dotnet run
```
Backend will start at: `http://localhost:5062`

### 3. Run Frontend
```bash
cd frontend
npm install
npm run dev
```
Frontend will start at: `http://localhost:3000`

## 🔐 Demo Credentials

| Username | Password    | Role   |
|----------|-------------|--------|
| admin    | Admin@123   | Admin  |
| user     | User@123    | User   |
| viewer   | Viewer@123  | Viewer |

**Tenant ID:** `11111111-1111-1111-1111-111111111111`

## 🧪 Running Tests

```bash
cd backend/Clinic.Tests
dotnet test
```

### Test Coverage
- ✅ PatientsController (10 tests)
- ✅ BranchesController (6 tests)
- ✅ TenantsController (6 tests)
- ✅ UsersController (8 tests)

**Total: 30 tests**

## 📁 Project Structure

### Backend Layers

```
Clinic.Domain/
├── Entities/           # Patient, Branch, Tenant, User, Role, Permission
└── Common/             # BaseEntity, ISoftDelete

Clinic.Application/
├── Patients/           # PatientService, DTOs, Validators
├── Auth/               # AuthService, UserService, JWT
├── Tenants/            # ITenantContext
└── Common/             # Result<T>, Error, PagedResult

Clinic.Infrastructure/
├── Persistence/        # ClinicDbContext, Migrations
└── Seeding/            # DatabaseSeeder

Clinic.WebApi/
├── Controllers/        # REST API Controllers
├── Middleware/         # TenantMiddleware, ErrorHandling
└── Filters/            # RequirePermission, RequireAuthentication
```

### Frontend Structure

```
frontend/
├── app/
│   ├── layout.tsx      # Root Layout with AuthProvider
│   ├── page.tsx        # Home/Dashboard
│   └── login/          # Login Page
├── components/
│   ├── Navbar.tsx      # Navigation with Permission-based UI
│   └── AuthGuard.tsx   # Route Protection
└── lib/
    ├── auth.tsx        # AuthProvider, useAuth Hook
    └── api.ts          # API Client with Interceptors
```

## 📝 API Documentation

### Headers Required
```
Authorization: Bearer <jwt_token>
X-Tenant-Id: <tenant_guid>
Content-Type: application/json
```

### Error Response Format
```json
{
  "type": "NotFound | Validation | Conflict",
  "message": "Error description",
  "errors": {}
}
```

## 🔧 Configuration

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=clinicpos;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Key": "your-secret-key",
    "Issuer": "ClinicPOS",
    "Audience": "ClinicPOS",
    "ExpirationHours": 24
  }
}
```

## 📚 AI Prompts

ดู [AI_PROMPTS.md](AI_PROMPTS.md) สำหรับ prompts ทั้งหมดที่ใช้ในการพัฒนาโปรเจคนี้

## 📄 License

MIT License
