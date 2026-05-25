# .NET Project Configuration

## Framework & Runtime

- **Runtime:** .NET 10
- **Language:** C# 13
- **API Type:** ASP.NET Core Minimal APIs

## Core Dependencies

```xml
<ItemGroup>
    <!-- Framework -->
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.0" />
    
    <!-- Validation -->
    <PackageReference Include="FluentValidation" Version="11.9.2" />
    
    <!-- Database -->
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.0">
        <PrivateAssets>all</PrivateAssets>
        <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.2" />
    
    <!-- API Documentation -->
    <PackageReference Include="Scalar.AspNetCore" Version="1.2.0" />
</ItemGroup>
```

## PostgreSQL Connection

Connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=YourDbName;Username=postgres;Password=your_password"
  }
}
```

## Entity Framework Migrations

### Create Migration
```bash
dotnet ef migrations add MigrationName -p src/Infrastructure -s src/WebApi
```

### Apply Migration
```bash
dotnet ef database update -p src/Infrastructure -s src/WebApi
```

### Remove Last Migration
```bash
dotnet ef migrations remove -p src/Infrastructure -s src/WebApi
```

## Testing Libraries (Recommended)

```xml
<ItemGroup>
    <PackageReference Include="xunit" Version="2.7.0" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.9.1" />
    <PackageReference Include="Moq" Version="4.20.70" />
</ItemGroup>
```

## Running the Application

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run --project src/WebApi
```

### Run with Watch
```bash
dotnet watch run --project src/WebApi
```

### Test
```bash
dotnet test
```

## Project Structure

```
YourApi/
├── src/
│   ├── Domain/                  # Core business entities
│   │   ├── Entities/
│   │   ├── ValueObjects/
│   │   └── Interfaces/
│   ├── Application/             # Features & Use Cases
│   │   ├── Features/
│   │   │   ├── Users/
│   │   │   ├── Orders/
│   │   │   └── ...
│   │   └── Common/
│   ├── Infrastructure/          # Persistence & External Services
│   │   ├── Persistence/
│   │   ├── External/
│   │   └── DependencyInjection.cs
│   └── WebApi/                  # API Entry Point
│       ├── Program.cs
│       ├── appsettings.json
│       └── Middleware/
├── tests/
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   └── Infrastructure.Tests/
└── YourApi.sln
```
