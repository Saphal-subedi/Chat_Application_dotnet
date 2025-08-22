using System.ComponentModel.DataAnnotations;

namespace BananaChat.API.DTOs;

public record RegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Username can only contain letters, numbers, and underscores")]
    public string Username { get; init; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; init; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
    public string Password { get; init; } = string.Empty;
}

public record RegisterResponse
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public record LoginRequest
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public record LoginResponse
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public bool RequiresOtp { get; init; }
    public string Message { get; init; } = string.Empty;
}

public record VerifyOtpRequest
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; init; } = string.Empty;

    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 digits")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must contain exactly 6 digits")]
    public string Otp { get; init; } = string.Empty;
}

public record VerifyOtpResponse
{
    public Guid UserId { get; init; }
    public string Username { get; init; } = string.Empty;
    public string EmailAddress { get; init; } = string.Empty;
    public string Token { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
}

public record ForgotPasswordRequest
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; init; } = string.Empty;
}

public record ResetPasswordRequest
{
    [Required]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string EmailAddress { get; init; } = string.Empty;

    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be exactly 6 digits")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "OTP must contain exactly 6 digits")]
    public string Otp { get; init; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters")]
    public string NewPassword { get; init; } = string.Empty;
}
