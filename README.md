# Survey Basket API

A production-ready **ASP.NET Core (.NET 11)** Web API for managing polls, questions, voting, and survey analytics, built with clean architecture principles, strong security, caching, background jobs, and observability.

---

## Key Highlights & Engineering Impact

- **39 RESTful Endpoints** across 8 controllers (`Auth`, `Account`, `Polls`, `Questions`, `Votes`, `Results`, `Users`, `Roles`) with standardized `Result` / `ProblemDetails` error handling.
- **High-Performance Caching**: Implemented Microsoft's **`HybridCache`** backed by `IDistributedCache` (`AddDistributedMemoryCache`) in `QuestionService` to reduce database round-trips on frequently accessed poll questions, with automatic cache invalidation on updates/toggles.
- **Security & Access Control**:
  - **JWT Bearer Authentication** with **Refresh Tokens** and token revocation.
  - **Fine-Grained RBAC (Permission-Based Authorization)** using custom `[HasPermission]` attributes, `PermissionAuthorizationHandler`, and `PermissionAuthorizationPolicyProvider`.
  - **Rate Limiting** (`Microsoft.AspNetCore.RateLimiting`) with IP-based, User-based, and Concurrency policies to protect against abuse and brute-force attacks.
  - **Safe Logging**: Structured logging with **Serilog** without exposing sensitive credentials.
- **Background Processing**: Integrated **Hangfire** with SQL Server storage and secured dashboard for asynchronous email notifications and recurring jobs.
- **Observability & Diagnostics**: Configured **Health Checks** (`/health`) monitoring SQL Server and Hangfire with `AspNetCore.HealthChecks.UI.Client`.
- **Developer Experience**:
  - **Swagger / OpenAPI** documentation with JWT Bearer support and XML comments.
  - **FluentValidation** for request validation and **Mapster** for fast object mapping.
  - **Entity Framework Core** with SQL Server, audit trails, and migrations.

---

## Tech Stack

- **Framework**: .NET 11 (`net11.0`), ASP.NET Core Web API
- **Database & ORM**: SQL Server, Entity Framework Core 10
- **Caching**: `Microsoft.Extensions.Caching.Hybrid` (`HybridCache` + `IDistributedCache`)
- **Authentication & Authorization**: ASP.NET Core Identity, JWT Bearer, Custom Permission Policies
- **Background Jobs**: Hangfire (SQL Server + Basic Auth Dashboard)
- **Validation & Mapping**: FluentValidation, Mapster
- **Logging & Health**: Serilog, AspNetCore.HealthChecks
- **API Docs**: Swashbuckle (Swagger)

---

## Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or SQL Server instance)

### 1. Clone the Repository

```bash
git clone https://github.com/ziadhanii/Survey-Basket-API.git
cd Survey-Basket-API
```

### 2. Configure `appsettings.json`

Update the connection strings and settings in `API/appsettings.json` (or use User Secrets):

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=SurveyBasket;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True",
  "HangfireConnection": "Server=.;Database=SurveyBasketJobs;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True"
}
```

### 3. Apply Database Migrations

```bash
dotnet ef database update --project API/API.csproj
```

### 4. Build & Run

```bash
dotnet build SurveyBasket.slnx
dotnet run --project API/API.csproj
```

Once running, open Swagger UI at `/swagger` (or the URL shown in the terminal).
