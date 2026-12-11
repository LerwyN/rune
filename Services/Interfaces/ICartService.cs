using RUNE.Models.Entities;

namespace RUNE.Services;

public interface ICartService
{
    Task<IReadOnlyList<CartItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(string userId, CancellationToken cancellationToken = default);
    Task AddAsync(string userId, int gameId, int? purchaseOptionId = null, CancellationToken cancellationToken = default);
    Task RemoveAsync(string userId, int gameId, int? purchaseOptionId = null, CancellationToken cancellationToken = default);
}


