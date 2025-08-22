using BananaChatClient.Console.DTOs;
using Microsoft.AspNetCore.SignalR.Client;
using System.Text.Json;

namespace BananaChatClient.Console.Services;

public class ChatClient
{
    private readonly HttpClient _httpClient;
    private HubConnection? _hubConnection;
    private string? _authToken;
    private readonly JsonSerializerOptions _jsonOptions;
    private UserInfo? _currentUser;

    public ChatClient()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7230/");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
    }

    public UserInfo? CurrentUser => _currentUser;
    public bool IsAuthenticated => !string.IsNullOrEmpty(_authToken);
    public bool IsConnected => _hubConnection?.State == HubConnectionState.Connected;

    public async Task<bool> RegisterAsync(string username, string email, string password)
    {
        var request = new { username, emailAddress = email, password };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/auth/register", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<LoginResponse?> LoginAsync(string email, string password)
    {
        var request = new { emailAddress = email, password };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/auth/login", content);

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<LoginResponse>>(responseContent, _jsonOptions);
            if (apiResponse?.Success == true && apiResponse.Data != null)
            {
                _currentUser = new UserInfo
                {
                    Id = apiResponse.Data.UserId,
                    Username = apiResponse.Data.Username ?? string.Empty,
                    EmailAddress = email
                };
                return apiResponse.Data;
            }
        }
        return null;
    }

    public async Task<VerifyOtpResponse?> VerifyOtpAsync(string email, string otp)
    {
        var request = new { emailAddress = email, otp };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/auth/verify-otp", content);

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<VerifyOtpResponse>>(responseContent, _jsonOptions);
            if (apiResponse?.Success == true && apiResponse.Data != null)
            {
                _authToken = apiResponse.Data.Token;
                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);
                return apiResponse.Data;
            }
        }
        return null;
    }

    public async Task<bool> ConnectToHubAsync()
    {
        if (string.IsNullOrEmpty(_authToken))
            return false;

        _hubConnection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7230/chathub", options =>
            {
                options.AccessTokenProvider = () => Task.FromResult(_authToken ?? string.Empty);
            })
            .WithAutomaticReconnect()
            .Build();

        // Add connection event handlers
        _hubConnection.Closed += async (error) =>
        {
            System.Console.WriteLine($"SignalR connection closed: {error?.Message}");
            await Task.Delay(5000); // Wait 5 seconds before attempting to reconnect
        };

        _hubConnection.Reconnecting += error =>
        {
            System.Console.WriteLine($"SignalR reconnecting: {error?.Message}");
            return Task.CompletedTask;
        };

        _hubConnection.Reconnected += connectionId =>
        {
            System.Console.WriteLine($"SignalR reconnected with connection ID: {connectionId}");
            return Task.CompletedTask;
        };

        try
        {
            await _hubConnection.StartAsync();
            System.Console.WriteLine("Successfully connected to SignalR hub");
            return true;
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Failed to connect to SignalR hub: {ex.Message}");
            return false;
        }
    }

    public async Task SendMessageAsync(Guid receiverId, string content)
    {
        if (_hubConnection?.State == HubConnectionState.Connected)
        {
            try
            {
                await _hubConnection.InvokeAsync("SendMessage", receiverId.ToString(), content);
                System.Console.WriteLine("Message sent successfully");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Failed to send message: {ex.Message}");
            }
        }
        else
        {
            System.Console.WriteLine("Not connected to SignalR hub");
        }
    }

    public void OnMessageReceived(Action<string, string> handler)
    {
        _hubConnection?.On<string, string>("ReceiveMessage", handler);
    }

    public void OnMessageSent(Action<ChatMessageDto> handler)
    {
        _hubConnection?.On<ChatMessageDto>("MessageSent", handler);
    }

    public void OnError(Action<string> handler)
    {
        _hubConnection?.On<string>("Error", handler);
    }

    // User Management Methods
    public async Task<UserInfo?> GetUserProfileAsync()
    {
        var response = await _httpClient.GetAsync("api/users/profile");
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var userInfo = JsonSerializer.Deserialize<UserInfo>(responseContent, _jsonOptions);
            if (userInfo != null)
            {
                _currentUser = userInfo;
                return userInfo;
            }
        }
        return null;
    }

    public async Task<bool> UpdateProfileAsync(string username)
    {
        var request = new { username };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync("api/users/profile", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteAccountAsync()
    {
        var response = await _httpClient.DeleteAsync("api/users/profile");
        if (response.IsSuccessStatusCode)
        {
            _authToken = null;
            _currentUser = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }
        return response.IsSuccessStatusCode;
    }

    // Friend Management Methods
    public async Task<List<FriendDto>?> GetFriendsListAsync()
    {
        var response = await _httpClient.GetAsync("api/friends/list");
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var friends = JsonSerializer.Deserialize<List<FriendDto>>(responseContent, _jsonOptions);
            return friends;
        }
        return null;
    }

    public async Task<bool> SendFriendRequestAsync(string email)
    {
        var request = new { ReceiverEmail = email };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/friends/request", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<List<FriendRequestDto>?> GetPendingRequestsAsync()
    {
        var response = await _httpClient.GetAsync("api/friends/requests/pending");
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var requests = JsonSerializer.Deserialize<List<FriendRequestDto>>(responseContent, _jsonOptions);
            return requests;
        }
        return null;
    }

    public async Task<bool> AcceptFriendRequestAsync(Guid requestId)
    {
        var request = new { RequestId = requestId, Status = "Accepted" };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync("api/friends/request", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RejectFriendRequestAsync(Guid requestId)
    {
        var request = new { RequestId = requestId, Status = "Rejected" };
        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync("api/friends/request", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemoveFriendAsync(Guid friendId)
    {
        var response = await _httpClient.DeleteAsync($"api/friends/remove/{friendId}");
        return response.IsSuccessStatusCode;
    }

    // Message Methods
    public async Task<List<ChatMessageDto>?> GetChatHistoryAsync(Guid friendId, int page = 1, int pageSize = 50)
    {
        var response = await _httpClient.GetAsync($"api/messages/history/{friendId}?Page={page}&PageSize={pageSize}");
        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync();
            var messageHistory = JsonSerializer.Deserialize<MessageHistoryResponse>(responseContent, _jsonOptions);
            return messageHistory?.Messages;
        }
        return null;
    }

    public async Task<bool> SendDirectMessageAsync(Guid receiverId, string content)
    {
        // Messages are sent through SignalR hub, not HTTP endpoints
        await SendMessageAsync(receiverId, content);
        return true;
    }

    public async Task DisconnectAsync()
    {
        if (_hubConnection != null)
        {
            await _hubConnection.DisposeAsync();
        }
    }

    public void Logout()
    {
        _authToken = null;
        _currentUser = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
} 