using RUNE.Models.Entities;

namespace RUNE.Repository;

public interface ICartRepository
{
    Task<IReadOnlyList<CartItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> CountAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> ContainsAsync(string userId, int gameId, int? purchaseOptionId, CancellationToken cancellationToken = default);
    Task<CartItem?> FindAsync(string userId, int gameId, int? purchaseOptionId, CancellationToken cancellationToken = default);
    Task AddAsync(CartItem item, CancellationToken cancellationToken = default);
    void Remove(CartItem item);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}


