using FluentValidation;
using FlowForge.Auth.Application.DTOs;

namespace FlowForge.Auth.Application.Validators;

/// <summary>
/// Validator for CreateUserRequest ensuring data integrity and business rules
/// </summary>
public class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator()
    {
        // Name validation
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .Length(2, 100)
            .WithMessage("Name must be between 2 and 100 characters")
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("Name cannot contain only whitespace");

        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("Email is required")
            .EmailAddress()
            .WithMessage("Email must be a valid email address")
            .MaximumLength(255)
            .WithMessage("Email cannot exceed 255 characters");

        // Role validation
        RuleFor(x => x.Role)
            .IsInEnum()
            .WithMessage("Role must be a valid user role (User, Manager, or Admin)");
    }
}