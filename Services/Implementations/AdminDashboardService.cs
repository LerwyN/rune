using RUNE.Models;
using RUNE.Models.Entities;
using RUNE.Repository;

namespace RUNE.Services.Implementations;

public sealed class AdminDashboardService(IGameRepository games, ICatalogRepository catalog) : IAdminDashboardService
{
    public Task<IReadOnlyList<Game>> GetGamesAsync(CancellationToken cancellationToken = default) =>
        games.GetAllForDashboardAsync(cancellationToken);

    public Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default) =>
        catalog.GetGenresForDashboardAsync(cancellationToken);
}

