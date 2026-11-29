using RUNE.Models.Entities;

namespace RUNE.Services;

public interface IWishlistService
{
    Task<IReadOnlyList<WishlistItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> AddAsync(string userId, int gameId, CancellationToken cancellationToken = default);
    Task RemoveAsync(string userId, int gameId, CancellationToken cancellationToken = default);
}

