using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Booking.Api.Application.Features.TemplateFeature;

/// <summary>
/// Minimal API Endpoint template - Use this as a pattern for new features.
/// 
/// Rules:
/// - Endpoints must be thin - delegate all logic to handlers
/// - Use Minimal APIs pattern
/// - Map correct HTTP methods (POST for create, GET for read, etc.)
/// - Return appropriate HTTP status codes
/// - Validate authorization at endpoint level
/// </summary>
public static class CreateFeatureEndpoint
{
    /// <summary>
    /// Maps the "Create Feature" endpoint to the route builder.
    /// Call this method in Program.cs or during app initialization.
    /// </summary>
    public static IEndpointRouteBuilder MapCreateFeature(this IEndpointRouteBuilder routes)
    {
        routes.MapPost("/api/features", CreateFeatureHandler)
            .WithName("CreateFeature")
            .WithOpenApi()
            .Produces<CreateFeatureResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        return routes;
    }

    /// <summary>
    /// Handler for HTTP POST /api/features
    /// Delegates to CreateFeatureHandler for business logic.
    /// </summary>
    private static async Task<IResult> CreateFeatureHandler(
        CreateFeatureRequest request,
        CreateFeatureHandler handler)
    {
        if (request == null)
            return Results.BadRequest("Request cannot be null");

        var result = await handler.Handle(request);

        return result.IsSuccess
            ? Results.Ok(result.Value)
            : Results.BadRequest(new { error = result.Error?.Message });
    }
}
