using RUNE.Models;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class GameQueryService(IGameRepository games) : IGameQueryService
{
    public Task<Game?> GetPublishedGameAsync(int id, CancellationToken cancellationToken = default) =>
        games.GetPublishedByIdAsync(id, cancellationToken);
}

