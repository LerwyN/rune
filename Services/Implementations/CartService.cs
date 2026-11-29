using RUNE.Models.Entities;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class CartService(ICartRepository cart, IGameRepository games) : ICartService
{
    public Task<IReadOnlyList<CartItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default) =>
        cart.GetItemsAsync(userId, cancellationToken);

    public Task<int> GetCountAsync(string userId, CancellationToken cancellationToken = default) =>
        cart.CountAsync(userId, cancellationToken);

    public async Task AddAsync(string userId, int gameId, CancellationToken cancellationToken = default)
    {
        if (!await games.ExistsAsync(gameId, cancellationToken)
            || await cart.ContainsAsync(userId, gameId, cancellationToken))
            return;

        await cart.AddAsync(new CartItem { UserId = userId, GameId = gameId }, cancellationToken);
        await cart.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string userId, int gameId, CancellationToken cancellationToken = default)
    {
        var item = await cart.FindAsync(userId, gameId, cancellationToken);
        if (item is null)
            return;

        cart.Remove(item);
        await cart.SaveChangesAsync(cancellationToken);
    }
}
