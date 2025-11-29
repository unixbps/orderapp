# DotnetPostgresApp Setup & API Testing Steps

## 1. Project Refactor and Cleanup
- Removed unused `ItemsController` and `Item` model.
- Updated `AppDbContext` to only use `Orders`.
- Deleted old migration files and build artifacts.

## 2. Added Orders Feature
- Created `Order` model with fields: Username, Age, Gender, PaymentType, OrderItem.
- Created `OrdersController` with GET and POST endpoints.

## 3. Upgraded Entity Framework Core Packages
- Upgraded to EF Core 8.0.0 and Npgsql 8.0.0 for .NET 8 compatibility.

## 4. Database Migration
- Created a new migration for the `Orders` table:
  ```powershell
  dotnet ef migrations add InitOrders --project ./DotnetPostgresApp
  ```
- Applied the migration to update the database:
  ```powershell
  dotnet ef database update --project ./DotnetPostgresApp
  ```

## 5. Docker Setup
### Create and Start PostgreSQL Container
To create and start a new PostgreSQL container:
```powershell
docker run --name postgres-db -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=test123 -e POSTGRES_DB=testdb -p 5432:5432 -d postgres:latest
```
To start the container if it already exists:
```powershell
docker start postgres-db
```

### Build and Run .NET Core App Container
Build the Docker image:
```powershell
docker build -t dotnet-postgres-app ./DotnetPostgresApp
```
Remove old containers (if any):
```powershell
docker rm -f dotnet-postg
```
Run the .NET app container:
```powershell
docker run --name dotnet-postg -p 8080:5000 -e ASPNETCORE_URLS="http://+:5000" dotnet-postgres-app
```

## 6. API Testing
- Inserted a new order:
  ```powershell
  curl -X POST http://localhost:8080/api/orders -H "Content-Type: application/json" -d "{\"username\":\"john\",\"age\":30,\"gender\":0,\"paymentType\":1,\"orderItem\":\"Laptop\"}"
  ```
- Retrieved all orders:
  ```powershell
  curl http://localhost:8080/api/orders
  ```

---

You now have a clean, working .NET 8 ecommerce API with PostgreSQL, ready for further development or deployment.