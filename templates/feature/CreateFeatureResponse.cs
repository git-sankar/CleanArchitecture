namespace Booking.Api.Application.Features.TemplateFeature;

/// <summary>
/// Response DTO for feature template - Use this as a pattern for new features.
/// Must be a C# record type per project conventions.
/// </summary>
public sealed record CreateFeatureResponse(
    Guid Id, 
    string Name, 
    decimal Amount);
