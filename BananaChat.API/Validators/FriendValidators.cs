using FluentValidation;
using BananaChat.API.DTOs;

namespace BananaChat.API.Validators;

public class SendFriendRequestValidator : AbstractValidator<SendFriendRequestDto>
{
    public SendFriendRequestValidator()
    {
        RuleFor(x => x.ReceiverEmail)
            .NotEmpty().WithMessage("Receiver email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(100).WithMessage("Email cannot exceed 100 characters");
    }
}

public class UpdateFriendRequestValidator : AbstractValidator<UpdateFriendRequestDto>
{
    public UpdateFriendRequestValidator()
    {
        RuleFor(x => x.RequestId)
            .NotEmpty().WithMessage("Request ID is required");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(status => status == "Accepted" || status == "Rejected")
            .WithMessage("Status must be either 'Accepted' or 'Rejected'");
    }
} 