using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Services;

public interface IAdminDashboardService
{
    Task<IReadOnlyList<Game>> GetGamesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default);
}

