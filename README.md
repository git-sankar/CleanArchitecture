# AgenticAI - Clean Architecture & Vertical Slice Templates

This repository contains scaffolding templates and guidelines for building .NET APIs following **Clean Architecture**, **Vertical Slice Architecture**, and **CQRS** patterns.

## 📋 Overview

- **Runtime:** .NET 10 with ASP.NET Core Minimal APIs
- **Database:** PostgreSQL with Entity Framework Core
- **Validation:** FluentValidation
- **Architecture:** Clean Architecture + Vertical Slice + CQRS
- **API Docs:** OpenAPI/Swagger with Scalar UI

## 📁 Project Structure

```
AgenticAI/
├── templates/
│   └── feature/           # Feature scaffolding templates
│       ├── CreateFeatureRequest.cs
│       ├── CreateFeatureResponse.cs
│       ├── CreateFeatureValidator.cs
│       ├── CreateFeatureHandler.cs
│       └── CreateFeatureEndpoint.cs
├── docs/
│   ├── ARCHITECTURE.md
│   ├── CONTRIBUTING.md
│   └── CQRS_PATTERN.md
├── README.md
├── .gitignore
└── claude.md              # AI assistant guidelines
```

## 🏗️ Architecture Layers

```
WebApi → Infrastructure → Application → Domain
```

- **Domain:** Entities and business rules (no dependencies)
- **Application:** Features (vertical slices) - depends only on Domain
- **Infrastructure:** Persistence & external services - depends on Application & Domain
- **WebApi:** Entry point - composes dependencies

## 🎯 Vertical Slice Pattern

Each feature is self-contained:

```
Application/Features/YourFeature/
├── YourFeatureRequest.cs       # Input DTO (record)
├── YourFeatureResponse.cs      # Output DTO (record)
├── YourFeatureValidator.cs     # FluentValidation
├── YourFeatureHandler.cs       # Business logic + Result<T>
└── YourFeatureEndpoint.cs      # Minimal API mapping
```

## 📝 Quick Start

1. **Copy templates** from `templates/feature/` into your application
2. **Rename classes** and namespaces to match your feature
3. **Add dependencies** to handler constructor
4. **Implement logic** in handler's `Handle()` method
5. **Add validation rules** in validator
6. **Map endpoint** in `Program.cs`

## 🚀 Example: Creating a New Feature

### 1. Request DTO (record)
```csharp
public sealed record CreateBookRequest(string Title, string Author, decimal Price);
```

### 2. Response DTO (record)
```csharp
public sealed record CreateBookResponse(Guid Id, string Title, string Author, decimal Price);
```

### 3. Validator
```csharp
public sealed class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Author).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
```

### 4. Handler (Business Logic)
```csharp
public sealed class CreateBookHandler
{
    private readonly IBookRepository _repo;
    
    public CreateBookHandler(IBookRepository repo) => _repo = repo;
    
    public async Task<Result<CreateBookResponse>> Handle(CreateBookRequest request)
    {
        var book = new Book(request.Title, request.Author, request.Price);
        await _repo.SaveAsync(book);
        return Result.Success(new CreateBookResponse(book.Id, book.Title, book.Author, book.Price));
    }
}
```

### 5. Endpoint (HTTP Mapping)
```csharp
public static class CreateBookEndpoint
{
    public static IEndpointRouteBuilder MapCreateBook(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/books", async (CreateBookRequest req, CreateBookHandler handler) =>
        {
            var result = await handler.Handle(req);
            return result.IsSuccess ? Results.Ok(result.Value) : Results.BadRequest(result.Error);
        });
        return routes;
    }
}
```

### 6. Register in Program.cs
```csharp
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<CreateBookValidator>();

var app = builder.Build();
app.MapCreateBook();
app.Run();
```

## ✅ Architectural Rules

### ✓ DO

- ✅ Use `record` types for DTOs (Request/Response)
- ✅ Inherit `AuditableEntity` for domain entities (CreatedOn, UpdatedOn)
- ✅ Return `Result<T>` from handlers
- ✅ Use FluentValidation for all request validation
- ✅ Use Minimal APIs for endpoints
- ✅ Keep endpoints thin, logic in handlers
- ✅ Use async/await throughout
- ✅ Validate at endpoint level before handler
- ✅ Separate features into vertical slices

### ✗ DON'T

- ❌ Use class types for DTOs (must be `record`)
- ❌ Put business logic in controllers/endpoints
- ❌ Violate layer dependencies
- ❌ Use synchronous database calls
- ❌ Throw exceptions for business errors (use Result<T>)
- ❌ Skip input validation
- ❌ Mix concerns in a single class

## 📦 Dependencies (Typical)

```xml
<ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.0" />
    <PackageReference Include="FluentValidation" Version="11.9.0" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.0.0" />
    <PackageReference Include="Scalar.AspNetCore" Version="1.2.0" />
</ItemGroup>
```

## 🔍 Code Review Checklist

Before merging, ensure:

- [ ] Request/Response are `record` types
- [ ] Validator inherits `AbstractValidator<TRequest>`
- [ ] Handler returns `Result<T>`
- [ ] Endpoint is thin (no business logic)
- [ ] All inputs validated with FluentValidation
- [ ] Database calls are async
- [ ] Features are self-contained in vertical slices
- [ ] No layer boundary violations
- [ ] Entities inherit `AuditableEntity`
- [ ] Tests exist for handlers and validators

## 📚 Documentation

See also:
- [ARCHITECTURE.md](docs/ARCHITECTURE.md) - Detailed architecture explanation
- [CONTRIBUTING.md](docs/CONTRIBUTING.md) - Contribution guidelines
- [CQRS_PATTERN.md](docs/CQRS_PATTERN.md) - CQRS deep dive

## 🤖 AI Assistant Rules

Claude/AI assistants should follow these rules when generating code:

1. Always scaffold using vertical slice pattern
2. Generate complete feature sets (Request, Response, Validator, Handler, Endpoint)
3. Respect layer boundaries
4. Use `record` for DTOs
5. Return `Result<T>` from handlers
6. Never modify protected files (migrations, .csproj, appsettings.Production.json)
7. Propose architectural changes before implementing
8. Ensure all code is unit-testable

## 📝 License

MIT

## 🤝 Contributing

See [CONTRIBUTING.md](docs/CONTRIBUTING.md)
