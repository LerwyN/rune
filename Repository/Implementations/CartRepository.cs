using Microsoft.EntityFrameworkCore;
using RUNE.Database;
using RUNE.Models.Entities;

namespace RUNE.Repository;

public sealed class CartRepository(ApplicationDbContext db) : ICartRepository
{
    public async Task<IReadOnlyList<CartItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default) =>
        await db.CartItems.Where(item => item.UserId == userId)
            .Include(item => item.Game).Include(item => item.PurchaseOption).ToListAsync(cancellationToken);

    public Task<int> CountAsync(string userId, CancellationToken cancellationToken = default) =>
        db.CartItems.CountAsync(item => item.UserId == userId, cancellationToken);

    public Task<bool> ContainsAsync(string userId, int gameId, int? purchaseOptionId, CancellationToken cancellationToken = default) =>
        db.CartItems.AnyAsync(item => item.UserId == userId && item.GameId == gameId && item.PurchaseOptionId == purchaseOptionId, cancellationToken);

    public Task<CartItem?> FindAsync(string userId, int gameId, int? purchaseOptionId, CancellationToken cancellationToken = default) =>
        db.CartItems.FirstOrDefaultAsync(item => item.UserId == userId && item.GameId == gameId && item.PurchaseOptionId == purchaseOptionId, cancellationToken);

    public Task AddAsync(CartItem item, CancellationToken cancellationToken = default) =>
        db.CartItems.AddAsync(item, cancellationToken).AsTask();

    public void Remove(CartItem item) => db.CartItems.Remove(item);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}

