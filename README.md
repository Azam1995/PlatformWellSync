# PlatformWellSync

A .NET 10 console app that logs in to the AEM test API, gets platform and well data, and syncs it into a SQL Server LocalDB database using Entity Framework Core (Code First).

## Tech
- .NET 10 console app
- Entity Framework Core 10 (Code First, migrations)
- SQL Server LocalDB

## How to run
1. Install the .NET 10 SDK and SQL Server LocalDB.
2. Create the database:
   ```
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```
3. Sync from the actual endpoint:
   ```
   dotnet run
   ```
4. Sync from the dummy endpoint (missing/new keys test):
   ```
   dotnet run -- dummy
   ```

## How it works
1. `ApiClient` logs in and sets the bearer token on the `HttpClient`.
2. `ApiClient` calls `GetPlatformWellActual` (or `GetPlatformWellDummy`).
3. `SyncService` looks up each platform and well by `Id`. It updates the row if it exists and inserts it if it doesn't.
4. Ids come from the API (`DatabaseGeneratedOption.None`), so update by id works.

## Handling different data sets
- All DTO and entity fields are nullable, so missing keys become `null` and don't crash the app.
- When a key is missing, the existing database value is kept (`dto.Value ?? entity.Value`).
- New keys (for example `lastUpdate` in the dummy data) are ignored.

## SQL (Part 2)
`Sql/LastUpdatedWellPerPlatform.sql` returns the last updated well for each platform.

## Time spent
About 4 hours.

Why it took this time:
- I needed to read the requirements and test the API first, to understand the data and the difference between the Actual and Dummy endpoints.
- Most of the time went into the sync logic and testing it, to make sure update/insert by id works and missing or new keys don't break the app.