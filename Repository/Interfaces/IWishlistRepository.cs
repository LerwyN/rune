using RUNE.Models.Entities;

namespace RUNE.Repository;

public interface IWishlistRepository
{
    Task<IReadOnlyList<WishlistItem>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> ContainsAsync(string userId, int gameId, CancellationToken cancellationToken = default);
    Task<WishlistItem?> FindAsync(string userId, int gameId, CancellationToken cancellationToken = default);
    Task AddAsync(WishlistItem item, CancellationToken cancellationToken = default);
    void Remove(WishlistItem item);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}

