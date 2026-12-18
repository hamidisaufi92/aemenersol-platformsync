# AEM Enersol — Platform/Well Sync

A .NET 8 console application that logs in to the AEM Enersol test API, fetches
the platform and well data, and upserts it into a SQL Server LocalDB database
using Entity Framework Core (Code First).

## Requirements

- .NET 8 SDK
- SQL Server LocalDB (installed with Visual Studio, or via `sqllocaldb`)

## Setup

1. Restore packages:

   ```
   dotnet restore
   ```

2. Create the database from the Code First model (from `src/PlatformSync`):

   ```
   dotnet ef database update
   ```

   (`dotnet tool install --global dotnet-ef` if the `ef` command is missing.)

   Alternatively, the app calls `EnsureCreated()` on startup, which creates the
   tables if the database is empty.

3. Run:

   ```
   dotnet run
   ```

## What it does

1. POSTs the credentials to the login endpoint and keeps the bearer token.
2. Calls `GetPlatformWellActual` with the token.
3. Upserts the result: rows whose Id already exists are updated in place,
   new Ids are inserted.
4. Resilience: the DTOs use nullable properties, so a missing key deserializes
   to null instead of throwing, and unknown keys are ignored. `GetPlatformWellDummy`
   can be called instead of the actual endpoint to demonstrate this: it renames
   `createdAt`/`updatedAt` to `lastUpdate` and adds/removes keys, and the sync
   still completes, keeping the values it already has for the renamed keys.

## Structure

- `Models/` — API DTOs (nullable) and the `Platform` / `Well` entities
- `Data/PlatformDbContext.cs` — EF Core Code First context
- `Services/ApiClient.cs` — login + fetch
- `Services/SyncService.cs` — upsert logic
