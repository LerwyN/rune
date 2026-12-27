using RUNE.Models.Entities;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class CartService(ICartRepository cart, IGameRepository games) : ICartService
{
    public Task<IReadOnlyList<CartItem>> GetItemsAsync(string userId, CancellationToken cancellationToken = default) =>
        cart.GetItemsAsync(userId, cancellationToken);

    public Task<int> GetCountAsync(string userId, CancellationToken cancellationToken = default) =>
        cart.CountAsync(userId, cancellationToken);

    public async Task AddAsync(string userId, int gameId, int? purchaseOptionId = null, CancellationToken cancellationToken = default)
    {
        var game = await games.GetPublishedByIdAsync(gameId, cancellationToken);
        if (game is null)
            return;

        if (game.ShowInUpcoming || (game.ReleaseDate.HasValue && game.ReleaseDate.Value.Date > DateTime.Today))
            return;

        var purchaseOption = purchaseOptionId.HasValue
            ? game.PurchaseOptions.FirstOrDefault(option => option.Id == purchaseOptionId.Value && option.IsEnabled)
            : null;
        if ((purchaseOptionId.HasValue && purchaseOption is null)
            || await cart.ContainsAsync(userId, gameId, purchaseOptionId, cancellationToken))
            return;

        await cart.AddAsync(new CartItem
        {
            UserId = userId,
            GameId = gameId,
            PurchaseOptionId = purchaseOption?.Id
        }, cancellationToken);
        await cart.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(string userId, int gameId, int? purchaseOptionId = null, CancellationToken cancellationToken = default)
    {
        var item = await cart.FindAsync(userId, gameId, purchaseOptionId, cancellationToken);
        if (item is null)
            return;

        cart.Remove(item);
        await cart.SaveChangesAsync(cancellationToken);
    }
}
