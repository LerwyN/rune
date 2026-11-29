using RUNE.Models;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Services;

public interface IHomeCatalogService
{
    Task<IReadOnlyList<Game>> GetPublishedGamesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReleaseNote>> GetReleaseNotesAsync(CancellationToken cancellationToken = default);
}

