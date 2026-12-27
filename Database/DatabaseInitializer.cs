using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using RUNE.Services;
using RUNE.Database;
using RUNE.Models;
using RUNE.Models.Entities;

namespace RUNE.Database;

public sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    public DatabaseInitializer(IServiceScopeFactory scopeFactory, IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    public async Task InitializeAsync()
    {
        var useSqlite = DatabaseRegistration.UsesSqlite(_configuration);
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<ApplicationDbContext>();

        const long startupLockId = 0x52554E4553544F52;
        var startupLockAcquired = false;

        if (!useSqlite)
        {
            await context.Database.OpenConnectionAsync();
        }

        try
        {
            if (useSqlite)
            {
                await context.Database.EnsureCreatedAsync();

                var userColumns = await context.Database.SqlQueryRaw<string>(
                    "SELECT name AS \"Value\" FROM pragma_table_info('AspNetUsers')"
                ).ToListAsync();
                if (!userColumns.Contains("DisplayName", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"AspNetUsers\" ADD COLUMN \"DisplayName\" TEXT NULL");
                if (!userColumns.Contains("Handle", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"AspNetUsers\" ADD COLUMN \"Handle\" TEXT NULL");
                if (!userColumns.Contains("NormalizedHandle", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"AspNetUsers\" ADD COLUMN \"NormalizedHandle\" TEXT NULL");
                if (!userColumns.Contains("IsHandleUnique", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"AspNetUsers\" ADD COLUMN \"IsHandleUnique\" INTEGER NOT NULL DEFAULT 1");
                await context.Database.ExecuteSqlRawAsync("UPDATE \"AspNetUsers\" SET \"Handle\" = CASE WHEN substr(\"UserName\", 1, 1) = '@' THEN substr(\"UserName\", 2) ELSE \"UserName\" END, \"NormalizedHandle\" = upper(CASE WHEN substr(\"UserName\", 1, 1) = '@' THEN substr(\"UserName\", 2) ELSE \"UserName\" END), \"DisplayName\" = COALESCE(NULLIF(\"DisplayName\", ''), \"UserName\") WHERE \"Handle\" IS NULL");
                await context.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS \"UserHandleIndex\" ON \"AspNetUsers\" (\"NormalizedHandle\") WHERE \"IsHandleUnique\" = 1 AND \"NormalizedHandle\" IS NOT NULL");

                var gameColumns = await context.Database.SqlQueryRaw<string>(
                    "SELECT name AS \"Value\" FROM pragma_table_info('Games')"
                ).ToListAsync();
                var existingGameColumns = new HashSet<string>(gameColumns, StringComparer.OrdinalIgnoreCase);
                foreach (var column in new[]
                {
            "ShowInPopular", "ShowInFeatured", "ShowInUpcoming", "ShowInDeals",
            "ShowInFreeToPlay", "ShowInNewReleases"
        })
                {
                    if (!existingGameColumns.Contains(column))
                    {
                        await context.Database.ExecuteSqlRawAsync(
                            $"ALTER TABLE \"Games\" ADD COLUMN \"{column}\" INTEGER NOT NULL DEFAULT 1");
                    }
                }
                if (!existingGameColumns.Contains("IsBestSeller"))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"Games\" ADD COLUMN \"IsBestSeller\" INTEGER NOT NULL DEFAULT 0");
                if (!existingGameColumns.Contains("IsFreeGame"))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"Games\" ADD COLUMN \"IsFreeGame\" INTEGER NOT NULL DEFAULT 0");
                if (!existingGameColumns.Contains("OriginalPrice"))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"Games\" ADD COLUMN \"OriginalPrice\" NUMERIC NULL");
                if (!existingGameColumns.Contains("FreeGameImagePath"))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"Games\" ADD COLUMN \"FreeGameImagePath\" TEXT NULL");
                if (!existingGameColumns.Contains("FreeUntilUtc"))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"Games\" ADD COLUMN \"FreeUntilUtc\" TEXT NULL");
                var cartColumns = await context.Database.SqlQueryRaw<string>(
                    "SELECT name AS \"Value\" FROM pragma_table_info('CartItems')"
                ).ToListAsync();
                if (!cartColumns.Contains("PurchaseOptionId", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"CartItems\" ADD COLUMN \"PurchaseOptionId\" INTEGER NULL");
                await context.Database.ExecuteSqlRawAsync("DROP INDEX IF EXISTS \"IX_CartItems_UserId_GameId\"");
                await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS \"IX_CartItems_PurchaseOptionId\" ON \"CartItems\" (\"PurchaseOptionId\")");
                await context.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_CartItems_UserId_GameId_PurchaseOptionId\" ON \"CartItems\" (\"UserId\", \"GameId\", \"PurchaseOptionId\")");
                await context.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "StoreBannerSlides" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_StoreBannerSlides" PRIMARY KEY AUTOINCREMENT,
            "Position" INTEGER NOT NULL,
            "GameId" INTEGER NULL CONSTRAINT "FK_StoreBannerSlides_Games_GameId" REFERENCES "Games" ("Id") ON DELETE SET NULL,
            "Title" TEXT NOT NULL,
            "Description" TEXT NOT NULL,
            "ButtonText" TEXT NOT NULL,
            "TargetUrl" TEXT NOT NULL,
            "ImagePath" TEXT NULL,
            "IsActive" INTEGER NOT NULL
        )
        """);
                var bannerColumns = await context.Database.SqlQueryRaw<string>(
                    "SELECT name AS \"Value\" FROM pragma_table_info('StoreBannerSlides')"
                ).ToListAsync();
                if (!bannerColumns.Contains("CoverImagePath", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"StoreBannerSlides\" ADD COLUMN \"CoverImagePath\" TEXT NULL");
                if (!bannerColumns.Contains("SecondaryAction", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"StoreBannerSlides\" ADD COLUMN \"SecondaryAction\" TEXT NOT NULL DEFAULT 'None'");
                await context.Database.ExecuteSqlRawAsync("UPDATE \"StoreBannerSlides\" SET \"CoverImagePath\" = \"ImagePath\" WHERE \"CoverImagePath\" IS NULL");
                await context.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_StoreBannerSlides_Position\" ON \"StoreBannerSlides\" (\"Position\")");
                await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS \"IX_StoreBannerSlides_GameId\" ON \"StoreBannerSlides\" (\"GameId\")");
                await context.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "FreeGameOffers" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_FreeGameOffers" PRIMARY KEY AUTOINCREMENT,
            "Position" INTEGER NOT NULL,
            "GameId" INTEGER NULL CONSTRAINT "FK_FreeGameOffers_Games_GameId" REFERENCES "Games" ("Id") ON DELETE SET NULL,
            "Title" TEXT NOT NULL,
            "Description" TEXT NOT NULL,
            "ImagePath" TEXT NULL,
            "ButtonText" TEXT NOT NULL,
            "TargetUrl" TEXT NOT NULL,
            "FreeUntilUtc" TEXT NULL,
            "IsActive" INTEGER NOT NULL
        )
        """);
                await context.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS \"IX_FreeGameOffers_Position\" ON \"FreeGameOffers\" (\"Position\")");
                await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS \"IX_FreeGameOffers_GameId\" ON \"FreeGameOffers\" (\"GameId\")");
                await context.Database.ExecuteSqlRawAsync("""
        CREATE TABLE IF NOT EXISTS "GamePurchaseOptions" (
            "Id" INTEGER NOT NULL CONSTRAINT "PK_GamePurchaseOptions" PRIMARY KEY AUTOINCREMENT,
            "GameId" INTEGER NOT NULL CONSTRAINT "FK_GamePurchaseOptions_Games_GameId" REFERENCES "Games" ("Id") ON DELETE CASCADE,
            "Name" TEXT NOT NULL,
            "Description" TEXT NULL,
            "Price" NUMERIC NOT NULL,
            "DisplayOrder" INTEGER NOT NULL,
            "IsEnabled" INTEGER NOT NULL
        )
        """);
                var purchaseOptionColumns = await context.Database.SqlQueryRaw<string>(
                    "SELECT name AS \"Value\" FROM pragma_table_info('GamePurchaseOptions')").ToListAsync();
                if (!purchaseOptionColumns.Contains("OriginalPrice", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"GamePurchaseOptions\" ADD COLUMN \"OriginalPrice\" NUMERIC NULL");
                if (!purchaseOptionColumns.Contains("DiscountPercentage", StringComparer.OrdinalIgnoreCase))
                    await context.Database.ExecuteSqlRawAsync("ALTER TABLE \"GamePurchaseOptions\" ADD COLUMN \"DiscountPercentage\" INTEGER NOT NULL DEFAULT 0");
                await context.Database.ExecuteSqlRawAsync("CREATE INDEX IF NOT EXISTS \"IX_GamePurchaseOptions_GameId\" ON \"GamePurchaseOptions\" (\"GameId\")");
                await context.Database.ExecuteSqlRawAsync("""
        INSERT INTO "FreeGameOffers" ("Position", "GameId", "Title", "Description", "ImagePath", "ButtonText", "TargetUrl", "FreeUntilUtc", "IsActive")
        SELECT ROW_NUMBER() OVER (ORDER BY g."DisplayOrder", g."Id"), g."Id", g."Title", g."Description",
               COALESCE(g."FreeGameImagePath", g."BannerImagePath", g."CoverImagePath"), 'Oyunu İncele',
               '/Games/Details/' || g."Id", g."FreeUntilUtc", 1
        FROM "Games" AS g
        WHERE g."IsFreeGame" = 1 AND NOT EXISTS (SELECT 1 FROM "FreeGameOffers")
        ORDER BY g."DisplayOrder", g."Id"
        LIMIT 6
        """);

                var existingTableNames = await context.Database.SqlQueryRaw<string>(
                "SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table'"
                ).ToListAsync();
                var existingTables = new HashSet<string>(existingTableNames, StringComparer.OrdinalIgnoreCase);
                var currentModelTables = context.Model.GetEntityTypes()
                .Select(entity => entity.GetTableName())
                .Where(name => name is not null)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

                if (currentModelTables.IsSubsetOf(existingTables) && !existingTables.Contains("__EFMigrationsHistory"))
                {
                    await context.Database.ExecuteSqlRawAsync(
                    "CREATE TABLE \"__EFMigrationsHistory\" (\"MigrationId\" TEXT NOT NULL CONSTRAINT \"PK___EFMigrationsHistory\" PRIMARY KEY, \"ProductVersion\" TEXT NOT NULL)"
                    );

                    const string productVersion = "10.0.12";
                    foreach (var migrationId in context.Database.GetMigrations())
                    {
                        await context.Database.ExecuteSqlInterpolatedAsync(
                        $"INSERT OR IGNORE INTO \"__EFMigrationsHistory\" (\"MigrationId\", \"ProductVersion\") VALUES ({migrationId}, {productVersion})"
                        );
                    }
                }
            }
            else
            {
                await context.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_lock({0})",
                startupLockId
                );

                startupLockAcquired = true;

                await context.Database.MigrateAsync();
            }

            // Rolleri oluştur.
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "User", "Admin" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(role));

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                        $"'{role}' rolü oluşturulamadı: "
                        + string.Join(", ", roleResult.Errors.Select(e => e.Description))
                        );
                    }
                }
            }

            // Oyun türlerini oluşturma.
            string[] genreNames =
            {
        // Aksiyon ve Macera
        "Aksiyon",
        "Macera",
        "Açık Dünya",
        "Stealth",
        "Platform",
        "Dövüş",
        // Nişancı
        "FPS",
        "TPS",
        "Taktiksel Nişancı",
        "Looter Shooter",
        "Battle Royale",
        // Rol Yapma
        "RPG",
        "JRPG",
        "ARPG",
        "MMORPG",
        "CRPG",
        "Soulslike",
        // Korku ve Hayatta Kalma
        "Korku",
        "Psikolojik Korku",
        "Hayatta Kalma",
        "Survival Horror",
        "Zombi",
        // Diğer
        "Strateji",
        "RTS",
        "4X",
        "Simülasyon",
        "Yarış",
        "Spor",
        "Bulmaca",
        "Roguelike",
        "Roguelite",
        "Metroidvania",
        "Sandbox",
        "Müzik ve Ritim",
        "Görsel Roman",
        };

            foreach (var genreName in genreNames)
            {
                if (!await context.Genres.AnyAsync(genre => genre.Name == genreName))
                {
                    context.Genres.Add(new Genre { Name = genreName });
                }
            }
            await context.SaveChangesAsync();

            string[] tagNames =
            {
        // Çok Oyunculu
        "PvP",
        "PvE",
        "Co-op",
        "Online Co-op",
        "Local Co-op",
        "Tek Oyunculu",
        "Çok Oyunculu",
        // Oynanış
        "Hikâye Odaklı",
        "Doğrusal Hikâye",
        "Serbest Keşif",
        "Prosedürel Üretim",
        "Permadeath",
        "Rekabetçi",
        "Dereceli",
        // Destek ve Diğer Özellikler
        "Erken Erişim",
        "VR Desteği",
        "Kontrolcü Desteği",
        "Çapraz Platform",
        "Mod Desteği",
        };

            foreach (var tagName in tagNames)
            {
                if (!await context.Tags.AnyAsync(tag => tag.Name == tagName))
                {
                    context.Tags.Add(new Tag { Name = tagName });
                }
            }
            await context.SaveChangesAsync();

            // Başlangıç içeriğini yalnızca veritabanı gerçekten boşsa ekle.
            // Her açılışta katalog tohumlamak, yönetimden silinen oyunları geri getirebilir.
            if (!await context.Games.AnyAsync())
                await GameCatalogSeeder.SeedAsync(context);

            // Kaynak kodundaki başlangıç kataloğunu yalnızca bir kez içe aktar.
            // Sonraki yönetim değişiklikleri veritabanında kalır ve uygulama açılışında ezilmez.
            await DevelopmentStoreSnapshotSeeder.SeedAsync(context);
            await ReleaseNoteSeeder.SeedAsync(context, "Beta 0.2.0");

            // Belirlenen yönetici hesabına Admin rolü ata.
            var adminEmail = _configuration["RUNE_ADMIN_EMAIL"];

            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                var adminUser = await userManager.FindByEmailAsync(adminEmail.Trim());

                if (adminUser == null)
                {
                    throw new InvalidOperationException(
                    "Admin hesabı bulunamadı. Önce Rune üzerinden kayıt olun."
                    );
                }
                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    var result = await userManager.AddToRoleAsync(adminUser, "Admin");

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                        "Admin rolü atanamadı: "
                        + string.Join(", ", result.Errors.Select(e => e.Description))
                        );
                    }
                }

                if (adminUser.IsHandleUnique)
                {
                    adminUser.IsHandleUnique = false;
                    var updateResult = await userManager.UpdateAsync(adminUser);
                    if (!updateResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Rune yönetici hesabının kullanıcı adı istisnası kaydedilemedi: "
                            + string.Join(", ", updateResult.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
        finally
        {
            try
            {
                if (startupLockAcquired)
                {
                    await context.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_unlock({0})",
                    startupLockId
                    );
                }
            }
            finally
            {
                if (!useSqlite)
                {
                    await context.Database.CloseConnectionAsync();
                }
            }
        }
    }
}




