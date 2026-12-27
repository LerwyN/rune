using System;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RUNE.Models;
using RUNE.Models.Entities;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Database;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) //Veritabanı bağlatı zinciri
    {
    }

    public DbSet<Game> Games => Set<Game>();
    public DbSet<ReleaseNote> Notes => Set<ReleaseNote>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<GameImage> GameImages =>  Set<GameImage>();
    public DbSet<GameVideo> GameVideos => Set<GameVideo>();
    public DbSet<GamePurchaseOption> GamePurchaseOptions => Set<GamePurchaseOption>();
    public DbSet<GameSystemRequirement> GameSystemRequirements => Set<GameSystemRequirement>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<StoreBannerSlide> StoreBannerSlides => Set<StoreBannerSlide>();
    public DbSet<FreeGameOffer> FreeGameOffers => Set<FreeGameOffer>();

    #region 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>()
            .HasIndex(user => user.NormalizedHandle)
            .IsUnique()
            .HasFilter("\"IsHandleUnique\" = TRUE AND \"NormalizedHandle\" IS NOT NULL")
            .HasDatabaseName("UserHandleIndex");

        modelBuilder.Entity<Game>()
            .HasIndex(game => game.Slug)
            .IsUnique();

        modelBuilder.Entity<StoreBannerSlide>()
            .HasIndex(slide => slide.Position)
            .IsUnique();

        modelBuilder.Entity<StoreBannerSlide>()
            .HasOne<Game>()
            .WithMany()
            .HasForeignKey(slide => slide.GameId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<FreeGameOffer>()
            .HasIndex(offer => offer.Position)
            .IsUnique();

        modelBuilder.Entity<FreeGameOffer>()
            .HasOne<Game>()
            .WithMany()
            .HasForeignKey(offer => offer.GameId)
            .OnDelete(DeleteBehavior.SetNull);

        // Aynı oyun aynı kullanıcının sepetine iki kez eklenemesin
        modelBuilder.Entity<CartItem>()
            .HasIndex(c => new { c.UserId, c.GameId, c.PurchaseOptionId })
            .IsUnique();

        modelBuilder.Entity<CartItem>()
            .HasOne(item => item.PurchaseOption)
            .WithMany()
            .HasForeignKey(item => item.PurchaseOptionId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<GameImage>()
            .HasOne(image => image.Game) // Her GameImage kaydının bir tane     Game kaydı olsun
            .WithMany(game => game.Images) // Bir Game kaydının birden fazla GameImage kaydı olabilir
            .HasForeignKey(image => image.GameId) // İki tabloyu GameId alanı üzerinden birbirine bağla Bu alan görselin hangi oyuna ait olduğunu belirtir
            .OnDelete(DeleteBehavior.Cascade); // Bir oyun silinirse ona bağlı görseller de otomatik silinsin

        modelBuilder.Entity<GameVideo>()
            .HasOne(video => video.Game)
            .WithMany(game => game.Videos)
            .HasForeignKey(video => video.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GamePurchaseOption>()
            .HasOne(option => option.Game)
            .WithMany(game => game.PurchaseOptions)
            .HasForeignKey(option => option.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Game>()
            .HasOne(game=> game.SystemRequirement)
            .WithOne(requirement => requirement.Game)
            .HasForeignKey<GameSystemRequirement>(requirement => requirement.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WishlistItem>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(w => w.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WishlistItem>()
            .HasIndex(w => new { w.UserId, w.GameId })
            .IsUnique();
    }
    #endregion
}


