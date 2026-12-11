using Microsoft.AspNetCore.Http;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Services;

public interface IAdminGameService
{
    Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Game?> GetForEditAsync(int id, CancellationToken cancellationToken = default);
    Task<Game?> GetForUpdateAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Genre>> GetGenresAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Tag>> GetTagsAsync(CancellationToken cancellationToken = default);
    Task CreateAsync(Game game, List<int> genreIds, List<int> tagIds, IFormFile? cover, IFormFile? banner, List<IFormFile>? gallery, string? galleryUrls, CancellationToken cancellationToken = default);
    Task UpdateAsync(Game existingGame, Game submittedGame, List<int> genreIds, List<int> tagIds, IFormFile? cover, IFormFile? banner, List<IFormFile>? gallery, string? galleryUrls, List<int>? removeGalleryImageIds, List<int>? removeGameVideoIds, List<IFormFile>? trailerFiles, string? trailerUrls, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

