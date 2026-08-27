# High-Level Technical Architecture

```text
Client
  |
  v
ASP.NET Core API
  |-- Controllers
  |-- API Versioning
  |-- Authentication / Authorization
  |-- Filters
  |-- Middleware
  |
  v
Application
  |-- DTOs
  |-- Validators
  |-- Mapping
  |-- Services
  |-- Interfaces
  |
  v
Domain
  |-- Entities
  |-- Events
  |-- Exceptions
  |
  v
Infrastructure
  |-- EF Core / SQL Server
  |-- Repositories
  |-- Unit of Work
  |-- Identity
  |-- Logging
  |
  v
SQL Server
```

## Authentication flow

1. User registers.
2. Password is hashed using ASP.NET Core PasswordHasher.
3. Login validates the password.
4. A short-lived JWT access token is issued.
5. A random refresh token is generated.
6. Only the SHA-256 refresh-token hash is stored.
7. Refresh rotates/revokes the old token and creates a new one.

## Error handling

The global exception middleware returns consistent `ProblemDetails` responses.

Validation failures return HTTP 400 with validation details.

## Security

- JWT issuer/audience/signature validation
- Short-lived access tokens
- Refresh-token rotation
- Password hashing
- Role authorization
- Configurable CORS
- HTTPS redirection
- Security response headers
- Input validation
- No secrets required in source control

## Production considerations

For a production deployment:
- use EF Core migrations;
- store secrets in a secret manager;
- restrict CORS to known origins;
- add rate limiting;
- add health checks;
- use centralized logging;
- add distributed caching where appropriate;
- use TLS at the edge/load balancer;
- add database indexes based on measured query plans.
