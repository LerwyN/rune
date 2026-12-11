using System;

namespace RUNE.Models.Entities;

public class CartItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
    public int? PurchaseOptionId { get; set; }
    public GamePurchaseOption? PurchaseOption { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}


