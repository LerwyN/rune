using RUNE.Models.Entities;
using RUNE.Models.ViewModels.Admin;

namespace RUNE.Services;

public interface IAdminHomeContentService
{
    Task<BannerEditorViewModel> GetBannerEditorAsync(CancellationToken cancellationToken = default);
    Task SaveBannerSlidesAsync(BannerEditorViewModel model, CancellationToken cancellationToken = default);
    Task<FreeGameEditorViewModel> GetFreeGameEditorAsync(CancellationToken cancellationToken = default);
    Task SaveFreeGamesAsync(FreeGameEditorViewModel model, CancellationToken cancellationToken = default);
}
