namespace RUNE.Models.Entities;

public sealed class StoreBannerSlide
{
    public int Id { get; set; }
    public int Position { get; set; }
    public int? GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ButtonText { get; set; } = "İncele";
    public string TargetUrl { get; set; } = "/";
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
}
