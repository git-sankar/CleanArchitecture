namespace Booking.Api.Application.Features.TemplateFeature;

/// <summary>
/// Request DTO for feature template - Use this as a pattern for new features.
/// Must be a C# record type per project conventions.
/// </summary>
public sealed record CreateFeatureRequest(
    string Name, 
    decimal Amount);
