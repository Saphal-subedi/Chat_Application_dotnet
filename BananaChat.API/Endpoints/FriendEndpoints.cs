using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using BananaChat.API.DTOs;
using BananaChat.API.Services.Friends;
using BananaChat.API.Validators;

namespace BananaChat.API.Endpoints;

public static class FriendEndpoints
{
    public static void MapFriendEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/friends")
            .WithTags("Friends")
            .RequireAuthorization();

        // Send friend request
        group.MapPost("/request", SendFriendRequest)
            .WithName("SendFriendRequest")
            .WithSummary("Send a friend request to another user")
            .WithDescription("Sends a friend request to a user by their email address");

        // Get pending friend requests
        group.MapGet("/requests/pending", GetPendingRequests)
            .WithName("GetPendingRequests")
            .WithSummary("Get all pending friend requests")
            .WithDescription("Retrieves all pending friend requests for the authenticated user");

        // Get friends list
        group.MapGet("/list", GetFriendsList)
            .WithName("GetFriendsList")
            .WithSummary("Get user's friends list")
            .WithDescription("Retrieves the list of friends for the authenticated user");

        // Update friend request (accept/reject)
        group.MapPut("/request", UpdateFriendRequest)
            .WithName("UpdateFriendRequest")
            .WithSummary("Accept or reject a friend request")
            .WithDescription("Updates the status of a friend request to Accepted or Rejected");

        // Get friend summary
        group.MapGet("/summary", GetFriendSummary)
            .WithName("GetFriendSummary")
            .WithSummary("Get friend statistics")
            .WithDescription("Retrieves summary statistics about friends and pending requests");

        // Check if users are friends
        group.MapGet("/check/{friendId:guid}", CheckFriendship)
            .WithName("CheckFriendship")
            .WithSummary("Check if two users are friends")
            .WithDescription("Checks if the authenticated user is friends with the specified user");

        // Remove friend
        group.MapDelete("/remove/{friendId:guid}", RemoveFriend)
            .WithName("RemoveFriend")
            .WithSummary("Remove a friend")
            .WithDescription("Removes a friendship between the authenticated user and specified friend");
    }

    private static async Task<IResult> SendFriendRequest(
        [FromBody] SendFriendRequestDto request,
        [FromServices] IFriendService friendService,
        [FromServices] IValidator<SendFriendRequestDto> validator,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Validate request
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        // Send friend request
        var result = await friendService.SendFriendRequestAsync(userId, request);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetPendingRequests(
        [FromServices] IFriendService friendService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Get pending requests
        var result = await friendService.GetPendingRequestsAsync(userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetFriendsList(
        [FromServices] IFriendService friendService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Get friends list
        var result = await friendService.GetFriendsListAsync(userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> UpdateFriendRequest(
        [FromBody] UpdateFriendRequestDto request,
        [FromServices] IFriendService friendService,
        [FromServices] IValidator<UpdateFriendRequestDto> validator,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Validate request
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        // Update friend request
        var result = await friendService.UpdateFriendRequestAsync(userId, request);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetFriendSummary(
        [FromServices] IFriendService friendService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Get friend summary
        var result = await friendService.GetFriendSummaryAsync(userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> CheckFriendship(
        Guid friendId,
        [FromServices] IFriendService friendService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Check friendship
        var result = await friendService.AreFriendsAsync(userId, friendId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { AreFriends = result.Data });
    }

    private static async Task<IResult> RemoveFriend(
        Guid friendId,
        [FromServices] IFriendService friendService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Remove friend
        var result = await friendService.RemoveFriendAsync(userId, friendId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { Success = true, Message = "Friend removed successfully" });
    }
} 