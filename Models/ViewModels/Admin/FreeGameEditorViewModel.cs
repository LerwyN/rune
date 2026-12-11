using Microsoft.AspNetCore.Http;

namespace RUNE.Models.ViewModels.Admin;

public sealed class FreeGameEditorViewModel
{
    public List<FreeGameOfferEditViewModel> Offers { get; set; } = [];
    public IReadOnlyList<RUNE.Models.Game> Games { get; set; } = [];
}

public sealed class FreeGameOfferEditViewModel
{
    public int Position { get; set; }
    public int? GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IFormFile? ImageFile { get; set; }
    public string ButtonText { get; set; } = "Oyunu İncele";
    public string TargetUrl { get; set; } = string.Empty;
    public DateTime? FreeUntilLocal { get; set; }
    public bool IsActive { get; set; }
}
