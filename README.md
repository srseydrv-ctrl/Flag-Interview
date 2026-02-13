# Feature Flag Engine (.NET 10)

A production-ready skeleton for a Feature Flag system with Phase 1 and Phase 2 requirements.

## Stack
- .NET 10
- Entity Framework Core (SQL Server)
- REST API

## Setup
1. Restore packages: `dotnet restore`
2. Update Connection String in `appsettings.json`.
3. Create Database:
   - Option A: Use EF Core: `dotnet ef migrations add InitialCreate` then `dotnet ef database update`
   - Option B: Run `Scripts/schema.sql` manually.
4. Run: `dotnet run`

## API Usage

### Create Flag
POST /api/flags
{
  "key": "dark_mode",
  "description": "Enables dark theme",
  "defaultEnabled": false
}

### Add User Override
POST /api/flags/dark_mode/overrides
{
  "type": 1,
  "target": "user_123",
  "enabled": true
}

### Evaluate
POST /api/flags/evaluate
{
  "key": "dark_mode",
  "userId": "user_123",
  "groupId": "beta_testers",
  "region": "US"
}

## Assumptions
- Validation happens at the Service layer.
- Performance optimizations (indexing) applied via SQL scripts and Fluent API.
- Region support added as requested in Phase 2.
