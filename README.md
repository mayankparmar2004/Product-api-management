# # Product API Management

Complete .NET 8 RESTful Product API assessment implementation following the requested
folder structure.

## Stack
- .NET 8 / ASP.NET Core Web API
- SQL Server / EF Core
- JWT + refresh token rotation
- FluentValidation
- xUnit + Moq + WebApplicationFactory
- Swagger/OpenAPI
- Docker / Docker Compose
- Serilog structured logging
- API versioning
- Repository + Unit of Work
- Pagination, async EF queries, response compression
- Security headers and configurable CORS

## Structure

```text
src/
├── API/
│   ├── Controllers/
│   ├── Filters/
│   ├── Middleware/
│   ├── Extensions/
│   ├── Program.cs
│   └── appsettings.json
├── Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Mapping/
│   ├── Services/
│   └── Validators/
├── Domain/
│   ├── Entities/
│   ├── Enums/
│   ├── Events/
│   └── Exceptions/
└── Infrastructure/
    ├── Data/
    │   ├── Configurations/
    │   ├── Repositories/
    │   ├── ApplicationDbContext.cs
    │   └── UnitOfWork.cs
    ├── Identity/
    ├── Logging/
    └── Services/

tests/
├── API.Tests/
├── Application.Tests/
└── Infrastructure.Tests/
```

## Run

### Docker

```bash
docker compose up --build
```

Swagger:
`http://localhost:8080/swagger`

### Local

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project src/API
```

The local connection string is configured in `src/API/appsettings.json`.
Update the SQL Server credentials according to your local SQL Server setup.

## Authentication

Register:

```http
POST /api/v1/auth/register
{
  "email": "candidate@example.com",
  "password": "Password123!"
}
```

Login:

```http
POST /api/v1/auth/login
{
  "email": "candidate@example.com",
  "password": "Password123!"
}
```

Use the returned access token with:

`Authorization: Bearer <token>`

Swagger UI provides an `Authorize` button where the access token can be entered as:

`Bearer <token>`

Refresh:

```http
POST /api/v1/auth/refresh
{
  "refreshToken": "<refresh-token>"
}
```

## Product endpoints

- `GET /api/v1/products?page=1&pageSize=10`
- `GET /api/v1/products/{id}`
- `POST /api/v1/products`
- `PUT /api/v1/products/{id}`
- `DELETE /api/v1/products/{id}`

All product endpoints require authentication. Delete requires `Admin`.

## Notes

`EnsureCreatedAsync()` is used to make the assessment easy to run. In production,
replace this with versioned EF Core migrations.

Never commit production secrets, JWT keys, passwords, or API credentials.
Done updated
