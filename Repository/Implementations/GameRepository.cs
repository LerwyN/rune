using Microsoft.EntityFrameworkCore;
using RUNE.Database;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Repository;

public sealed class GameRepository(ApplicationDbContext db) : IGameRepository
{
    public async Task<IReadOnlyList<Game>> GetPublishedAsync(CancellationToken cancellationToken = default) =>
        await db.Games.AsNoTracking().Include(game => game.Genre).Include(game => game.Tag)
            .Where(game => game.IsPublished)
            .OrderBy(game => game.DisplayOrder).ToListAsync(cancellationToken);

    public Task<Game?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Games.AsNoTracking().Include(game => game.Genre).Include(game => game.Tag)
            .Include(game => game.Images).Include(game => game.Videos).Include(game => game.PurchaseOptions)
            .Include(game => game.SystemRequirement)
            .FirstOrDefaultAsync(game => game.Id == id && game.IsPublished, cancellationToken);

    public async Task<IReadOnlyList<Game>> GetAllForDashboardAsync(CancellationToken cancellationToken = default) =>
        await db.Games.AsNoTracking().Include(game => game.Genre)
            .OrderByDescending(game => game.Id).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Game>> GetAllForAdminAsync(CancellationToken cancellationToken = default) =>
        await db.Games.ToListAsync(cancellationToken);

    public Task<Game?> GetForEditAsync(int id, CancellationToken cancellationToken = default) =>
        db.Games.Include(game => game.SystemRequirement).Include(game => game.Genre)
            .Include(game => game.Tag).Include(game => game.Images).Include(game => game.Videos)
            .Include(game => game.PurchaseOptions)
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

    public Task<Game?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default) =>
        db.Games.Include(game => game.SystemRequirement).Include(game => game.Genre)
            .Include(game => game.Tag).Include(game => game.Images).Include(game => game.Videos)
            .Include(game => game.PurchaseOptions)
            .FirstOrDefaultAsync(game => game.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default) =>
        db.Games.AnyAsync(game => game.Id == id, cancellationToken);

    public Task AddAsync(Game game, CancellationToken cancellationToken = default) =>
        db.Games.AddAsync(game, cancellationToken).AsTask();

    public ValueTask<Game?> FindAsync(int id, CancellationToken cancellationToken = default) =>
        db.Games.FindAsync([id], cancellationToken);

    public void Remove(Game game) => db.Games.Remove(game);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => db.SaveChangesAsync(cancellationToken);
}

