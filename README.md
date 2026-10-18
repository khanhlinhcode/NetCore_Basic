# NetCore_Basic — C# / .NET learning exercises

Personal **learning repository** for C# fundamentals, a sample ASP.NET Core Minimal API, and an ADO.NET + MySQL connection demo. **Not a production ERP or customer application.**

## Projects
- `CS002`–`CS007_Generic`: C# syntax, arrays, methods, OOP and generic-oriented exercises.
- `WebApplication1`: ASP.NET Core **.NET 10** template with GET `/weatherforecast` and development-time OpenAPI.
- `AdoNet`: C# / ADO.NET practice querying a MySQL table through `DbDataReader`.
- `AdoNet/MySQL`: local MySQL Docker Compose and sample database schema.

## Requirements
- .NET 10 SDK
- Docker with Docker Compose (for the MySQL demo)

## ASP.NET Core example
```bash
dotnet run --project WebApplication1
```
The project is a learning example, **not** a complete CRUD application.

## ADO.NET / MySQL demo
1. In `AdoNet/MySQL`, copy `.env.example` to `.env`. Replace all `CHANGE_ME_*` values with strong, **local-only** secrets. `.env` is gitignored.
2. Start the local database (the SQL initializer runs on the first creation of an empty volume):
   ```bash
   cd AdoNet/MySQL
   cp .env.example .env
   # Edit .env and replace placeholders before starting
   docker compose up -d
   ```
3. From the repository root, set the connection variables in your shell:
   ```bash
   export ADO_NET_DB_HOST=127.0.0.1
   export ADO_NET_DB_PORT=3307
   export ADO_NET_DB_NAME=MyDatabase
   export ADO_NET_DB_USER=net_demo
   export ADO_NET_DB_PASSWORD='<your-local-MYSQL_PASSWORD-from-.env>'
   dotnet run --project AdoNet
   ```
The code reads configuration from the environment; there is **no application password in tracked source**. Do not reuse any previously committed demo credentials for real systems.

## Repository hygiene
Build outputs (`bin/`, `obj/`) and local environment files are ignored. The repository was cleaned to keep source files and remove previously tracked build artifacts.

**Validation status:** Source and configuration changes are documented, but a complete `dotnet build`/database integration test is needed in a machine with the .NET SDK and Docker.
