# TaskCollab API (.NET 8)

## Run
1. Install .NET 8 SDK.
2. In this folder:
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet restore
   dotnet ef migrations add Init
   dotnet ef database update
   dotnet run --urls http://localhost:5000
   ```
3. Open Swagger at http://localhost:5000/swagger to test.

## Seed User
- Email: `admin@example.com`
- Password: `Admin@123`
