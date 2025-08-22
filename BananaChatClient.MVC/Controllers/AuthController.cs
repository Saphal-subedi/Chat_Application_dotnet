using AspNetCoreHero.ToastNotification.Abstractions;
using BananaChatClient.MVC.Models;
using BananaChatClient.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace BananaChatClient.MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly INotyfService _notyf;

        public AuthController(IAuthService authService, ILogger<AuthController> logger, INotyfService notyf)
        {
            _authService = authService;
            _logger = logger;
            _notyf = notyf;
        }

        public async Task<IActionResult> Login()
        {
            if (await _authService.IsAuthenticatedAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }

            _notyf.Information("Welcome to BananaChat! Please login to continue.");
            
            return View();
        }

        public async Task<IActionResult> Register()
        {
            if (await _authService.IsAuthenticatedAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        public async Task<IActionResult> VerifyOtp()
        {
            if (await _authService.IsAuthenticatedAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        public async Task<IActionResult> ForgotPassword()
        {
            if (await _authService.IsAuthenticatedAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _authService.LoginAsync(model);

                if (response?.Success == true && response.Data != null)
                {
                    if (response.Data.RequiresOtp)
                    {
                        // Store email in TempData for OTP verification
                        TempData["EmailForOtp"] = model.EmailAddress;
                        _notyf.Success(response.Data.Message);
                        return RedirectToAction("VerifyOtp");
                    }
                    else
                    {
                        // Direct login without OTP (shouldn't happen with current API)
                        _notyf.Error("Unexpected response from server");
                        return View(model);
                    }
                }
                else
                {
                    _notyf.Error(response?.Message ?? "Login failed");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                _notyf.Error("An error occurred during login. Please try again.");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _authService.RegisterAsync(model);

                if (response?.Success == true)
                {
                    _notyf.Success("Registration successful! Please login with your credentials.");
                    return RedirectToAction("Login");
                }
                else
                {
                    _notyf.Error(response?.Message ?? "Registration failed");
                    if (response?.Errors != null)
                    {
                        foreach (var error in response.Errors)
                        {
                            ModelState.AddModelError("", error);
                        }
                    }
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                _notyf.Error("An error occurred during registration. Please try again.");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _authService.VerifyOtpAsync(model);

                if (response?.Success == true && response.Data != null)
                {
                    // Create authentication ticket with the user data
                    await _authService.CreateAuthenticationTicketAsync(response.Data);
                    _notyf.Success("Login successful!");
                    return RedirectToAction("Index", "Dashboard");
                }
                else
                {
                    _notyf.Error(response?.Message ?? "OTP verification failed");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during OTP verification");
                _notyf.Error("An error occurred during OTP verification. Please try again.");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _authService.ForgotPasswordAsync(model);

                if (response?.Success == true)
                {
                    _notyf.Success("Password reset link has been sent to your email.");
                    return RedirectToAction("Login");
                }
                else
                {
                    _notyf.Error(response?.Message ?? "Failed to send password reset email");
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during forgot password");
                _notyf.Error("An error occurred. Please try again.");
                return View(model);
            }
        }

        public async Task<IActionResult> Logout()
        {
            await _authService.ClearTokenAsync();
            _notyf.Success("You have been logged out successfully.");
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}