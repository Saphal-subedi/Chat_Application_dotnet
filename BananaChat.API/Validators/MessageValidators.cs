using FluentValidation;
using BananaChat.API.DTOs;

namespace BananaChat.API.Validators;

public class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.ReceiverId)
            .NotEmpty()
            .WithMessage("Receiver ID is required");

        RuleFor(x => x.Message)
            .NotEmpty()
            .WithMessage("Message content is required")
            .MaximumLength(1000)
            .WithMessage("Message cannot exceed 1000 characters")
            .MinimumLength(1)
            .WithMessage("Message cannot be empty");
    }
}

public class MessageHistoryRequestValidator : AbstractValidator<MessageHistoryRequest>
{
    public MessageHistoryRequestValidator()
    {
        RuleFor(x => x.FriendId)
            .NotEmpty()
            .WithMessage("Friend ID is required");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page number must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100");
    }
} 