using System.Threading.Tasks;

namespace Booking.Api.Application.Features.TemplateFeature;

/// <summary>
/// Handler template - Use this as a pattern for new features.
/// 
/// Rules:
/// - Implement IHandler<TRequest, TResponse>
/// - Return Result<T> for success/failure
/// - Keep all business logic inside the handler
/// - Handlers must be unit-testable
/// - Inject dependencies via constructor
/// </summary>
public sealed class CreateFeatureHandler
{
    // Inject repositories, services, and context via constructor
    public CreateFeatureHandler()
    {
        // Example: _repository = repository;
    }

    /// <summary>
    /// Handles the create feature request.
    /// All business logic goes here - keep it testable and focused.
    /// </summary>
    public async Task<Result<CreateFeatureResponse>> Handle(CreateFeatureRequest request)
    {
        try
        {
            // Validate request (validator runs before handler is called)
            // var validator = new CreateFeatureValidator();
            // var validationResult = await validator.ValidateAsync(request);
            // if (!validationResult.IsValid)
            //     return Result.Failure<CreateFeatureResponse>(/* error */);

            // Business logic example:
            var id = Guid.NewGuid();
            var response = new CreateFeatureResponse(id, request.Name, request.Amount);

            // Save to database, publish events, etc.
            // await _repository.SaveAsync(response);
            // await _publisher.PublishAsync(new FeatureCreatedEvent(id));

            return Result.Success(response);
        }
        catch (Exception ex)
        {
            return Result.Failure<CreateFeatureResponse>(new Error(ex.Message));
        }
    }
}

/// <summary>
/// Placeholder for Result<T> pattern. Replace with your actual Result implementation.
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public Error? Error { get; set; }
}

public class Result
{
    public static Result<T> Success<T>(T value) => new() { IsSuccess = true, Value = value };
    public static Result<T> Failure<T>(Error error) => new() { IsSuccess = false, Error = error };
}

public class Error
{
    public Error(string message) => Message = message;
    public string Message { get; set; }
}
