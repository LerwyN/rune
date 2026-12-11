namespace RUNE.Models.Entities;

public sealed class FreeGameOffer
{
    public int Id { get; set; }
    public int Position { get; set; }
    public int? GameId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public string ButtonText { get; set; } = "Oyunu İncele";
    public string TargetUrl { get; set; } = "/";
    public DateTimeOffset? FreeUntilUtc { get; set; }
    public bool IsActive { get; set; }
}
