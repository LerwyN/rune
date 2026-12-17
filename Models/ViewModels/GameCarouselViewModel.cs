using RUNE.Models;

namespace RUNE.Models.ViewModels;

public sealed class GameCarouselViewModel
{
    public string Title { get; init; } = string.Empty;
    public string ScrollerId { get; init; } = string.Empty;
    public string EmptyMessage { get; init; } = "Bu bölümde henüz oyun yok.";
    public bool ShowNavigationControls { get; init; } = true;
    public IReadOnlyList<Game> Games { get; init; } = [];
}
