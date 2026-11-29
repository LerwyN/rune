using System;

namespace RUNE.Models.Entities;

public class WishlistItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}


