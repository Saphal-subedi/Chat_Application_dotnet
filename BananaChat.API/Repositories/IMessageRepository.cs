using BananaChat.API.Models;

namespace BananaChat.API.Repositories;

public interface IMessageRepository
{
    Task<Message?> GetByIdAsync(Guid id);
    Task<Message> CreateAsync(Message message);
    Task<Message> UpdateAsync(Message message);
    Task DeleteAsync(Guid id);
    Task<List<Message>> GetMessagesBetweenUsersAsync(Guid user1Id, Guid user2Id, int page, int pageSize);
    Task<int> GetMessageCountBetweenUsersAsync(Guid user1Id, Guid user2Id);
    Task<List<Message>> GetUnreadMessagesForUserAsync(Guid userId);
    Task<List<Message>> GetMessagesBySenderAsync(Guid senderId, int page, int pageSize);
    Task<List<Message>> GetMessagesByReceiverAsync(Guid receiverId, int page, int pageSize);
} 