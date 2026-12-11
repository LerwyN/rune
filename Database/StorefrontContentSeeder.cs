using Microsoft.EntityFrameworkCore;
using RUNE.Models.Entities;

namespace RUNE.Database;

/// <summary>
/// Seeds the public storefront content used by the development catalog into a
/// new database without copying account, cart, or order data.
/// Existing admin-managed content is left untouched.
/// </summary>
public static class StorefrontContentSeeder
{
    private static readonly StoreBannerSlide[] StarterSlides =
    [
        new StoreBannerSlide
        {
            Position = 1,
            Title = "Kış İndirimleri",
            Description = "10 Aralık – 10 Ocak tarihleri arasında sevdiğin oyunları kaçırılmayacak indirimlerle keşfet! Kış fırsatlarını kaçırma, oyun koleksiyonunu genişlet!",
            ButtonText = "Daha Fazlası",
            TargetUrl = "/",
            ImagePath = "/uploads/games/13a491327fa54014955b172055b8a47a.jpg",
            IsActive = true
        },
        new StoreBannerSlide
        {
            Position = 2,
            Title = "Minecraft",
            Description = "Mojang Studios tarafından geliştirilen, bloklardan oluşan prosedürel bir dünyada kaynak toplayıp yapılar inşa ettiğin, hayatta kalma mücadelesi verdiğin veya sınırsız yaratıcılıkla kendi dünyanı tasarladığın açık dünya sandbox oyunudur.",
            ButtonText = "Satın Al",
            TargetUrl = "/",
            ImagePath = "/uploads/games/3c5c0b1ca7bb4134b3bfd2ec01a3b0d2.jpg",
            IsActive = true
        },
        new StoreBannerSlide
        {
            Position = 3,
            Title = "THE FINALS",
            Description = "Embark Studios tarafından geliştirilen, tamamen yıkılabilir arenalarda 3'er kişilik takımların kasa açıp para çekme (Cashout) noktalarını ele geçirmek için kapıştığı ücretsiz ve yüksek tempolu bir birinci şahıs nişancı (FPS) oyunudur.",
            ButtonText = "Ücretsiz",
            TargetUrl = "/",
            ImagePath = "/uploads/games/6dc472889d66434c80da24d3dd800f0a.jpg",
            IsActive = true
        },
        new StoreBannerSlide
        {
            Position = 4,
            Title = "Counter-Strike 2",
            Description = "5'e 5 iki takımın bomba kurma veya imha etme üzerine karşılaştığı, yüksek refleks ve takım stratejisi gerektiren rekabetçi bir taktiksel nişancı (FPS) oyunudur",
            ButtonText = "Ücretsiz",
            TargetUrl = "/",
            ImagePath = "/uploads/games/81f73d08c14348c3a712df9cf17757bb.jpg",
            IsActive = true
        }
    ];

    private static readonly FreeGameOffer[] StarterFreeGameOffers =
    [
        new FreeGameOffer
        {
            Position = 1,
            Title = "Son Günler",
            Description = string.Empty,
            ImagePath = "/uploads/games/e293fd33162f4660bd848dddf4d8da27.jpg",
            ButtonText = "Daha Fazlası",
            TargetUrl = "/",
            FreeUntilUtc = new DateTimeOffset(2027, 1, 5, 9, 0, 0, TimeSpan.Zero),
            IsActive = true
        }
    ];

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (!await context.StoreBannerSlides.AnyAsync())
            await context.StoreBannerSlides.AddRangeAsync(StarterSlides);

        if (!await context.FreeGameOffers.AnyAsync())
            await context.FreeGameOffers.AddRangeAsync(StarterFreeGameOffers);

        await context.SaveChangesAsync();
    }
}
