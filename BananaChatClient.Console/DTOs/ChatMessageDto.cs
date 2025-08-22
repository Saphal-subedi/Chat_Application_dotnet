using System.Text.Json.Serialization;

namespace BananaChatClient.Console.DTOs;

public record ChatMessageDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("senderId")]
    public Guid SenderId { get; init; }

    [JsonPropertyName("receiverId")]
    public Guid ReceiverId { get; init; }

    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;

    [JsonPropertyName("sentAt")]
    public DateTime SentAt { get; init; }

    [JsonPropertyName("isRead")]
    public bool IsRead { get; init; }
}

public record MessageHistoryResponse
{
    [JsonPropertyName("messages")]
    public List<ChatMessageDto> Messages { get; init; } = new();

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; init; }

    [JsonPropertyName("page")]
    public int Page { get; init; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; init; }

    [JsonPropertyName("hasMore")]
    public bool HasMore { get; init; }
} 