using FluentValidation;
using BananaChat.API.DTOs;

namespace BananaChat.API.Validators;

public class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileDto>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required")
            .Length(3, 50).WithMessage("Username must be between 3 and 50 characters")
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Username can only contain letters, numbers, and underscores");
    }
}

public class UserSearchValidator : AbstractValidator<UserSearchDto>
{
    public UserSearchValidator()
    {
        RuleFor(x => x.SearchTerm)
            .MaximumLength(50).WithMessage("Search term cannot exceed 50 characters");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100");

        RuleFor(x => x.PageNumber)
            .GreaterThan(0).WithMessage("Page number must be at least 1");
    }
}

public class UserOperationValidator : AbstractValidator<UserOperationDto>
{
    public UserOperationValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required");

        RuleFor(x => x.Operation)
            .NotEmpty().WithMessage("Operation is required")
            .Must(operation => operation == "Delete" || operation == "Deactivate" || operation == "Reactivate")
            .WithMessage("Operation must be either 'Delete', 'Deactivate', or 'Reactivate'");
    }
} 