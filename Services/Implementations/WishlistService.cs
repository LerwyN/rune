using RUNE.Models.Entities;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class WishlistService(IWishlistRepository wishlist, IGameRepository games) : IWishlistService
{
    public Task<IReadOnlyList<WishlistItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default) =>
        wishlist.GetByUserAsync(userId, cancellationToken);

    public Task<int> GetCountAsync(string userId, CancellationToken cancellationToken = default) =>
        wishlist.CountAsync(userId, cancellationToken);

    public async Task<bool> AddAsync(string userId, int gameId, CancellationToken cancellationToken = default)
    {
        if (await games.GetPublishedByIdAsync(gameId, cancellationToken) is null)
            return false;

        if (await wishlist.ContainsAsync(userId, gameId, cancellationToken))
            return true;

        await wishlist.AddAsync(new WishlistItem { UserId = userId, GameId = gameId }, cancellationToken);
        await wishlist.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task RemoveAsync(string userId, int gameId, CancellationToken cancellationToken = default)
    {
        var item = await wishlist.FindAsync(userId, gameId, cancellationToken);
        if (item is null)
            return;

        wishlist.Remove(item);
        await wishlist.SaveChangesAsync(cancellationToken);
    }
}

