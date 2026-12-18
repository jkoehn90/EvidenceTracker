# Evidence Tracker

A small ASP.NET Core Web API for tracking evidence items and their chain of custody, with automatic audit logging and a SQL Server dashboard view. This is a personal learning project with fictional sample data, built to practice the Microsoft stack (C#, ASP.NET Core, Entity Framework Core, SQL Server, jQuery/AJAX).

## Features
- **Cases and evidence items:** CRUD endpoints for cases, evidence items, and custody events.
- **Chain of custody:** `POST /api/EvidenceItems/{id}/transfer` records who handed an item to whom, and why. Each transfer starts from the previous holder ("Intake" for the first one).
- **Automatic audit log:** Every insert, update, and delete made through the data layer writes an `AuditLog` row (entity, key, action, and the names of changed fields), by overriding `SaveChangesAsync` in the DbContext.
- **SQL dashboard:** A view (`vw_CaseDashboard`) summarizes evidence counts per case, and a stored procedure (`usp_GetCaseSummary`) returns an item-by-item custody history.
- **Simple front end:** A single jQuery/AJAX page (`wwwroot/index.html`) shows the dashboard and audit log and lets you submit a transfer.

## Tech stack
.NET 10 (LTS), ASP.NET Core Web API, Entity Framework Core 10 (code-first migrations), SQL Server 2025 Developer, jQuery, xUnit.

## Getting started
**Prerequisites:** .NET 10 SDK, SQL Server (a local Developer or Express instance), and Visual Studio 2026 or the `dotnet` CLI.

1. Check the connection string in `appsettings.json` (it defaults to `Server=localhost;Database=EvidenceTracker;Trusted_Connection=True;TrustServerCertificate=True;`).
2. Create the database and tables: `dotnet ef database update`
3. In SQL Server Management Studio, run the scripts in the `Database/` folder once. The view and stored procedure aren't part of the EF migrations.
4. Run the app (`dotnet run` or F5) and browse to `https://localhost:7172/`. The port may differ, so check the console output.

## API overview
| Endpoint | Purpose |
|---|---|
| `GET/POST/PUT/DELETE /api/Cases` | Manage cases |
| `GET/POST/PUT/DELETE /api/EvidenceItems` | Manage evidence items |
| `POST /api/EvidenceItems/{id}/transfer` | Record a custody transfer |
| `GET /api/CustodyEvents` | List custody events |
| `GET /api/AuditLogs` | Most recent 100 audit entries |
| `GET /api/Dashboard` | Case summary from the SQL view |
| `GET /api/Dashboard/{caseId}/summary` | Custody history from the stored procedure |

## Tests
Run `dotnet test` or use Test Explorer in Visual Studio. The xUnit tests cover custody-chain logic and audit logging using EF Core's in-memory provider.

## Possible next steps
- Add authentication and record the signed-in user on audit entries.
- Add a report (SSRS) and a data import (SSIS) for case data.
- Validate transfers against item status and add paging to list endpoints.