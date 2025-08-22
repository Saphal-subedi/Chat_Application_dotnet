using BananaChatClient.Console.Services;
using BananaChatClient.Console.DTOs;

namespace BananaChatClient.Console.UI;

public class ConsoleUI
{
    private readonly ChatClient _chatClient;

    public ConsoleUI(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task RunAsync()
    {
        System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        System.Console.WriteLine("\n   🍌  BananaChat Console Client  🍌\n====================================\n");
        while (true)
        {
            System.Console.WriteLine("\n1. Register");
            System.Console.WriteLine("2. Login");
            System.Console.WriteLine("3. Exit");
            System.Console.Write("Choose an option: ");
            var choice = System.Console.ReadLine();
            switch (choice)
            {
                case "1":
                    await RegisterAsync();
                    break;
                case "2":
                    await LoginAsync();
                    break;
                case "3":
                    return;
                default:
                    System.Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private async Task RegisterAsync()
    {
        System.Console.Write("Username: ");
        var username = System.Console.ReadLine();
        System.Console.Write("Email: ");
        var email = System.Console.ReadLine();
        System.Console.Write("Password: ");
        var password = System.Console.ReadLine();
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            System.Console.WriteLine("All fields are required.");
            return;
        }
        var success = await _chatClient.RegisterAsync(username, email, password);
        System.Console.WriteLine(success ? "Registration successful!" : "Registration failed.");
    }

    private async Task LoginAsync()
    {
        System.Console.Write("Email: ");
        var email = System.Console.ReadLine();
        System.Console.Write("Password: ");
        var password = System.Console.ReadLine();
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            System.Console.WriteLine("Email and password are required.");
            return;
        }
        var response = await _chatClient.LoginAsync(email, password);
        if (response != null)
        {
            System.Console.WriteLine($"Login successful! Welcome, {response.Username}!");
            System.Console.WriteLine("OTP has been sent to your email for verification.");
            await VerifyOtpFlowAsync(email);
        }
        else
        {
            System.Console.WriteLine("Login failed.");
        }
    }

    private async Task VerifyOtpFlowAsync(string email)
    {
        while (true)
        {
            System.Console.Write("Enter OTP: ");
            var otp = System.Console.ReadLine();
            if (string.IsNullOrEmpty(otp))
            {
                System.Console.WriteLine("OTP is required.");
                continue;
            }
            var response = await _chatClient.VerifyOtpAsync(email, otp);
            if (response != null)
            {
                System.Console.WriteLine("OTP verified successfully! You are now fully authenticated.");
                await AuthenticatedMenuAsync();
                return;
            }
            else
            {
                System.Console.WriteLine("OTP verification failed. The OTP might be incorrect or expired.");
                System.Console.WriteLine("1. Try again");
                System.Console.WriteLine("2. Go back to main menu");
                System.Console.Write("Choose an option (1-2): ");
                var choice = System.Console.ReadLine();
                if (choice == "2") return;
            }
        }
    }

    private async Task AuthenticatedMenuAsync()
    {
        var connected = await _chatClient.ConnectToHubAsync();
        if (!connected)
        {
            System.Console.WriteLine("Failed to connect to real-time chat. Some features may not work.");
        }
        else
        {
            // Set up SignalR message handlers
            _chatClient.OnMessageReceived((from, message) =>
            {
                System.Console.WriteLine($"\n[Message from {from}]: {message}");
            });
            
            _chatClient.OnError((error) =>
            {
                System.Console.WriteLine($"\n[Error]: {error}");
            });
        }
        
        while (_chatClient.IsAuthenticated)
        {
            System.Console.WriteLine("\n=== Main Menu ===");
            System.Console.WriteLine("1. Profile");
            System.Console.WriteLine("2. Friends");
            System.Console.WriteLine("3. Messaging");
            System.Console.WriteLine("4. Logout");
            System.Console.Write("Choose an option: ");
            var choice = System.Console.ReadLine();
            switch (choice)
            {
                case "1":
                    await ProfileMenuAsync();
                    break;
                case "2":
                    await FriendsMenuAsync();
                    break;
                case "3":
                    await MessagingMenuAsync();
                    break;
                case "4":
                    _chatClient.Logout();
                    System.Console.WriteLine("Logged out.");
                    return;
                default:
                    System.Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    private async Task ProfileMenuAsync()
    {
        while (true)
        {
            System.Console.WriteLine("\n--- Profile Menu ---");
            System.Console.WriteLine("1. View Profile");
            System.Console.WriteLine("2. Update Profile");
            System.Console.WriteLine("3. Delete Account");
            System.Console.WriteLine("4. Back");
            System.Console.Write("Choose an option: ");
            var choice = System.Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var profile = await _chatClient.GetUserProfileAsync();
                    if (profile != null)
                    {
                        System.Console.WriteLine($"Id: {profile.Id}\nUsername: {profile.Username}\nEmail: {profile.EmailAddress}\nVerified: {profile.IsVerified}\nOnline: {profile.IsOnline}\nCreated: {profile.CreatedAt}\nLastSeen: {profile.LastSeen}");
                    }
                    else
                    {
                        System.Console.WriteLine("Failed to fetch profile.");
                    }
                    break;
                case "2":
                    System.Console.Write("New Username: ");
                    var username = System.Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(username))
                    {
                        var updated = await _chatClient.UpdateProfileAsync(username);
                        System.Console.WriteLine(updated ? "Profile updated." : "Failed to update profile.");
                    }
                    else
                    {
                        System.Console.WriteLine("Username cannot be empty.");
                    }
                    break;
                case "3":
                    System.Console.Write("Are you sure you want to delete your account? (y/n): ");
                    var confirm = System.Console.ReadLine();
                    if (confirm?.ToLower() == "y")
                    {
                        var deleted = await _chatClient.DeleteAccountAsync();
                        System.Console.WriteLine(deleted ? "Account deleted." : "Failed to delete account.");
                        if (deleted) { _chatClient.Logout(); return; }
                    }
                    break;
                case "4":
                    return;
                default:
                    System.Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private async Task FriendsMenuAsync()
    {
        while (true)
        {
            System.Console.WriteLine("\n--- Friends Menu ---");
            System.Console.WriteLine("1. List Friends");
            System.Console.WriteLine("2. Add Friend");
            System.Console.WriteLine("3. Pending Requests");
            System.Console.WriteLine("4. Remove Friend");
            System.Console.WriteLine("5. Back");
            System.Console.Write("Choose an option: ");
            var choice = System.Console.ReadLine();
            switch (choice)
            {
                case "1":
                    var friends = await _chatClient.GetFriendsListAsync();
                    if (friends != null && friends.Count > 0)
                    {
                        foreach (var f in friends)
                        {
                            System.Console.WriteLine($"Id: {f.Id}, Username: {f.Username}, Email: {f.Email}, LastSeen: {f.LastSeen}");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("No friends found.");
                    }
                    break;
                case "2":
                    System.Console.Write("Enter friend's email: ");
                    var email = System.Console.ReadLine();
                    var sent = await _chatClient.SendFriendRequestAsync(email ?? string.Empty);
                    System.Console.WriteLine(sent ? "Friend request sent." : "Failed to send request.");
                    break;
                case "3":
                    var requests = await _chatClient.GetPendingRequestsAsync();
                    if (requests != null && requests.Count > 0)
                    {
                        foreach (var r in requests)
                        {
                            System.Console.WriteLine($"RequestId: {r.Id}, From: {r.SenderUsername} ({r.SenderEmail}) at {r.SentAt}");
                        }
                        System.Console.Write("Enter RequestId to accept/reject or leave blank to go back: ");
                        var reqIdStr = System.Console.ReadLine();
                        if (Guid.TryParse(reqIdStr, out Guid reqId))
                        {
                            System.Console.Write("Accept (a) or Reject (r)?: ");
                            var act = System.Console.ReadLine();
                            if (act?.ToLower() == "a")
                            {
                                var accepted = await _chatClient.AcceptFriendRequestAsync(reqId);
                                System.Console.WriteLine(accepted ? "Request accepted." : "Failed to accept.");
                            }
                            else if (act?.ToLower() == "r")
                            {
                                var rejected = await _chatClient.RejectFriendRequestAsync(reqId);
                                System.Console.WriteLine(rejected ? "Request rejected." : "Failed to reject.");
                            }
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("No pending requests.");
                    }
                    break;
                case "4":
                    System.Console.Write("Enter FriendId to remove: ");
                    var fidStr = System.Console.ReadLine();
                    if (Guid.TryParse(fidStr, out Guid fid))
                    {
                        var removed = await _chatClient.RemoveFriendAsync(fid);
                        System.Console.WriteLine(removed ? "Friend removed." : "Failed to remove friend.");
                    }
                    break;
                case "5":
                    return;
                default:
                    System.Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private async Task MessagingMenuAsync()
    {
        while (true)
        {
            System.Console.WriteLine("\n--- Messaging Menu ---");
            System.Console.WriteLine($"SignalR Status: {(_chatClient.IsConnected ? "Connected" : "Disconnected")}");
            System.Console.WriteLine("1. View Chat History");
            System.Console.WriteLine("2. Send Message");
            System.Console.WriteLine("3. Real-time Chat");
            System.Console.WriteLine("4. Back");
            System.Console.Write("Choose an option: ");
            var choice = System.Console.ReadLine();
            switch (choice)
            {
                case "1":
                    System.Console.Write("Enter FriendId: ");
                    var fidStr = System.Console.ReadLine();
                    if (Guid.TryParse(fidStr, out Guid fid))
                    {
                        var history = await _chatClient.GetChatHistoryAsync(fid);
                        if (history != null && history.Count > 0)
                        {
                            foreach (var msg in history)
                            {
                                System.Console.WriteLine($"[{msg.SentAt}] {msg.SenderId}: {msg.Message}");
                            }
                        }
                        else
                        {
                            System.Console.WriteLine("No messages found.");
                        }
                    }
                    break;
                case "2":
                    System.Console.Write("Enter FriendId: ");
                    var toIdStr = System.Console.ReadLine();
                    System.Console.Write("Message: ");
                    var content = System.Console.ReadLine();
                    if (Guid.TryParse(toIdStr, out Guid toId) && !string.IsNullOrWhiteSpace(content))
                    {
                        var sent = await _chatClient.SendDirectMessageAsync(toId, content);
                        System.Console.WriteLine(sent ? "Message sent." : "Failed to send message.");
                    }
                    break;
                case "3":
                    if (!_chatClient.IsConnected)
                    {
                        System.Console.WriteLine("Not connected to real-time chat. Trying to reconnect...");
                        await _chatClient.ConnectToHubAsync();
                    }
                    await RealTimeChatAsync();
                    break;
                case "4":
                    return;
                default:
                    System.Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private async Task RealTimeChatAsync()
    {
        System.Console.Write("Enter FriendId to chat with: ");
        var fidStr = System.Console.ReadLine();
        if (!Guid.TryParse(fidStr, out Guid friendId))
        {
            System.Console.WriteLine("Invalid FriendId.");
            return;
        }
        
        System.Console.WriteLine("=== Real-time Chat ===");
        System.Console.WriteLine("Type your messages below. Type /exit to leave chat.");
        System.Console.WriteLine("Messages will appear in real-time from other users.");
        
        while (true)
        {
            var msg = System.Console.ReadLine();
            if (msg == "/exit") break;
            if (!string.IsNullOrWhiteSpace(msg))
            {
                await _chatClient.SendMessageAsync(friendId, msg);
            }
        }
        
        System.Console.WriteLine("Exited real-time chat.");
    }
}