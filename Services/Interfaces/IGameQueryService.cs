using RUNE.Models;

namespace RUNE.Services;

public interface IGameQueryService
{
    Task<Game?> GetPublishedGameAsync(int id, CancellationToken cancellationToken = default);
}

