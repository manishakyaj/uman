# Clean Arch dotnet API (Food)

A minimal Clean-Architecture-like .NET Web API for food products, using PostgreSQL (FoodDb) and EF Core.

## What I created
- Project: `src/CleanArch.FoodApi`
- Entity: `Product` mapped to `public.product` (columns: id, name, description, price, original_price, image, category_id, brand, rating, stock, created_at)
- `FoodDbContext` using Npgsql
- Repository + Service + Controller layers with CRUD endpoints

## Run locally
1. Ensure Postgres is running and a database `FoodDb` exists, or change the connection in `appsettings.json`.
2. From `src/CleanArch.FoodApi` run:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 7.0.0 # if you don't have dotnet-ef
dotnet run
```

## Notes
- Update the connection string in `appsettings.json` with real credentials.
- Use the provided SQL query to inspect the `product` table:
- dotnet build and dotnet run the Seeder project to create and seed the fooddb

```
SELECT id, name, description, price, original_price, image, category_id, brand, rating, stock, created_at
  FROM public.product;
```
