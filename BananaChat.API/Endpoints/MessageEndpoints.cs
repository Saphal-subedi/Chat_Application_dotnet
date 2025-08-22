using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using BananaChat.API.DTOs;
using BananaChat.API.Services.Messages;
using BananaChat.API.Validators;

namespace BananaChat.API.Endpoints;

public static class MessageEndpoints
{
    public static void MapMessageEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/messages")
            .WithTags("Messages")
            .RequireAuthorization();

        // Get message history with a friend
        group.MapGet("/history/{friendId:guid}", GetMessageHistory)
            .WithName("GetMessageHistory")
            .WithSummary("Get message history with a friend")
            .WithDescription("Retrieves paginated message history between the authenticated user and specified friend");

        // Get unread messages
        group.MapGet("/unread", GetUnreadMessages)
            .WithName("GetUnreadMessages")
            .WithSummary("Get unread messages")
            .WithDescription("Retrieves all unread messages for the authenticated user");

        // Mark message as read
        group.MapPut("/{messageId:guid}/read", MarkMessageAsRead)
            .WithName("MarkMessageAsRead")
            .WithSummary("Mark message as read")
            .WithDescription("Marks a specific message as read by the authenticated user");

        // Delete message
        group.MapDelete("/{messageId:guid}", DeleteMessage)
            .WithName("DeleteMessage")
            .WithSummary("Delete message")
            .WithDescription("Deletes a message (only if the authenticated user is the sender)");
    }

    private static async Task<IResult> GetMessageHistory(
        Guid friendId,
        [AsParameters] MessageHistoryRequest request,
        [FromServices] IMessageService messageService,
        [FromServices] IValidator<MessageHistoryRequest> validator,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Create a new request with the friend ID from route and pagination from query
        var updatedRequest = new MessageHistoryRequest
        {
            FriendId = friendId,
            Page = request.Page,
            PageSize = request.PageSize
        };

        // Validate request
        var validationResult = await validator.ValidateAsync(updatedRequest);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        // Get message history
        var result = await messageService.GetMessageHistoryAsync(userId, friendId, updatedRequest.Page, updatedRequest.PageSize);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetUnreadMessages(
        [FromServices] IMessageService messageService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Get unread messages
        var result = await messageService.GetUnreadMessagesAsync(userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> MarkMessageAsRead(
        Guid messageId,
        [FromServices] IMessageService messageService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Mark message as read
        var result = await messageService.MarkMessageAsReadAsync(messageId, userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { Success = true, Message = "Message marked as read" });
    }

    private static async Task<IResult> DeleteMessage(
        Guid messageId,
        [FromServices] IMessageService messageService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Delete message
        var result = await messageService.DeleteMessageAsync(messageId, userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { Success = true, Message = "Message deleted successfully" });
    }
} 