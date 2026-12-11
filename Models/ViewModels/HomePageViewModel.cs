using RUNE.Models.Entities;

namespace RUNE.Models.ViewModels;

public sealed class HomePageViewModel
{
    public IReadOnlyList<Game> Games { get; init; } = [];
    public IReadOnlyList<StoreBannerSlide> BannerSlides { get; init; } = [];
    public IReadOnlyList<FreeGameOffer> FreeGameOffers { get; init; } = [];
}
