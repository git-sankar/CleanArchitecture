# CQRS Pattern Guide

## Overview

CQRS stands for **Command Query Responsibility Segregation**. It separates read and write operations into different handlers.

## Commands vs Queries

### Commands (Modify State)

Commands create, update, or delete data:

- `CreateUser` - Create a new user
- `UpdateUserEmail` - Update user email
- `DeleteUser` - Delete user
- `PlaceOrder` - Place an order
- `ApproveInvoice` - Approve invoice

**Command Handler Pattern:**

```csharp
public sealed record CreateUserCommand(string Name, string Email);

public sealed class CreateUserCommandHandler
{
    private readonly IUserRepository _repo;
    
    public CreateUserCommandHandler(IUserRepository repo) => _repo = repo;
    
    public async Task<Result<CreateUserResponse>> Handle(CreateUserCommand command)
    {
        var user = new User(command.Name, command.Email);
        await _repo.SaveAsync(user);
        return Result.Success(new CreateUserResponse(user.Id, user.Name));
    }
}
```

### Queries (Read State)

Queries retrieve data without modifications:

- `GetAllUsers` - Get all users
- `GetUserById` - Get single user
- `GetUsersByRole` - Get users by role
- `GetOrderHistory` - Get user orders
- `GetInvoiceByDate` - Get invoices in date range

**Query Handler Pattern:**

```csharp
public sealed record GetUserByIdQuery(Guid UserId);

public sealed class GetUserByIdQueryHandler
{
    private readonly IUserRepository _repo;
    
    public GetUserByIdQueryHandler(IUserRepository repo) => _repo = repo;
    
    public async Task<Result<GetUserByIdResponse>> Handle(GetUserByIdQuery query)
    {
        var user = await _repo.GetByIdAsync(query.UserId);
        
        if (user == null)
            return Result.Failure<GetUserByIdResponse>(new Error("User not found"));
        
        return Result.Success(new GetUserByIdResponse(user.Id, user.Name, user.Email));
    }
}
```

## Benefits

### 1. Separation of Concerns
Commands handle writes, queries handle reads - cleaner responsibility.

### 2. Scalability
Scale read and write operations independently:
- Add read replicas for queries
- Optimize write database for consistency

### 3. Performance
- Use different data models for reads and writes
- Implement caching for frequent queries
- Materialize views for complex queries

### 4. Testability
Test commands and queries independently:

```csharp
[TestClass]
public class CreateUserCommandHandlerTests
{
    [TestMethod]
    public async Task Handle_CreatesUser_ReturnsSuccess()
    {
        var mockRepo = new Mock<IUserRepository>();
        var handler = new CreateUserCommandHandler(mockRepo.Object);
        var command = new CreateUserCommand("John", "john@example.com");
        
        var result = await handler.Handle(command);
        
        Assert.IsTrue(result.IsSuccess);
        mockRepo.Verify(r => r.SaveAsync(It.IsAny<User>()), Times.Once);
    }
}

[TestClass]
public class GetUserByIdQueryHandlerTests
{
    [TestMethod]
    public async Task Handle_WithValidId_ReturnsUser()
    {
        var user = new User { Id = Guid.NewGuid(), Name = "John", Email = "john@example.com" };
        var mockRepo = new Mock<IUserRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(user.Id)).ReturnsAsync(user);
        
        var handler = new GetUserByIdQueryHandler(mockRepo.Object);
        var query = new GetUserByIdQuery(user.Id);
        
        var result = await handler.Handle(query);
        
        Assert.IsTrue(result.IsSuccess);
        Assert.AreEqual(user.Name, result.Value?.Name);
    }
}
```

## Endpoint Examples

### Command Endpoint (POST)
```csharp
routes.MapPost("/api/users", async (CreateUserRequest req, CreateUserCommandHandler handler) =>
{
    var command = new CreateUserCommand(req.Name, req.Email);
    var result = await handler.Handle(command);
    return result.IsSuccess ? Results.Created($"/api/users/{result.Value?.Id}", result.Value) 
                            : Results.BadRequest(result.Error);
});
```

### Query Endpoint (GET)
```csharp
routes.MapGet("/api/users/{id:guid}", async (Guid id, GetUserByIdQueryHandler handler) =>
{
    var query = new GetUserByIdQuery(id);
    var result = await handler.Handle(query);
    return result.IsSuccess ? Results.Ok(result.Value) 
                            : Results.NotFound();
});
```

## Request/Response Patterns

### Command Request (Record)
```csharp
public sealed record CreateUserRequest(string Name, string Email);
```

### Command Response (Record)
```csharp
public sealed record CreateUserResponse(Guid Id, string Name);
```

### Query Request (Record)
```csharp
public sealed record GetUserByIdQuery(Guid UserId);
```

### Query Response (Record)
```csharp
public sealed record GetUserByIdResponse(Guid Id, string Name, string Email);
```

## Result<T> Pattern

All handlers return `Result<T>`:

```csharp
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public Error? Error { get; set; }
}

public static class Result
{
    public static Result<T> Success<T>(T value) => 
        new() { IsSuccess = true, Value = value };
    
    public static Result<T> Failure<T>(Error error) => 
        new() { IsSuccess = false, Error = error };
}

public class Error
{
    public Error(string message) => Message = message;
    public string Message { get; set; }
}
```

## Advanced Patterns

### Pagination in Queries

```csharp
public sealed record GetUsersQuery(int PageNumber = 1, int PageSize = 10);

public sealed class GetUsersQueryHandler
{
    private readonly IUserRepository _repo;
    
    public GetUsersQueryHandler(IUserRepository repo) => _repo = repo;
    
    public async Task<Result<GetUsersResponse>> Handle(GetUsersQuery query)
    {
        var users = await _repo.GetPageAsync(query.PageNumber, query.PageSize);
        return Result.Success(new GetUsersResponse(users));
    }
}

public sealed record GetUsersResponse(IEnumerable<UserDto> Users);
```

### Filtering in Queries

```csharp
public sealed record SearchUsersQuery(string? Name, string? Email, int PageNumber = 1);

public sealed class SearchUsersQueryHandler
{
    private readonly IUserRepository _repo;
    
    public async Task<Result<SearchUsersResponse>> Handle(SearchUsersQuery query)
    {
        var users = await _repo.SearchAsync(query.Name, query.Email, query.PageNumber);
        return Result.Success(new SearchUsersResponse(users));
    }
}
```

### Cascading Commands

```csharp
public sealed class CreateOrderCommandHandler
{
    private readonly IOrderRepository _orderRepo;
    private readonly INotificationService _notification;
    
    public async Task<Result<CreateOrderResponse>> Handle(CreateOrderCommand command)
    {
        var order = new Order(command.Items);
        await _orderRepo.SaveAsync(order);
        
        // Trigger notification after order is saved
        await _notification.SendOrderConfirmationAsync(order);
        
        return Result.Success(new CreateOrderResponse(order.Id));
    }
}
```

## Conclusion

CQRS separates concerns, improves performance, and increases testability. Follow these patterns when building features:

1. Identify if operation is a **Command** (write) or **Query** (read)
2. Create appropriate Request/Response records
3. Implement handler returning `Result<T>`
4. Add validation with FluentValidation
5. Map endpoint correctly (POST for commands, GET for queries)
6. Test handler logic independently
