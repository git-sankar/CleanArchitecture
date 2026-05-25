using FluentValidation;

namespace Booking.Api.Application.Features.TemplateFeature;

/// <summary>
/// Validator for CreateFeatureRequest - Use this as a pattern for new features.
/// All request DTOs must be validated using FluentValidation.
/// Place validators inside the feature folder.
/// </summary>
public sealed class CreateFeatureValidator : AbstractValidator<CreateFeatureRequest>
{
    public CreateFeatureValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
                .WithMessage("Name is required")
            .MaximumLength(200)
                .WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
                .WithMessage("Amount must be greater than zero");
    }
}
