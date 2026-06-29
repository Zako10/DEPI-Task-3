# BookStore Data Layer

.NET 10 console application for the BookStore data layer task. It uses Entity Framework Core with SQL Server, Code First migrations, seeded data, efficient read queries, and CRUD examples.

## Requirements

- .NET 10 SDK
- SQL Server or LocalDB

By default the app uses:

```text
Server=(localdb)\MSSQLLocalDB;Database=BookStoreDataLayer;Trusted_Connection=True;TrustServerCertificate=True
```

To use another SQL Server database, set `BOOKSTORE_CONNECTION_STRING`.

## Run Migrations

```powershell
dotnet restore
dotnet ef database update
```

## Run the Application

```powershell
dotnet run
```

The app calls `Database.MigrateAsync()` on startup, seeds sample data through the migration, then prints the required query results.

## Implemented Task Coverage

- SQL Server access through EF Core.
- Code First schema with migration files.
- Database constraints for required fields, unique emails/category names, non-negative prices, non-negative stock, positive purchase quantities, and non-negative historical purchase prices.
- Category deletion uses `SetNull` so existing books are not broken.
- Purchase items store `UnitPrice`, preserving old purchase prices after book prices change.
- Eager loading/projections avoid N+1 query patterns.
- Read-only queries use `AsNoTracking()`.
- LINQ queries cover books with category/author, top sellers, customer purchase counts, categories with more than 5 books, books above average price, customers with no purchases, monthly revenue, case-insensitive title search, and pagination.
- CRUD commands add a book, update its price, and delete it.
