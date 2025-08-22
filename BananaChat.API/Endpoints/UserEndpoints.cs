using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using BananaChat.API.DTOs;
using BananaChat.API.Services.Users;
using BananaChat.API.Validators;

namespace BananaChat.API.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        // Get user profile
        group.MapGet("/profile", GetUserProfile)
            .WithName("GetUserProfile")
            .WithSummary("Get current user's profile")
            .WithDescription("Retrieves the profile information for the authenticated user");

        // Update user profile
        group.MapPut("/profile", UpdateUserProfile)
            .WithName("UpdateUserProfile")
            .WithSummary("Update current user's profile")
            .WithDescription("Updates the profile information for the authenticated user");

        // Get users list (with search and pagination)
        group.MapGet("/list", GetUsersList)
            .WithName("GetUsersList")
            .WithSummary("Get users list with search and pagination")
            .WithDescription("Retrieves a paginated list of users with optional search filtering");

        // Get user summary statistics
        group.MapGet("/summary", GetUserSummary)
            .WithName("GetUserSummary")
            .WithSummary("Get user statistics")
            .WithDescription("Retrieves summary statistics about users");

        // Set user online status
        group.MapPut("/online-status", SetUserOnlineStatus)
            .WithName("SetUserOnlineStatus")
            .WithSummary("Set user online status")
            .WithDescription("Sets the online/offline status for the authenticated user");

        // Admin operations (require admin role in future)
        group.MapPost("/admin/operation", AdminUserOperation)
            .WithName("AdminUserOperation")
            .WithSummary("Admin user operation")
            .WithDescription("Performs admin operations on users (delete, deactivate, reactivate)");
    }

    private static async Task<IResult> GetUserProfile(
        [FromServices] IUserService userService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Get user profile
        var result = await userService.GetUserProfileAsync(userId);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> UpdateUserProfile(
        [FromBody] UpdateUserProfileDto request,
        [FromServices] IUserService userService,
        [FromServices] IValidator<UpdateUserProfileDto> validator,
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

        // Update user profile
        var result = await userService.UpdateUserProfileAsync(userId, request);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetUsersList(
        [AsParameters] UserSearchDto search,
        [FromServices] IUserService userService,
        [FromServices] IValidator<UserSearchDto> validator)
    {
        // Validate search parameters
        var validationResult = await validator.ValidateAsync(search);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        // Get users list
        var result = await userService.GetUsersListAsync(search);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> GetUserSummary(
        [FromServices] IUserService userService)
    {
        // Get user summary
        var result = await userService.GetUserSummaryAsync();
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(result.Data);
    }

    private static async Task<IResult> SetUserOnlineStatus(
        [FromBody] SetOnlineStatusRequest request,
        [FromServices] IUserService userService,
        HttpContext context)
    {
        // Get user ID from claims
        var userIdClaim = context.User.FindFirst("UserId")?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Results.Unauthorized();
        }

        // Set online status
        var result = await userService.SetUserOnlineStatusAsync(userId, request.IsOnline);
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { Success = true, Message = result.Message });
    }

    private static async Task<IResult> AdminUserOperation(
        [FromBody] UserOperationDto request,
        [FromServices] IUserService userService,
        [FromServices] IValidator<UserOperationDto> validator)
    {
        // Validate request
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return Results.BadRequest(new { Errors = validationResult.Errors.Select(e => e.ErrorMessage) });
        }

        // Perform admin operation
        var result = request.Operation switch
        {
            "Delete" => await userService.DeleteUserAsync(request.UserId),
            "Deactivate" => await userService.DeactivateUserAsync(request.UserId),
            "Reactivate" => await userService.ReactivateUserAsync(request.UserId),
            _ => new ApiResponse<bool>
            {
                Success = false,
                Message = "Invalid operation",
                Errors = new List<string> { "Invalid operation" }
            }
        };
        
        if (!result.Success)
        {
            return Results.BadRequest(new { Error = result.Message });
        }

        return Results.Ok(new { Success = true, Message = result.Message });
    }
}

// DTO for setting online status
public record SetOnlineStatusRequest(bool IsOnline); 