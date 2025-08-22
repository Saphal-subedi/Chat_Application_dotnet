using BananaChat.API.DTOs;
using BananaChat.API.Models;
using BananaChat.API.Repositories;
using BananaChat.API.Services.Authentication.Email;
using BananaChat.API.Services.Authentication.Otp;
using BananaChat.API.Services.Authentication.Password;
using BananaChat.API.Services.Authentication.Jwt;

namespace BananaChat.API.Services.Authentication.Auth;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordService _passwordService;
    private readonly IOtpService _otpService;
    private readonly IEmailService _emailService;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    // In-memory storage for OTPs (in production, use Redis or database)
    private static readonly Dictionary<string, (string Otp, DateTime CreatedAt)> _otpStorage = new();

    public AuthService(
        IUserRepository userRepository,
        IPasswordService passwordService,
        IOtpService otpService,
        IEmailService emailService,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordService = passwordService;
        _otpService = otpService;
        _emailService = emailService;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        try
        {
            // Check if email already exists
            if (await _userRepository.EmailExistsAsync(request.EmailAddress))
            {
                return new ApiResponse<RegisterResponse>
                {
                    Success = false,
                    Message = "Email address is already registered",
                    Errors = new List<string> { "Email address is already registered" }
                };
            }

            // Check if username already exists
            if (await _userRepository.UsernameExistsAsync(request.Username))
            {
                return new ApiResponse<RegisterResponse>
                {
                    Success = false,
                    Message = "Username is already taken",
                    Errors = new List<string> { "Username is already taken" }
                };
            }

            // Create new user
            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = request.Username,
                EmailAddress = request.EmailAddress,
                PasswordHash = _passwordService.HashPassword(request.Password),
                IsVerified = false,
                IsOnline = false,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.CreateAsync(user);

            _logger.LogInformation("User registered successfully: {EmailAddress}", request.EmailAddress);

            return new ApiResponse<RegisterResponse>
            {
                Success = true,
                Message = "User registered successfully",
                Data = new RegisterResponse
                {
                    UserId = user.Id,
                    Username = user.Username,
                    EmailAddress = user.EmailAddress,
                    Message = "Registration successful. Please check your email for OTP verification."
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during user registration for email: {EmailAddress}", request.EmailAddress);
            return new ApiResponse<RegisterResponse>
            {
                Success = false,
                Message = "An error occurred during registration",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.EmailAddress);
            if (user == null)
            {
                return new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Errors = new List<string> { "Invalid email or password" }
                };
            }

            // Verify password
            if (!_passwordService.VerifyPassword(request.Password, user.PasswordHash))
            {
                return new ApiResponse<LoginResponse>
                {
                    Success = false,
                    Message = "Invalid email or password",
                    Errors = new List<string> { "Invalid email or password" }
                };
            }

            // Generate and store OTP
            var otp = _otpService.GenerateOtp();
            var otpKey = $"{user.EmailAddress}_{DateTime.UtcNow:yyyyMMddHHmm}";
            _otpStorage[otpKey] = (otp, DateTime.UtcNow);

            _logger.LogInformation("OTP generated for user {EmailAddress}", user.EmailAddress);

            // Send OTP via email
            await _emailService.SendOtpEmailAsync(user.EmailAddress, user.Username, otp);

            return new ApiResponse<LoginResponse>
            {
                Success = true,
                Message = "Login successful. Please enter the OTP sent to your email.",
                Data = new LoginResponse
                {
                    UserId = user.Id,
                    Username = user.Username,
                    EmailAddress = user.EmailAddress,
                    RequiresOtp = true,
                    Message = "Please check your email for OTP verification."
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for email: {EmailAddress}", request.EmailAddress);
            return new ApiResponse<LoginResponse>
            {
                Success = false,
                Message = "An error occurred during login",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<VerifyOtpResponse>> VerifyOtpAsync(VerifyOtpRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.EmailAddress);
            if (user == null)
            {
                return new ApiResponse<VerifyOtpResponse>
                {
                    Success = false,
                    Message = "Invalid email address",
                    Errors = new List<string> { "Invalid email address" }
                };
            }

            // Find and verify OTP
            var otpKey = _otpStorage.Keys.FirstOrDefault(k => k.StartsWith(request.EmailAddress));
            if (string.IsNullOrEmpty(otpKey) || !_otpStorage.ContainsKey(otpKey))
            {
                return new ApiResponse<VerifyOtpResponse>
                {
                    Success = false,
                    Message = "Invalid or expired OTP",
                    Errors = new List<string> { "Invalid or expired OTP" }
                };
            }

            var (storedOtp, createdAt) = _otpStorage[otpKey];

            if (_otpService.IsOtpExpired(createdAt))
            {
                _otpStorage.Remove(otpKey);
                return new ApiResponse<VerifyOtpResponse>
                {
                    Success = false,
                    Message = "OTP has expired",
                    Errors = new List<string> { "OTP has expired" }
                };
            }

            if (storedOtp != request.Otp)
            {
                return new ApiResponse<VerifyOtpResponse>
                {
                    Success = false,
                    Message = "Invalid OTP",
                    Errors = new List<string> { "Invalid OTP" }
                };
            }

            // OTP is valid, update user status
            user.IsVerified = true;
            user.IsOnline = true;
            await _userRepository.UpdateAsync(user);

            // Remove OTP from storage
            _otpStorage.Remove(otpKey);

            // Generate JWT token
            var token = _jwtService.GenerateToken(user.Id, user.Username, user.EmailAddress);

            _logger.LogInformation("User logged in successfully: {EmailAddress}", request.EmailAddress);

            return new ApiResponse<VerifyOtpResponse>
            {
                Success = true,
                Message = "OTP verified successfully",
                Data = new VerifyOtpResponse
                {
                    UserId = user.Id,
                    Username = user.Username,
                    EmailAddress = user.EmailAddress,
                    Token = token,
                    Message = "Login successful!"
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OTP verification for email: {EmailAddress}", request.EmailAddress);
            return new ApiResponse<VerifyOtpResponse>
            {
                Success = false,
                Message = "An error occurred during OTP verification",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<bool>> InitiatePasswordResetAsync(ForgotPasswordRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.EmailAddress);
            if (user == null)
            {
                // Don't reveal if email exists or not for security
                _logger.LogWarning("Password reset attempted for non-existent email: {EmailAddress}", request.EmailAddress);
                return new ApiResponse<bool>
                {
                    Success = true, // Return success even if email doesn't exist
                    Message = "If the email address exists, a password reset OTP has been sent.",
                    Data = true
                };
            }

            // Generate and store OTP for password reset
            var otp = _otpService.GenerateOtp();
            var otpKey = $"reset_{user.EmailAddress}_{DateTime.UtcNow:yyyyMMddHHmm}";
            _otpStorage[otpKey] = (otp, DateTime.UtcNow);

            _logger.LogInformation("Password reset OTP generated for user {EmailAddress}", user.EmailAddress);

            // Send password reset OTP via email
            await _emailService.SendPasswordResetOtpEmailAsync(user.EmailAddress, user.Username, otp);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "If the email address exists, a password reset OTP has been sent.",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset initiation for email: {EmailAddress}", request.EmailAddress);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred during password reset",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(ResetPasswordRequest request)
    {
        try
        {
            // Find user by email
            var user = await _userRepository.GetByEmailAsync(request.EmailAddress);
            if (user == null)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid email address",
                    Errors = new List<string> { "Invalid email address" }
                };
            }

            // Find and verify password reset OTP
            var otpKey = _otpStorage.Keys.FirstOrDefault(k => k.StartsWith($"reset_{request.EmailAddress}"));
            if (string.IsNullOrEmpty(otpKey) || !_otpStorage.ContainsKey(otpKey))
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid or expired OTP",
                    Errors = new List<string> { "Invalid or expired OTP" }
                };
            }

            var (storedOtp, createdAt) = _otpStorage[otpKey];

            if (_otpService.IsOtpExpired(createdAt))
            {
                _otpStorage.Remove(otpKey);
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "OTP has expired",
                    Errors = new List<string> { "OTP has expired" }
                };
            }

            if (storedOtp != request.Otp)
            {
                return new ApiResponse<bool>
                {
                    Success = false,
                    Message = "Invalid OTP",
                    Errors = new List<string> { "Invalid OTP" }
                };
            }

            // OTP is valid, update password
            user.PasswordHash = _passwordService.HashPassword(request.NewPassword);
            await _userRepository.UpdateAsync(user);

            // Remove OTP from storage
            _otpStorage.Remove(otpKey);

            _logger.LogInformation("Password reset successfully for user: {EmailAddress}", request.EmailAddress);

            return new ApiResponse<bool>
            {
                Success = true,
                Message = "Password has been reset successfully. You can now login with your new password.",
                Data = true
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during password reset for email: {EmailAddress}", request.EmailAddress);
            return new ApiResponse<bool>
            {
                Success = false,
                Message = "An error occurred during password reset",
                Errors = new List<string> { "Internal server error" }
            };
        }
    }
}