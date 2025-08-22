using Microsoft.EntityFrameworkCore;
using BananaChat.API.Models;
using BananaChat.API.DTOs;

namespace BananaChat.API.Repositories;

public class FriendRepository : IFriendRepository
{
    private readonly BananaChatDbContext _context;

    public FriendRepository(BananaChatDbContext context)
    {
        _context = context;
    }

    public async Task<FriendRequest?> GetFriendRequestByIdAsync(Guid requestId)
    {
        return await _context.FriendRequests
            .Include(fr => fr.Sender)
            .FirstOrDefaultAsync(fr => fr.Id == requestId);
    }

    public async Task<FriendRequest?> GetPendingFriendRequestAsync(Guid senderId, Guid receiverId)
    {
        return await _context.FriendRequests
            .FirstOrDefaultAsync(fr => 
                fr.SenderId == senderId && 
                fr.ReceiverId == receiverId && 
                fr.Status == "Pending");
    }

    public async Task<IEnumerable<FriendRequest>> GetPendingRequestsForUserAsync(Guid userId)
    {
        return await _context.FriendRequests
            .Include(fr => fr.Sender)
            .Where(fr => fr.ReceiverId == userId && fr.Status == "Pending")
            .OrderByDescending(fr => fr.SentAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Friend>> GetFriendsForUserAsync(Guid userId)
    {
        return await _context.Friends
            .Include(f => f.FriendUser)
            .Where(f => f.UserId == userId)
            .ToListAsync();
    }

    public async Task<bool> AreFriendsAsync(Guid userId1, Guid userId2)
    {
        return await _context.Friends
            .AnyAsync(f => 
                (f.UserId == userId1 && f.FriendId == userId2) ||
                (f.UserId == userId2 && f.FriendId == userId1));
    }

    public async Task<bool> HasPendingRequestAsync(Guid senderId, Guid receiverId)
    {
        return await _context.FriendRequests
            .AnyAsync(fr => 
                fr.SenderId == senderId && 
                fr.ReceiverId == receiverId && 
                fr.Status == "Pending");
    }

    public async Task<FriendRequest> CreateFriendRequestAsync(FriendRequest request)
    {
        _context.FriendRequests.Add(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<FriendRequest> UpdateFriendRequestAsync(FriendRequest request)
    {
        _context.FriendRequests.Update(request);
        await _context.SaveChangesAsync();
        return request;
    }

    public async Task<Friend> CreateFriendshipAsync(Friend friendship)
    {
        _context.Friends.Add(friendship);
        await _context.SaveChangesAsync();
        return friendship;
    }

    public async Task DeleteFriendRequestAsync(Guid requestId)
    {
        var request = await _context.FriendRequests.FindAsync(requestId);
        if (request != null)
        {
            _context.FriendRequests.Remove(request);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteFriendshipAsync(Guid userId1, Guid userId2)
    {
        // Find both friendship records (two-way)
        var friendships = await _context.Friends
            .Where(f => 
                (f.UserId == userId1 && f.FriendId == userId2) ||
                (f.UserId == userId2 && f.FriendId == userId1))
            .ToListAsync();

        if (friendships.Any())
        {
            _context.Friends.RemoveRange(friendships);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<int> GetPendingRequestCountAsync(Guid userId)
    {
        return await _context.FriendRequests
            .CountAsync(fr => fr.ReceiverId == userId && fr.Status == "Pending");
    }

    public async Task<int> GetFriendCountAsync(Guid userId)
    {
        return await _context.Friends
            .CountAsync(f => f.UserId == userId);
    }

    public async Task<int> GetOnlineFriendCountAsync(Guid userId)
    {
        return await _context.Friends
            .Include(f => f.FriendUser)
            .CountAsync(f => f.UserId == userId && f.FriendUser.IsOnline);
    }

    public async Task<FriendRequest?> GetFriendRequestBetweenUsersAsync(Guid userId1, Guid userId2)
    {
        return await _context.FriendRequests
            .FirstOrDefaultAsync(fr => 
                (fr.SenderId == userId1 && fr.ReceiverId == userId2) ||
                (fr.SenderId == userId2 && fr.ReceiverId == userId1));
    }
} 