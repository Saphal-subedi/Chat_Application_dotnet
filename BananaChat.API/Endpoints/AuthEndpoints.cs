using Microsoft.AspNetCore.Http.HttpResults;
using FluentValidation;
using BananaChat.API.DTOs;
using BananaChat.API.Services.Authentication.Auth;
using Microsoft.AspNetCore.Mvc;

namespace BananaChat.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication")
            .WithOpenApi();

        group.MapPost("/register", RegisterAsync)
            .WithName("Register")
            .WithSummary("Register a new user")
            .WithDescription("Creates a new user account with username, email, and password");

        group.MapPost("/login", LoginAsync)
            .WithName("Login")
            .WithSummary("Login user")
            .WithDescription("Authenticates user and generates OTP for verification");

        group.MapPost("/verify-otp", VerifyOtpAsync)
            .WithName("VerifyOtp")
            .WithSummary("Verify OTP")
            .WithDescription("Verifies the OTP sent to user's email and completes login");

        group.MapPost("/forgot-password", ForgotPasswordAsync)
            .WithName("ForgotPassword")
            .WithSummary("Initiate password reset")
            .WithDescription("Sends a password reset OTP to the user's email address");

        group.MapPost("/reset-password", ResetPasswordAsync)
            .WithName("ResetPassword")
            .WithSummary("Reset password with OTP")
            .WithDescription("Resets the user's password using the OTP sent to their email");
    }

    private static async Task<Results<Ok<ApiResponse<RegisterResponse>>, BadRequest<ApiResponse<RegisterResponse>>>> 
        RegisterAsync(
            [FromBody] RegisterRequest request,
            IAuthService authService,
            IValidator<RegisterRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.BadRequest(new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await authService.RegisterAsync(request);
        return result.Success 
            ? TypedResults.Ok(result) 
            : TypedResults.BadRequest(result);
    }

    private static async Task<Results<Ok<ApiResponse<LoginResponse>>, BadRequest<ApiResponse<LoginResponse>>>> 
        LoginAsync(
            [FromBody] LoginRequest request,
            IAuthService authService,
            IValidator<LoginRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.BadRequest(new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await authService.LoginAsync(request);
        return result.Success 
            ? TypedResults.Ok(result) 
            : TypedResults.BadRequest(result);
    }

    private static async Task<Results<Ok<ApiResponse<VerifyOtpResponse>>, BadRequest<ApiResponse<VerifyOtpResponse>>>> 
        VerifyOtpAsync(
            [FromBody] VerifyOtpRequest request,
            IAuthService authService,
            IValidator<VerifyOtpRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.BadRequest(new ApiResponse<VerifyOtpResponse>
            {
                Success = false,
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await authService.VerifyOtpAsync(request);
        return result.Success 
            ? TypedResults.Ok(result) 
            : TypedResults.BadRequest(result);
    }

    private static async Task<Results<Ok<ApiResponse<bool>>, BadRequest<ApiResponse<bool>>>> 
        ForgotPasswordAsync(
            [FromBody] ForgotPasswordRequest request,
            IAuthService authService,
            IValidator<ForgotPasswordRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.BadRequest(new ApiResponse<bool>
            {
                Success = false,
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await authService.InitiatePasswordResetAsync(request);
        return result.Success 
            ? TypedResults.Ok(result) 
            : TypedResults.BadRequest(result);
    }

    private static async Task<Results<Ok<ApiResponse<bool>>, BadRequest<ApiResponse<bool>>>> 
        ResetPasswordAsync(
            [FromBody] ResetPasswordRequest request,
            IAuthService authService,
            IValidator<ResetPasswordRequest> validator)
    {
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return TypedResults.BadRequest(new ApiResponse<bool>
            {
                Success = false,
                Message = "Validation failed",
                Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
            });
        }

        var result = await authService.ResetPasswordAsync(request);
        return result.Success 
            ? TypedResults.Ok(result) 
            : TypedResults.BadRequest(result);
    }
} 