# HangfireExample

ASP.NET Core Web API (.NET 9) demonstrating Hangfire background job processing with SQL Server storage.

## Project Structure

```
HangfireExample/
├── Controllers/        # JobController - REST endpoints for job management
├── Services/           # IJobService / JobService - business logic & job implementations
├── Models/             # DTOs (RecurringJobRequest, BulkEmailRequest, JobResponse, etc.)
├── Configuration/      # HangfireConfiguration - extension method for Hangfire setup
├── Authorization/      # HangfireAuthorizationFilter - dashboard access control
├── Program.cs          # App startup, DI registration, Hangfire wiring
└── appsettings.json    # Connection strings, logging config
```

## Build & Run

```bash
dotnet build
dotnet run
```

- HTTP:  http://localhost:5203
- HTTPS: https://localhost:7071
- Hangfire Dashboard: /hangfire
- Swagger UI: /swagger

## Key Dependencies

| Package | Version | Purpose |
|---|---|---|
| Hangfire.Core | 1.8.14 | Background job processing |
| Hangfire.SqlServer | 1.8.14 | SQL Server storage backend |
| Hangfire.AspNetCore | 1.8.14 | ASP.NET Core integration |
| Swashbuckle.AspNetCore | 6.8.1 | Swagger/OpenAPI UI |
| Microsoft.Data.SqlClient | 6.0.2 | SQL Server connectivity |
| Newtonsoft.Json | 13.0.3 | JSON serialization |

## Architecture

### Job Queues (priority order)
1. `critical` - high-priority jobs (e.g., payment processing)
2. `default` - standard jobs (e.g., emails, reports)
3. `background` - low-priority jobs (e.g., cleanup, backups)

Decorate job methods with `[Queue("queue-name")]` to assign them.

### Job Patterns Used
- **Fire-and-forget:** `BackgroundJob.Enqueue(() => ...)`
- **Delayed:** `BackgroundJob.Schedule(() => ..., TimeSpan.FromX(...))`
- **Recurring:** `RecurringJob.AddOrUpdate("id", () => ..., "cron-expression")`
- **Continuation:** `BackgroundJob.ContinueJobWith(parentId, () => ...)`

### Worker Count
Configured dynamically: `Environment.ProcessorCount * 2`

### On Startup
A recurring job is automatically registered in `Program.cs` that calls `RollbackHold(holdId: 1)` every minute.

## Database

Uses SQL Server with Windows Authentication (Integrated Security) by default. Connection string is in `appsettings.json`. The `JobService` also demonstrates direct stored procedure calls (e.g., `rollback_hold`).

Advanced Hangfire SQL options:
- Command batch max timeout: 5 minutes
- Sliding invisibility timeout: 5 minutes
- Queue poll interval: zero (immediate)
- Use global locks: disabled

## Authorization

`HangfireAuthorizationFilter`:
- **Development:** all requests allowed
- **Production:** requires authenticated identity (`User.Identity.IsAuthenticated`)
- See the filter for commented examples of role/claim/IP-based restrictions

## Adding New Jobs

1. Add a method to `JobService` (and `IJobService` if it needs to be injected elsewhere)
2. Decorate with `[Queue("queue-name")]` — use `critical`, `default`, or `background`
3. Enqueue from `JobController` or any other service via one of the Hangfire job patterns above
4. Register any new recurring jobs in `Program.cs` after `app.UseHangfireDashboard()`
