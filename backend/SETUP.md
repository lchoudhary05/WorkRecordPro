# Backend Setup

## Prerequisites

- .NET 8 SDK
- PostgreSQL 14+

## Database Setup

1. Install PostgreSQL and create a database:

   ```sql
   CREATE DATABASE WorkRecordPro;
   ```

2. Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=WorkRecordPro;Username=your_username;Password=your_password"
     }
   }
   ```

## Running the Application

1. Navigate to the backend directory:

   ```bash
   cd backend
   ```

2. Restore packages:

   ```bash
   dotnet restore
   ```

3. Build the solution:

   ```bash
   dotnet build
   ```

4. Run the API:
   ```bash
   dotnet run --project WorkRecordPro.API
   ```

The API will be available at `https://localhost:5000` (or `http://localhost:5000` for HTTP).

## API Documentation

Once the application is running, you can access the Swagger documentation at:

- `https://localhost:5000/swagger` (HTTPS)
- `http://localhost:5000/swagger` (HTTP)

## Project Structure

- `WorkRecordPro.API/` - Main Web API project
- `WorkRecordPro.Core/` - Business logic and entities
- `WorkRecordPro.Infrastructure/` - Data access layer
- `WorkRecordPro.Shared/` - Shared models and DTOs

## Database Migrations

The application uses Entity Framework Core with Code First approach. The database will be created automatically when you first run the application.

To create a migration manually:

```bash
dotnet ef migrations add InitialCreate --project WorkRecordPro.API
```

To update the database:

```bash
dotnet ef database update --project WorkRecordPro.API
```


