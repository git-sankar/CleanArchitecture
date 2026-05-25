# Clean Architecture & Vertical Slice Guide

## Clean Architecture Layers

The application is organized into **4 layers**, each with specific responsibilities:

```
┌─────────────────────────────────────┐
│           WebApi Layer              │
│    (Controllers, Endpoints, DI)     │
└──────────────────┬──────────────────┘
                   │ depends on
┌──────────────────▼──────────────────┐
│        Infrastructure Layer         │
│  (Persistence, External Services)   │
└──────────────────┬──────────────────┘
                   │ depends on
┌──────────────────▼──────────────────┐
│        Application Layer            │
│       (Features, Handlers, CQRS)    │
└──────────────────┬──────────────────┘
                   │ depends on
┌──────────────────▼──────────────────┐
│          Domain Layer               │
│    (Entities, Business Rules)       │
└─────────────────────────────────────┘
```

## Layer Responsibilities

### Domain Layer (Core)

**Purpose:** Contains business entities and rules. NO dependencies on other layers.

```
Domain/
├── Entities/
│   ├── User.cs
│   ├── Order.cs
│   └── Invoice.cs
├── ValueObjects/
│   ├── Email.cs
│   ├── Price.cs
│   └── Address.cs
└── Interfaces/
    └── Repositories/
        ├── IUserRepository.cs
        └── IOrderRepository.cs
```

**Rules:**
- ✅ Contains business logic and validation
- ✅ Contains entities and value objects
- ✅ Defines repository interfaces (contracts)
- ❌ No references to other layers
- ❌ No database/ORM code
- ❌ No HTTP/API code

**Example:**

```csharp
// Domain/Entities/User.cs
public sealed class User : AuditableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    
    // Business rule: validate email format
    public bool IsValidEmail() => Email.Contains("@");
    
    // Business rule: cannot have empty name
    public void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");
        Name = name;
    }
}

// Domain/Interfaces/Repositories/IUserRepository.cs
public interface IUserRepository
{
    Task SaveAsync(User user);
    Task<User?> GetByIdAsync(Guid id);
    Task<IEnumerable<User>> GetAllAsync();
}
```

### Application Layer (Features/CQRS)

**Purpose:** Contains all application features (use cases). Depends ONLY on Domain.

```
Application/
├── Features/
│   ├── Users/
│   │   ├── CreateUser/
│   │   │   ├── CreateUserRequest.cs
│   │   │   ├── CreateUserResponse.cs
│   │   │   ├── CreateUserValidator.cs
│   │   │   ├── CreateUserHandler.cs
│   │   │   └── CreateUserEndpoint.cs
│   │   ├── GetUserById/
│   │   │   ├── GetUserByIdQuery.cs
│   │   │   ├── GetUserByIdResponse.cs
│   │   │   ├── GetUserByIdHandler.cs
│   │   │   └── GetUserByIdEndpoint.cs
│   │   └── DeleteUser/
│   │       ├── DeleteUserCommand.cs
│   │       ├── DeleteUserValidator.cs
│   │       ├── DeleteUserHandler.cs
│   │       └── DeleteUserEndpoint.cs
│   └── Orders/
│       └── ... similar structure
├── Common/
│   ├── Behaviours/
│   │   ├── ValidationBehavior.cs
│   │   └── LoggingBehavior.cs
│   └── DTOs/
│       └── Common.cs
```

**Rules:**
- ✅ Contains vertical slice features
- ✅ Depends on Domain interfaces
- ✅ Returns `Result<T>` from handlers
- ✅ Uses FluentValidation
- ❌ No references to Infrastructure specifics
- ❌ No HTTP/controller code (minimal API only)
- ❌ No database code (uses interfaces)

**Example:**

```csharp
// Application/Features/Users/CreateUser/CreateUserRequest.cs
public sealed record CreateUserRequest(string Name, string Email);

// Application/Features/Users/CreateUser/CreateUserResponse.cs
public sealed record CreateUserResponse(Guid Id, string Name, string Email);

// Application/Features/Users/CreateUser/CreateUserValidator.cs
public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

// Application/Features/Users/CreateUser/CreateUserHandler.cs
public sealed class CreateUserHandler
{
    private readonly IUserRepository _repository;
    
    public CreateUserHandler(IUserRepository repository) => _repository = repository;
    
    public async Task<Result<CreateUserResponse>> Handle(CreateUserRequest request)
    {
        var user = new User { Name = request.Name, Email = request.Email };
        await _repository.SaveAsync(user);
        return Result.Success(new CreateUserResponse(user.Id, user.Name, user.Email));
    }
}

// Application/Features/Users/CreateUser/CreateUserEndpoint.cs
public static class CreateUserEndpoint
{
    public static IEndpointRouteBuilder MapCreateUser(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/users", async (CreateUserRequest req, CreateUserHandler handler) =>
        {
            var result = await handler.Handle(req);
            return result.IsSuccess ? Results.Created($"/api/users/{result.Value?.Id}", result.Value)
                                    : Results.BadRequest(result.Error);
        });
        return routes;
    }
}
```

### Infrastructure Layer (Implementation)

**Purpose:** Implements abstract interfaces from Domain and Application. Handles persistence and external services.

```
Infrastructure/
├── Persistence/
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   └── OrderRepository.cs
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── Migrations/
│   └── Configurations/
│       ├── UserConfiguration.cs
│       └── OrderConfiguration.cs
├── External/
│   ├── PaymentGateway.cs
│   ├── EmailService.cs
│   └── StorageService.cs
├── Interceptors/
│   └── AuditInterceptor.cs
└── DependencyInjection.cs
```

**Rules:**
- ✅ Implements repository interfaces from Domain
- ✅ Contains EF Core DbContext
- ✅ Implements external service integrations
- ✅ Handles database migrations
- ❌ No business logic (use Domain/Application)
- ❌ Application should not reference concrete implementations

**Example:**

```csharp
// Infrastructure/Persistence/Repositories/UserRepository.cs
public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    
    public UserRepository(ApplicationDbContext context) => _context = context;
    
    public async Task SaveAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
    }
    
    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users.ToListAsync();
    }
}

// Infrastructure/Persistence/Data/ApplicationDbContext.cs
public sealed class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
}

// Infrastructure/DependencyInjection.cs
public static class ServiceCollection Extensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));
        return services;
    }
}
```

### WebApi Layer (Composition Root)

**Purpose:** Application entry point. Composes dependencies and configures middleware.

```
WebApi/
├── Program.cs              # Startup and DI configuration
├── appsettings.json        # Configuration
├── Health/
│   └── HealthChecks.cs
└── Middleware/
    └── ErrorHandlingMiddleware.cs
```

**Rules:**
- ✅ Composes dependencies from other layers
- ✅ Configures middleware
- ✅ Maps endpoints
- ✅ Handles global error handling
- ❌ No business logic
- ❌ No repository implementation

**Example:**

```csharp
// Program.cs
var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services
    .AddApplication()  // Application services
    .AddInfrastructure(builder.Configuration); // Infrastructure services

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

// Use middleware
app.UseErrorHandling();
app.UseAuthentication();
app.UseAuthorization();

// Map endpoints
app.MapUsers();
app.MapOrders();
app.MapHealthChecks("/health");
app.MapOpenApi();

app.Run();

// Extension
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateUserHandler>();
        services.AddScoped<GetUserByIdHandler>();
        return services;
    }
}
```

## Dependency Rule

**The Golden Rule:** Inner layers should NEVER depend on outer layers.

```
ALLOWED:           FORBIDDEN:
Domain   ✓         Domain ✗ ← Application
   ↑                  ↑
Application ✓      Application ✗ ← Infrastructure
   ↑                  ↑
Infrastructure ✓   Infrastructure ✗ ← WebApi
   ↑                  ↑
WebApi ✓           WebApi
```

## Vertical Slice Architecture

Each feature (vertical slice) owns its complete stack:

```
CreateUser Feature (Vertical Slice):

  WebApi Layer
  └── CreateUserEndpoint.cs         ← HTTP mapping

  Application Layer
  ├── CreateUserRequest.cs          ← DTO
  ├── CreateUserResponse.cs         ← DTO
  ├── CreateUserValidator.cs        ← Validation
  └── CreateUserHandler.cs          ← Business Logic

  Infrastructure Layer
  └── UserRepository.cs             ← Persistence

  Domain Layer
  ├── User.cs                       ← Entity
  └── IUserRepository.cs            ← Interface
```

## Example: Complete Feature Implementation

### 1. Domain
```csharp
// Domain/Entities/User.cs
public sealed class User : AuditableEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

// Domain/Interfaces/IUserRepository.cs
public interface IUserRepository
{
    Task SaveAsync(User user);
    Task<User?> GetByIdAsync(Guid id);
}
```

### 2. Application
```csharp
// Application/Features/Users/CreateUser/CreateUserRequest.cs
public sealed record CreateUserRequest(string Name, string Email);

// Application/Features/Users/CreateUser/CreateUserResponse.cs
public sealed record CreateUserResponse(Guid Id, string Name, string Email);

// Application/Features/Users/CreateUser/CreateUserValidator.cs
public sealed class CreateUserValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

// Application/Features/Users/CreateUser/CreateUserHandler.cs
public sealed class CreateUserHandler
{
    private readonly IUserRepository _repo;
    public CreateUserHandler(IUserRepository repo) => _repo = repo;
    
    public async Task<Result<CreateUserResponse>> Handle(CreateUserRequest request)
    {
        var user = new User { Name = request.Name, Email = request.Email };
        await _repo.SaveAsync(user);
        return Result.Success(new CreateUserResponse(user.Id, user.Name, user.Email));
    }
}

// Application/Features/Users/CreateUser/CreateUserEndpoint.cs
public static class CreateUserEndpoint
{
    public static IEndpointRouteBuilder MapCreateUser(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/users", async (CreateUserRequest req, CreateUserHandler handler) =>
        {
            var result = await handler.Handle(req);
            return result.IsSuccess ? Results.Created($"/api/users/{result.Value?.Id}", result.Value)
                                    : Results.BadRequest(result.Error);
        });
        return routes;
    }
}
```

### 3. Infrastructure
```csharp
// Infrastructure/Persistence/Repositories/UserRepository.cs
public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    public UserRepository(ApplicationDbContext context) => _context = context;
    
    public async Task SaveAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
    
    public async Task<User?> GetByIdAsync(Guid id) =>
        await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
}
```

### 4. WebApi
```csharp
// Program.cs
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<CreateUserHandler>();

var app = builder.Build();
app.MapCreateUser();
app.Run();
```

## Benefits

✅ **Maintainability** - Clear separation, easy to locate code  
✅ **Scalability** - Add features without affecting others  
✅ **Testability** - Each layer can be tested independently  
✅ **Flexibility** - Swap implementations (UI, database)  
✅ **Reusability** - Domain logic reused across features  
