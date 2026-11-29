using RUNE.Models.Entities;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Repository;

public interface ICatalogRepository
{
    Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Genre>> GetGenresForDashboardAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default);
    Task<List<Genre>> GetGenresByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tag>> GetTagsAsync(CancellationToken cancellationToken = default);
    Task<List<Tag>> GetTagsByIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default);
}


