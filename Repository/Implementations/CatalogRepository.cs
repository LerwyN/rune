using Microsoft.EntityFrameworkCore;
using RUNE.Database;
using RUNE.Models;
using RUNE.Models.Entities;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Repository;

public sealed class CatalogRepository(ApplicationDbContext db) : ICatalogRepository
{
    public async Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default) =>
        await db.Notes.AsNoTracking().OrderByDescending(note => note.ReleaseDate)
            .ThenBy(note => note.DisplayOrder).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Genre>> GetGenresForDashboardAsync(CancellationToken cancellationToken = default) =>
        await db.Genres.AsNoTracking().Include(genre => genre.Games)
            .OrderBy(genre => genre.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default) =>
        await db.Genres.OrderBy(genre => genre.Name).ToListAsync(cancellationToken);

    public async Task<List<Genre>> GetGenresByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default) =>
        await db.Genres.Where(genre => ids.Contains(genre.Id)).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Tag>> GetTagsAsync(CancellationToken cancellationToken = default) =>
        await db.Tags.OrderBy(tag => tag.Name).ToListAsync(cancellationToken);

    public async Task<List<Tag>> GetTagsByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default) =>
        await db.Tags.Where(tag => ids.Contains(tag.Id)).ToListAsync(cancellationToken);
}


