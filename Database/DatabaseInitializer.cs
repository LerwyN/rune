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
    private readonly IHostEnvironment _environment;

    public DatabaseInitializer(IServiceScopeFactory scopeFactory, IConfiguration configuration, IHostEnvironment environment)
    {
        _scopeFactory = scopeFactory;
        _configuration = configuration;
        _environment = environment;
    }

    public async Task InitializeAsync()
    {
        var useDevelopmentSqlite = _environment.IsDevelopment()
            && string.Equals(_configuration["Database:Provider"], "Sqlite", StringComparison.OrdinalIgnoreCase);
        using var scope = _scopeFactory.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<ApplicationDbContext>();

        const long startupLockId = 0x52554E4553544F52;
        var startupLockAcquired = false;

        if (!useDevelopmentSqlite)
        {
        await context.Database.OpenConnectionAsync();
        }

        try
        {
        if (useDevelopmentSqlite)
        {
        await context.Database.EnsureCreatedAsync();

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

        // Yerel SQLite geliştirme veritabanı GitHub'a gönderilmediğinden,
        // kaynak koddaki yayınlanmış katalog üretim veritabanına da eklenir.
        await GameCatalogSeeder.SeedAsync(context);
        await ReleaseNoteSeeder.SeedAsync(context, "Beta 0.1.0");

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
        if (!useDevelopmentSqlite)
        {
        await context.Database.CloseConnectionAsync();
        }
        }
        }    }
}




