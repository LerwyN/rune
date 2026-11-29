using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Repository;

public interface IGameRepository
{
    Task<IReadOnlyList<Game>> GetPublishedAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetAllForDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Game>> GetAllForAdminAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<Game?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Game game, CancellationToken cancellationToken = default);
    ValueTask<Game?> FindAsync(int id, CancellationToken cancellationToken = default);
    void Remove(Game game);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}


