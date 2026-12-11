using Microsoft.AspNetCore.Http;
using RUNE.Models;

namespace RUNE.Models.ViewModels.Admin;

public sealed class BannerSlideEditViewModel
{
    public int Position { get; set; }
    public int? GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ButtonText { get; set; } = "İncele";
    public string TargetUrl { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IFormFile? ImageFile { get; set; }
    public bool IsActive { get; set; }
}

public sealed class BannerEditorViewModel
{
    public List<BannerSlideEditViewModel> Slides { get; set; } = [];
    public IReadOnlyList<Game> Games { get; set; } = [];
}
