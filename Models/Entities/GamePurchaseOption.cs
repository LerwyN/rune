using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace RUNE.Models.Entities;

public class GamePurchaseOption
{
    public int Id { get; set; }
    public int GameId { get; set; }
    [ValidateNever]
    public Game Game { get; set; } = null!;
    [ValidateNever]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int DiscountPercentage { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsEnabled { get; set; }
}
