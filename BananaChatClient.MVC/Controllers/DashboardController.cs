using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BananaChatClient.MVC.Models;
using BananaChatClient.MVC.Services;
using AspNetCoreHero.ToastNotification.Abstractions;

namespace BananaChatClient.MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IFriendService _friendService;
        private readonly IChatService _chatService;
        private readonly ILogger<DashboardController> _logger;
        private readonly INotyfService _notyf;

        public DashboardController(
            IAuthService authService,
            IFriendService friendService,
            IChatService chatService,
            ILogger<DashboardController> logger,
            INotyfService notyf)
        {
            _authService = authService;
            _friendService = friendService;
            _chatService = chatService;
            _logger = logger;
            _notyf = notyf;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var username = await _authService.GetCurrentUsernameAsync();
                var userId = await _authService.GetCurrentUserIdAsync();

                if (string.IsNullOrEmpty(username) || !userId.HasValue)
                {
                    return RedirectToAction("Login", "Auth");
                }

                var friendSummary = await _friendService.GetFriendRequestSummaryAsync();
                
                ViewBag.Username = username;
                ViewBag.UserId = userId.Value;
                ViewBag.FriendSummary = friendSummary?.Data;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard");
                _notyf.Error("An error occurred while loading the dashboard.");
                return RedirectToAction("Login", "Auth");
            }
        }

        public async Task<IActionResult> Friends()
        {
            try
            {
                var friends = await _friendService.GetFriendsAsync();
                var friendRequests = await _friendService.GetFriendRequestsAsync();
                var friendSummary = await _friendService.GetFriendRequestSummaryAsync();

                ViewBag.Friends = friends?.Data ?? new List<FriendViewModel>();
                ViewBag.FriendRequests = friendRequests?.Data ?? new List<FriendRequestViewModel>();
                ViewBag.FriendSummary = friendSummary?.Data;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading friends page");
                _notyf.Error("An error occurred while loading friends.");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendFriendRequest(SendFriendRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                _notyf.Error("Invalid email address.");
                return RedirectToAction("Friends");
            }

            try
            {
                var response = await _friendService.SendFriendRequestAsync(model);
                
                if (response?.Success == true)
                {
                    _notyf.Success("Friend request sent successfully!");
                }
                else
                {
                    _notyf.Error(response?.Message ?? "Failed to send friend request.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending friend request");
                _notyf.Error("An error occurred while sending friend request.");
            }

            return RedirectToAction("Friends");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateFriendRequest(UpdateFriendRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                _notyf.Error("Invalid request.");
                return RedirectToAction("Friends");
            }

            try
            {
                var response = await _friendService.UpdateFriendRequestAsync(model);
                
                if (response?.Success == true)
                {
                    var action = model.Status == "Accepted" ? "accepted" : "rejected";
                    _notyf.Success($"Friend request {action} successfully!");
                }
                else
                {
                    _notyf.Error(response?.Message ?? "Failed to update friend request.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating friend request");
                _notyf.Error("An error occurred while updating friend request.");
            }

            return RedirectToAction("Friends");
        }

        public async Task<IActionResult> Chat(Guid friendId)
        {
            try
            {
                var friends = await _friendService.GetFriendsAsync();
                var selectedFriend = friends?.Data?.FirstOrDefault(f => f.Id == friendId);

                if (selectedFriend == null)
                {
                    _notyf.Error("Friend not found.");
                    return RedirectToAction("Friends");
                }

                var messageHistory = await _chatService.GetMessageHistoryAsync(friendId);

                ViewBag.Friends = friends?.Data ?? new List<FriendViewModel>();
                ViewBag.SelectedFriend = selectedFriend;
                ViewBag.MessageHistory = messageHistory?.Data;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading chat page");
                _notyf.Error("An error occurred while loading chat.");
                return RedirectToAction("Friends");
            }
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(SendMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid message." });
            }

            try
            {
                var response = await _chatService.SendMessageAsync(model);
                
                if (response?.Success == true && response.Data != null)
                {
                    return Json(new { 
                        success = true, 
                        message = response.Data,
                        timestamp = response.Data.SentAt.ToString("HH:mm")
                    });
                }
                else
                {
                    return Json(new { 
                        success = false, 
                        message = response?.Message ?? "Failed to send message." 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message");
                return Json(new { success = false, message = "An error occurred while sending message." });
            }
        }

        public async Task<IActionResult> Profile()
        {
            try
            {
                var username = await _authService.GetCurrentUsernameAsync();
                var userId = await _authService.GetCurrentUserIdAsync();

                ViewBag.Username = username;
                ViewBag.UserId = userId;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading profile page");
                _notyf.Error("An error occurred while loading profile.");
                return RedirectToAction("Index");
            }
        }

        public async Task<IActionResult> Settings()
        {
            try
            {
                var username = await _authService.GetCurrentUsernameAsync();
                var userId = await _authService.GetCurrentUserIdAsync();

                ViewBag.Username = username;
                ViewBag.UserId = userId;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading settings page");
                _notyf.Error("An error occurred while loading settings.");
                return RedirectToAction("Index");
            }
        }
    }
} 