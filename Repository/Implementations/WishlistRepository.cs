using Microsoft.EntityFrameworkCore;
using RUNE.Database;
using RUNE.Models.Entities;

namespace RUNE.Repository;

public sealed class WishlistRepository(ApplicationDbContext db) : IWishlistRepository
{
    public async Task<IReadOnlyList<WishlistItem>> GetByUserAsync(string userId, CancellationToken cancellationToken = default) =>
        await db.WishlistItems.AsNoTracking()
            .Where(item => item.UserId == userId)
            .Include(item => item.Game)
            .OrderByDescending(item => item.AddedAt)
            .ToListAsync(cancellationToken);

    public Task<int> CountAsync(string userId, CancellationToken cancellationToken = default) =>
        db.WishlistItems.CountAsync(item => item.UserId == userId, cancellationToken);

    public Task<bool> ContainsAsync(string userId, int gameId, CancellationToken cancellationToken = default) =>
        db.WishlistItems.AnyAsync(item => item.UserId == userId && item.GameId == gameId, cancellationToken);

    public Task<WishlistItem?> FindAsync(string userId, int gameId, CancellationToken cancellationToken = default) =>
        db.WishlistItems.FirstOrDefaultAsync(item => item.UserId == userId && item.GameId == gameId, cancellationToken);

    public Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default) =>
        db.WishlistItems.AddAsync(item, cancellationToken).AsTask();

    public void Remove(WishlistItem item) => db.WishlistItems.Remove(item);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}

