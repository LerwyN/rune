using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RUNE.Models.ReleaseNotes;

namespace RUNE.Database;

public static class ReleaseNoteSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, string currentVersion)
    {
        if (await context.Notes.AnyAsync(note => note.Version == currentVersion))
        {
            return;
        }

        var releaseDate = new DateOnly(2026, 12, 8);
        var notes = new[]
        {
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Kullanıcı menüsünde Sepetim, İstek Listem ve Hediye Et bağlantıları bir araya getirildi.",
                DisplayOrder = 1
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Sürüm notlarına açılıp kapanan önceki sürüm geçmişi ve üç değişiklik kategorisi eklendi.",
                DisplayOrder = 2
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.New,
                Description = "Mobil oyun detay sayfası görsel, satın alma alanı ve açıklama rahat okunacak şekilde düzenlendi.",
                DisplayOrder = 3
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Sepet ve istek listesi ürün adetleri kullanıcı menüsünde rozet olarak gösteriliyor.",
                DisplayOrder = 4
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Updated,
                Description = "Mobil menüde bölüm aralıkları, sürüm notu penceresinin boyutu ve kapatma düğmesi iyileştirildi.",
                DisplayOrder = 5
            },
            new ReleaseNote
            {
                Version = currentVersion,
                ReleaseDate = releaseDate,
                Category = ReleaseNoteCategory.Removed,
                Description = "Üst çubuktaki ayrı sepet, istek listesi ve hediye ikonları kaldırılarak kullanıcı menüsüne taşındı.",
                DisplayOrder = 6
            }
        };

        context.Notes.AddRange(notes);
        await context.SaveChangesAsync();
    }
}


