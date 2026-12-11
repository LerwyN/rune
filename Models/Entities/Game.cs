using System;
using RUNE.Models.Entities;

namespace RUNE.Models;
public class Game
{   
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Slug { get; set; } 
    public string Developer { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public DateTime? ReleaseDate { get; set; }
    public string? CoverImagePath { get; set; }
    public string? BannerImagePath { get; set; }
    public bool IsPublished { get; set; }
    public bool ShowInPopular { get; set; }
    public bool ShowInFeatured { get; set; }
    public bool IsBestSeller { get; set; }
    public bool ShowInUpcoming { get; set; }
    public bool ShowInDeals { get; set; }
    public bool ShowInFreeToPlay { get; set; }
    public bool ShowInNewReleases { get; set; }
    public bool IsFreeGame { get; set; }
    public decimal? OriginalPrice { get; set; }
    [System.ComponentModel.DataAnnotations.Schema.NotMapped]
    public int DiscountPercentage { get; set; }
    public string? FreeGameImagePath { get; set; }
    public DateTimeOffset? FreeUntilUtc { get; set; }
    public int DisplayOrder { get; set; }
    public ICollection<Genre> Genre { get; set; } = [];
    public ICollection<Tag> Tag { get; set; } = [];
    public ICollection<GameImage> Images { get; set; } = [];
    public ICollection<GameVideo> Videos { get; set; } = [];
    public ICollection<GamePurchaseOption> PurchaseOptions { get; set; } = [];
    public GameSystemRequirement? SystemRequirement { get; set; }
}


