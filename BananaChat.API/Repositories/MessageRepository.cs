using BananaChat.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BananaChat.API.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly BananaChatDbContext _context;
    private readonly ILogger<MessageRepository> _logger;

    public MessageRepository(BananaChatDbContext context, ILogger<MessageRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Message?> GetByIdAsync(Guid id)
    {
        return await _context.Messages
            .FirstOrDefaultAsync(m => m.Id == id && !m.IsDeleted);
    }

    public async Task<Message> CreateAsync(Message message)
    {
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<Message> UpdateAsync(Message message)
    {
        _context.Messages.Update(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task DeleteAsync(Guid id)
    {
        var message = await GetByIdAsync(id);
        if (message != null)
        {
            message.IsDeleted = true;
            message.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<List<Message>> GetMessagesBetweenUsersAsync(Guid user1Id, Guid user2Id, int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;

        return await _context.Messages
            .Where(m => !m.IsDeleted &&
                       ((m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                        (m.SenderId == user2Id && m.ReceiverId == user1Id)))
            .OrderByDescending(m => m.SentAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetMessageCountBetweenUsersAsync(Guid user1Id, Guid user2Id)
    {
        return await _context.Messages
            .CountAsync(m => !m.IsDeleted &&
                           ((m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id)));
    }

    public async Task<List<Message>> GetUnreadMessagesForUserAsync(Guid userId)
    {
        return await _context.Messages
            .Where(m => !m.IsDeleted && m.ReceiverId == userId && !m.IsRead)
            .OrderBy(m => m.SentAt)
            .ToListAsync();
    }

    public async Task<List<Message>> GetMessagesBySenderAsync(Guid senderId, int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;

        return await _context.Messages
            .Where(m => !m.IsDeleted && m.SenderId == senderId)
            .OrderByDescending(m => m.SentAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<List<Message>> GetMessagesByReceiverAsync(Guid receiverId, int page, int pageSize)
    {
        var skip = (page - 1) * pageSize;

        return await _context.Messages
            .Where(m => !m.IsDeleted && m.ReceiverId == receiverId)
            .OrderByDescending(m => m.SentAt)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync();
    }
} 