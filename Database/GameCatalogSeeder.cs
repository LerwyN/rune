using Microsoft.EntityFrameworkCore;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Database;

/// <summary>
/// Yayındaki başlangıç kataloğunu kaynak denetiminde tutar; böylece ayrı üretim
/// veritabanına yerel geliştirme ortamındaki oyunlarla aynı oyunlar eklenir.
/// </summary>
public static class GameCatalogSeeder
{
    private static readonly Game[] StarterGames =
    [
        new Game
        {
            Title = "Red Dead Redemption II",
            Description = "1899 yılında Amerika'nın vahşi batısında geçen oyun, Arthur Morgan ve Van der Linde çetesinin hayatta kalma mücadelesini konu alır. Değişen dünyada özgürlük, sadakat ve geçmişle yüzleşme üzerine unutulmaz bir hikâye sunar.",
            Price = 3046.99m,
            Slug = "red-dead-redemption-2",
            Developer = "Rockstar Games",
            Publisher = "Rockstar Games",
            ReleaseDate = new DateTime(2018, 10, 18, 0, 0, 0, DateTimeKind.Utc),
            CoverImagePath = "/uploads/games/66c0d170637f42689c24941674929cc0.png",
            BannerImagePath = "/uploads/games/8697e35496934f9bb972813c9a2aec4f.jpg",
            Videos =
            [
                new GameVideo
                {
                    VideoUrl = "/videos/rdr2-trailer-720p.mp4",
                    VideoType = "Trailer",
                    MediaSource = "Upload",
                    Title = "Red Dead Redemption 2 Fragmanı",
                    DisplayOrder = 0
                }
            ],
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 0
        },
        new Game
        {
            Title = "Grand Theft Auto VI",
            Description = "Leonida'nın güneşli sokaklarında geçen oyun, Jason Duval ve Lucia Caminos'un suç, para ve özgürlük dolu hikâyesini konu alır. Vice City'den başlayarak geniş bir dünyada geçen macera, suç dünyasının karanlık yüzünü keşfetmenizi sağlar.",
            Price = 3999.00m,
            Slug = "grand-theft-auto-vi",
            Developer = "Rockstar Games",
            Publisher = "Rockstar Games",
            ReleaseDate = new DateTime(2026, 11, 19, 0, 0, 0, DateTimeKind.Utc),
            CoverImagePath = "/uploads/games/f0f2eacb3c774fa2b6cf67d5e97fb6ef.png",
            BannerImagePath = "/uploads/games/deb04c27701a40b18085d53aef216c87.jpg",
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 1
        },
        new Game
        {
            Title = "S.T.A.L.K.E.R. 2: Heart of Chornobyl",
            Description = "Çernobil'in tehlikeli ve gizemlerle dolu yasak bölgesinde geçen oyun, oyuncuları mutantlar, ölümcül anomaliler ve düşman gruplarla dolu acımasız bir hayatta kalma mücadelesine sürükler. Değerli eserleri keşfederken bölgenin karanlık sırlarını ortaya çıkarın.",
            Price = 3055.44m,
            Slug = "stalker-2-heart-of-chornobyl",
            Developer = "GSC Game World",
            Publisher = "GSC Game World",
            CoverImagePath = "/uploads/games/d283899de8e64d7e8820f513e880bf55.jpg",
            BannerImagePath = "/uploads/games/06229207eaa24f1cae26c3ee79d4bd8e.jpg",
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 2
        },
        new Game
        {
            Title = "Black Myth: Wukong",
            Description = "Çin mitolojisinden esinlenen oyun, Efsanevi Maymun Kral Sun Wukong'un hikâyesinden yola çıkarak oyuncuları tehlikeli yaratıklar ve güçlü düşmanlarla dolu fantastik bir yolculuğa çıkarır. Geçmişin sırlarını keşfederken zorlu savaşlarda kaderinizi belirleyin.",
            Price = 2499.00m,
            Slug = "black-myth-wukong",
            Developer = "Game Science",
            Publisher = "Game Science",
            CoverImagePath = "/uploads/games/4abd0dfd9b9c41dd8c20830ceca8c75a.png",
            BannerImagePath = "/uploads/games/3fb59799402041a2b8632b8b0db421fa.jpg",
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 3
        },
        new Game
        {
            Title = "Rise of the Tomb Raider",
            Description = "Lara Croft, Sibirya'nın dondurucu topraklarında ölümsüzlüğün sırrını barındırdığı söylenen kayıp bir şehri aramaya koyulur. Tehlikeli düşmanlar, zorlu doğa koşulları ve kadim sırlarla dolu bu macerada hayatta kalmak için mücadele eder.",
            Price = 1522.00m,
            Slug = "rise-of-the-tomb-raider",
            Developer = "Crystal Dynamics",
            Publisher = "Square Enix",
            CoverImagePath = "/uploads/games/16576289f96b470d81f75208a433dea1.png",
            BannerImagePath = "/uploads/games/211a908fbd6140cf8541d289d11e6e8c.jpg",
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 4
        },
        new Game
        {
            Title = "Dying Light: The Beast",
            Description = "Kyle Crane, yıllarca süren deneylerin ardından kendisini yarı insana yarı canavara dönüştürenlerden intikam almak için geri döner. Zombilerle dolu Castor Woods bölgesinde hayatta kalmaya çalışırken içindeki canavarın gücünü keşfeder.",
            Price = 2269.00m,
            Slug = "dying-light-the-beast",
            Developer = "Techland",
            Publisher = "Techland",
            CoverImagePath = "/uploads/games/ae32fd707b3a4a46bf04105e99be5795.jpg",
            BannerImagePath = "/uploads/games/2090cc174fe543a09ab3e3977e8660b8.jpg",
            IsPublished = true,
            ShowInPopular = true,
            ShowInFeatured = true,
            ShowInNewReleases = true,
            DisplayOrder = 5
        }
    ];

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        foreach (var starterGame in StarterGames)
        {
            var existingGame = await context.Games.Include(game => game.Videos).FirstOrDefaultAsync(game =>
                game.Title == starterGame.Title || game.Slug == starterGame.Slug);

            if (existingGame is not null)
            {
                foreach (var starterVideo in starterGame.Videos)
                {
                    if (existingGame.Videos.Any(video => video.VideoUrl == starterVideo.VideoUrl))
                        continue;

                    existingGame.Videos.Add(new GameVideo
                    {
                        VideoUrl = starterVideo.VideoUrl,
                        VideoType = starterVideo.VideoType,
                        MediaSource = starterVideo.MediaSource,
                        Title = starterVideo.Title,
                        DisplayOrder = starterVideo.DisplayOrder
                    });
                }

                continue;
            }

            if (starterGame.Title == "Grand Theft Auto VI")
            {
                starterGame.Genre = await context.Genres
                    .Where(genre => genre.Name == "Aksiyon" || genre.Name == "Açık Dünya")
                    .ToListAsync();
            }

            context.Games.Add(starterGame);
        }

        await context.SaveChangesAsync();
    }
}


